using UnityEngine;

public class Enemy : MonoBehaviour
{


    [Header("1. Configuración de Patrullaje")]
    public float speed = 2f;            
    public float patrolDistance = 5f;   
    public float waitTime = 0f;         

    private float startingX;            
    private bool movingRight = true;    
    private float waitTimer;            

   

    [Header("2. Configuración de Daño")]
    public int damageToInflict = 1;     
    public float damageCooldown = 0.5f; 
    private float lastDamageTime;       

    void Start()
    {
   
        startingX = transform.position.x;
        waitTimer = waitTime;

    
        lastDamageTime = Time.time;
    }

    void Update()
    {
  
        if (waitTimer > 0)
        {
            waitTimer -= Time.deltaTime;
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        float maxRightX = startingX + patrolDistance;
        float maxLeftX = startingX - patrolDistance;

        Vector3 movement = Vector3.zero;

        if (movingRight)
        {
            if (transform.position.x < maxRightX)
            {
                movement = Vector3.right * speed * Time.deltaTime;
            }
            else
            {
                
                movingRight = false;
                waitTimer = waitTime;
                Flip();
            }
        }
        else 
        {
            if (transform.position.x > maxLeftX)
            {
                movement = Vector3.left * speed * Time.deltaTime;
            }
            else
            {
                
                movingRight = true;
                waitTimer = waitTime;
                Flip();
            }
        }

        transform.position += movement;
    }

    void Flip()
    {
        
        Vector3 currentScale = transform.localScale;
        currentScale.x *= -1;
        transform.localScale = currentScale;
    }


    
  
    private void OnTriggerStay2D(Collider2D other)
    {

        if (other.gameObject.CompareTag("Player"))
        {
          
            if (Time.time > lastDamageTime + damageCooldown)
            {
             
                PlayerHealth player = other.GetComponent<PlayerHealth>();

             
                if (player != null)
                {
                    player.TakeDamage(damageToInflict);
                    lastDamageTime = Time.time; 
                }
            }
        }
    }
}