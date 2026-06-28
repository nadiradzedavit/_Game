using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("Collectibles")]
    public GameObject[] allCollectibles;

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 8f;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public Transform spawnPoint;

    [Header("UI & Animation")]
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI coinText;
    public Animator anim;
    
    private int health = 3;
    private int coins = 0;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        UpdateUI();
    }

    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        bool isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);


        anim.SetBool("isGrounded", isGrounded);
        anim.SetFloat("speed", Mathf.Abs(moveInput));

        if ((Input.GetKeyDown(KeyCode.Space)) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            anim.SetTrigger("Jump");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Spike")) 
        {
            health--;
            UpdateUI();
            if(health <= 0) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        if (collision.CompareTag("Coin")) 
        {
            coins++;
            Destroy(collision.gameObject);
            UpdateUI();
        }
        if (collision.CompareTag("Powerup")) 
        {
            health++;
            Destroy(collision.gameObject);
            UpdateUI();
        }
        if (collision.CompareTag("FinishDoor"))
        {

            transform.position = spawnPoint.position;

            health = 3;
            coins = 0;
            UpdateUI();

            foreach (GameObject item in allCollectibles)
            {
                item.SetActive(true);
            }

            Debug.Log("Game Complete!");
        }
    }

    void UpdateUI()
    {
        healthText.text = "Health: " + health;
        coinText.text = "Coins: " + coins;
    }
}