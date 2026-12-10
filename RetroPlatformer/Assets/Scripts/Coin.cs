using UnityEngine;

// Moneda: al cogerla suma al contador de monedas de la partida.
public class Coin : MonoBehaviour
{
    public int value = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null)
        {
            return;
        }

        GameManager.AddCoins(value);
        Destroy(gameObject);
    }
}
