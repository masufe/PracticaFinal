using UnityEngine;

// Pinchos: hacen daño al tocarlos. Si te quedas encima, vuelven a hacer daño
// en cuanto se acaba la invulnerabilidad.
public class Spikes : MonoBehaviour
{
    public int damage = 1;

    void OnTriggerStay2D(Collider2D other)
    {
        Health health = other.GetComponent<Health>();
        if (health == null || health.IsDead || health.IsInvulnerable)
        {
            return;
        }

        health.TakeDamage(damage);

        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            player.Knockback(transform.position);
        }
    }
}
