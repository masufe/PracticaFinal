using UnityEngine;

// Enemigo que patrulla de un lado a otro alrededor de donde empieza.
// Si toca al jugador le hace daño; si el jugador le cae encima, muere aplastado.
[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    public float speed = 2f;
    public float patrolDistance = 2f;   // cuánto se aleja hacia cada lado de su posición inicial
    public int damage = 1;

    private Rigidbody2D rb;
    private Collider2D bodyCollider;
    private SpriteRenderer spriteRenderer;
    private float startX;
    private int direction = -1;         // -1 izquierda, 1 derecha

    public int Direction => direction;
    public bool IsDead { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        startX = transform.position.x;
    }

    void FixedUpdate()
    {
        if (IsDead)
        {
            return;
        }

        // Da la vuelta al llegar a los extremos de la patrulla
        if (transform.position.x <= startX - patrolDistance)
        {
            direction = 1;
        }
        else if (transform.position.x >= startX + patrolDistance)
        {
            direction = -1;
        }

        rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);
        spriteRenderer.flipX = direction > 0;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        HandleContact(collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        HandleContact(collision);
    }

    private void HandleContact(Collision2D collision)
    {
        if (IsDead)
        {
            return;
        }

        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if (player == null)
        {
            return;
        }

        // ¿Le ha caído encima? Los pies del jugador están por encima de la mitad del enemigo
        float playerFeet = collision.collider.bounds.min.y;
        float enemyMiddle = bodyCollider.bounds.center.y;

        if (playerFeet > enemyMiddle)
        {
            Die();
            player.Bounce();
        }
        else
        {
            Health health = player.GetComponent<Health>();
            if (health != null && !health.IsDead && !health.IsInvulnerable)
            {
                health.TakeDamage(damage);
                player.Knockback(transform.position);
            }
        }
    }

    private void Die()
    {
        IsDead = true;
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        bodyCollider.enabled = false;

        // Aplastado: se queda chafado un momento y desaparece
        transform.localScale = new Vector3(transform.localScale.x * 1.2f, transform.localScale.y * 0.4f, 1f);
        transform.position += Vector3.down * 0.3f;
        Destroy(gameObject, 0.4f);
    }
}
