using UnityEngine;

// Movimiento del jugador: andar, saltar, rebotar al pisar enemigos
// y salir despedido hacia atrás al recibir daño.
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 6f;           // unidades por segundo
    public float jumpForce = 14f;      // velocidad vertical al saltar
    public float stompBounce = 10f;    // velocidad vertical al rebotar sobre un enemigo

    [Header("Suelo")]
    public LayerMask groundLayer;
    [SerializeField] private Vector2 groundCheckSize = new Vector2(0.9f, 0.15f);

    [Header("Daño")]
    [SerializeField] private Vector2 knockbackForce = new Vector2(6f, 7f);
    [SerializeField] private float knockbackTime = 0.3f;   // segundos sin control tras un golpe

    [Header("Sprites")]
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite[] runSprites;
    [SerializeField] private Sprite jumpSprite;
    [SerializeField] private Sprite hurtSprite;
    [SerializeField] private float runAnimationFps = 10f;

    private Rigidbody2D rb;
    private BoxCollider2D bodyCollider;
    private SpriteRenderer spriteRenderer;
    private Health health;

    private bool isGrounded;
    private Collider2D groundUnderFeet;
    private float knockbackTimer;
    private bool isFrozen;          // muerto o nivel terminado: no se mueve
    private bool controlsLocked;    // nivel terminado: no responde al teclado

    public bool IsGrounded => isGrounded;
    public bool IsFrozen => isFrozen;
    public Vector3 SpawnPosition { get; private set; }

    // Actualiza el punto donde reaparecerá el jugador al morir para poder usar el checkpoint
    public void SetSpawnPosition(Vector3 newPosition)
    {
        SpawnPosition = newPosition;
    }

    public void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        health = GetComponent<Health>();
        SpawnPosition = transform.position;
    }

    void Update()
    {
        if (isFrozen)
        {
            return;
        }

        CheckGround();

        if (controlsLocked)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
        else if (knockbackTimer > 0f)
        {
            // Mientras dura el golpe no se puede controlar al jugador
            knockbackTimer -= Time.deltaTime;
        }
        else
        {
            float horizontal = Input.GetAxisRaw("Horizontal");

            // Si estamos encima de una plataforma móvil, nos movemos con ella
            float platformSpeed = 0f;
            if (groundUnderFeet != null)
            {
                MovingPlatform platform = groundUnderFeet.GetComponent<MovingPlatform>();
                if (platform != null)
                {
                    platformSpeed = platform.Velocity.x;
                }
            }

            PlayerMovement(horizontal, platformSpeed);
        }

        UpdateSprite();
    }

    public void PlayerMovement(float horizontal, float platformSpeed)
    {
        rb.linearVelocity = new Vector2(horizontal * speed + platformSpeed, rb.linearVelocity.y);

        /*if (horizontal > 0f)
        {
            spriteRenderer.flipX = false;
        }
        else if (horizontal < 0f)
        {
            spriteRenderer.flipX = true;
        }*/
        SetFacing(horizontal);
        PlayerJump();

    }
    public void PlayerJump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            //rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            TryJump();
        }
    }

    public bool TryJump()
    {
        if(!isGrounded)
        {
            return false;
        }

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        return true;
    }

    // Mira si hay suelo justo debajo de los pies
    private void CheckGround()
    {
        Vector2 feet = new Vector2(bodyCollider.bounds.center.x, bodyCollider.bounds.min.y);
        groundUnderFeet = Physics2D.OverlapBox(feet, groundCheckSize, 0f, groundLayer);
        isGrounded = groundUnderFeet != null;
    }

    private void UpdateSprite()
    {
        if (knockbackTimer > 0f && hurtSprite != null)
        {
            spriteRenderer.sprite = hurtSprite;
        }
        else if (!isGrounded && jumpSprite != null)
        {
            spriteRenderer.sprite = jumpSprite;
        }
        else if (Mathf.Abs(rb.linearVelocity.x) > 0.1f && runSprites != null && runSprites.Length > 0)
        {
            int frame = Mathf.FloorToInt(Time.time * runAnimationFps) % runSprites.Length;
            spriteRenderer.sprite = runSprites[frame];
        }
        else if (idleSprite != null)
        {
            spriteRenderer.sprite = idleSprite;
        }
    }

    // Rebote al pisar a un enemigo
    public void Bounce()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, stompBounce);
    }

    // Sale despedido en dirección contraria a lo que le ha hecho daño
    public void Knockback(Vector3 damageSource)
    {
        float direction = transform.position.x < damageSource.x ? -1f : 1f;
        rb.linearVelocity = new Vector2(direction * knockbackForce.x, knockbackForce.y);
        knockbackTimer = knockbackTime;
    }

    // Se queda quieto en el sitio (al morir)
    public void Freeze()
    {
        isFrozen = true;
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        if (hurtSprite != null)
        {
            spriteRenderer.sprite = hurtSprite;
        }
    }

    // Deja de responder al teclado (al llegar a la meta)
    public void LockControls()
    {
        controlsLocked = true;
    }

    // Vuelve a aparecer en una posición con todos los corazones
    public void Respawn(Vector3 position)
    {
        transform.position = position;
        rb.position = position;
        rb.linearVelocity = Vector2.zero;
        rb.simulated = true;
        isFrozen = false;
        knockbackTimer = 0f;
        if (health != null)
        {
            health.ResetHealth();
        }
    }
    public void SetFacing(float horizontal)
    {
        if (horizontal > 0)
            spriteRenderer.flipX = false;
        else if (horizontal < 0)
            spriteRenderer.flipX = true;
    }
}
