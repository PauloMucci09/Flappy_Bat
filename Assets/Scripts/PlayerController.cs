using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    public static PlayerController instance {  get; private set; }


    private Rigidbody2D rb;
    [SerializeField] private float speed = 5f;

    public bool gameStarted = false;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        //desativa a fisica
        rb.simulated = false;
    }

    private void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            if(!gameStarted)
            {
                gameStarted = true;
                rb.simulated = true; //ativa a fisica 
            }


            rb.linearVelocity = Vector2.up * speed;
        }
    }

    private void Update()
    {
        if(rb.linearVelocity.y < -speed)
        {
            rb.linearVelocity = Vector2.down * speed;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
       if (collision.gameObject.CompareTag("Obstacle"))
        {
            GameOver.instance.MetodoGameOver("Game Over");
            Destroy(gameObject);



        }




    }


}
