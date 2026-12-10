using UnityEngine;

// Plataforma que va y viene entre su posición inicial y (posición inicial + offset).
// El jugador que está encima se mueve con ella (lo hace PlayerController leyendo Velocity).
[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    public Vector2 offset = new Vector2(4f, 0f);
    public float speed = 2f;

    private Rigidbody2D rb;
    private Vector2 startPosition;
    private Vector2 endPosition;
    private bool goingToEnd = true;

    public Vector2 Velocity { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
        endPosition = startPosition + offset;
    }

    void FixedUpdate()
    {
        Vector2 target = goingToEnd ? endPosition : startPosition;
        Vector2 next = Vector2.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime);

        Velocity = (next - rb.position) / Time.fixedDeltaTime;
        rb.MovePosition(next);

        if (next == target)
        {
            goingToEnd = !goingToEnd;
        }
    }
}
