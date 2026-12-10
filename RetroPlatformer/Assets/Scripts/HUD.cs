using UnityEngine;
using UnityEngine.UI;

// Marcador de la parte de arriba: corazones, monedas y vidas.
public class HUD : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private Image[] hearts;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;
    [SerializeField] private Text coinsText;
    [SerializeField] private Text livesText;

    void Update()
    {
        if (playerHealth != null)
        {
            for (int i = 0; i < hearts.Length; i++)
            {
                hearts[i].enabled = i < playerHealth.MaxHealth;
                hearts[i].sprite = i < playerHealth.CurrentHealth ? fullHeart : emptyHeart;
            }
        }

        coinsText.text = "x" + GameManager.Coins.ToString("00");
        livesText.text = "x" + GameManager.Lives;
    }
}
