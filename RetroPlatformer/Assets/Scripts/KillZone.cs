using UnityEngine;

// Zona invisible debajo del nivel: lo que cae aquí, muere.
public class KillZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        Health health = other.GetComponent<Health>();
        if (health != null)
        {
            health.Kill();
            return;
        }

        // Los enemigos que se caen desaparecen
        if (other.GetComponent<Enemy>() != null)
        {
            Destroy(other.gameObject);
        }
    }
}
