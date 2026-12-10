using UnityEngine;

// Corazón: al cogerlo recupera vida.
public class HeartPickup : MonoBehaviour
{
    public int amount = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null)
        {
            return;
        }

        Health health = other.GetComponent<Health>();
        if (health == null)
        {
            return;
        }

        health.Heal(amount);
        Destroy(gameObject);
    }
}
