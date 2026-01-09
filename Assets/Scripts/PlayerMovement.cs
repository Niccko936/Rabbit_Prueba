using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float velocidad = 5f;

    [Header("Configuración de Salto")]
    public float fuerzaSalto = 10f; 
    public Transform groundCheck;  
    public LayerMask groundLayer;   


    private Rigidbody2D rb;
    private Animator anim; 
    private const float radioChequeo = 0.4f; 
    private float inputMovimiento;

    void Start()
    {
   
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        if (rb == null)
        {
            Debug.LogError("¡Falta el Rigidbody2D! El script no funcionará sin él.");
            enabled = false;
        }
        if (anim == null)
        {
            Debug.LogError("¡Falta el Animator! Las animaciones no funcionarán.");
        }
    }

    void Update()
    {
        if (GUIUtility.hotControl == 0)
        {
            ManejarSalto();
        }
    }

    void FixedUpdate()
    {
        inputMovimiento = Input.GetAxis("Horizontal");

        ManejarMovimientoHorizontal(inputMovimiento);
        ManejarAnimacion(inputMovimiento);
    }

 

    private void ManejarMovimientoHorizontal(float input)
    {
        rb.velocity = new Vector2(input * velocidad, rb.velocity.y);

        Vector3 escalaActual = transform.localScale;
        float escalaXAbsoluta = Mathf.Abs(escalaActual.x);

        if (input > 0.01f)
        {
            transform.localScale = new Vector3(escalaXAbsoluta, escalaActual.y, escalaActual.z);
        }
        else if (input < -0.01f)
        {
            transform.localScale = new Vector3(-escalaXAbsoluta, escalaActual.y, escalaActual.z);
        }
    }

    private void ManejarSalto()
    {
        bool estaEnSuelo = Physics2D.OverlapCircle(groundCheck.position, radioChequeo, groundLayer);

        if (Input.GetKeyDown(KeyCode.Space) && estaEnSuelo)
        {
            rb.AddForce(Vector2.up * fuerzaSalto, ForceMode2D.Impulse);
        }
    }

    private void ManejarAnimacion(float input)
    {
        if (anim == null) return;

        bool estaCorriendo = Mathf.Abs(input) > 0.01f;
        anim.SetBool("Running", estaCorriendo);
    }

    /// <summary>

 
    private void OnTriggerEnter2D(Collider2D other)
    {
  
        if (other.gameObject.CompareTag("DeathZone"))
        {
            HandleDeathAndRespawn();
        }
    }

    private void HandleDeathAndRespawn()
    {

        if (GameManager.instance != null)
        {
         
            rb.velocity = Vector2.zero;

           
            GameManager.instance.RespawnPlayer(gameObject);
        }
        else
        {
            Debug.LogError("¡FATAL! El GameManager no está en la escena. Asegúrate de que existe y tiene el script GameManager.cs.");
        }
    }
}