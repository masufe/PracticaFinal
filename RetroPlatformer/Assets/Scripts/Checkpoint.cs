using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public bool isActivated = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        // Si ya está activado, no hacemos nada
        if (isActivated) return;

        // Comprobamos si lo que ha tocado el checkpoint es el jugador
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            isActivated = true;
            player.SetSpawnPosition(transform.position);

            // Lo ponemos en verde para que se vea que está activado
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = Color.green;
            }
        }
    }
}