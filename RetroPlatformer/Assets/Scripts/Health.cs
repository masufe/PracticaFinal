using System;
using UnityEngine;

// Vida del jugador: corazones, daño, curación y un rato de invulnerabilidad
// después de cada golpe (mientras dura, el sprite parpadea).
public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float invulnerabilityTime = 1f;   // segundos

    private int currentHealth;
    private float invulnerableUntil;    // momento (Time.time) en el que deja de ser invulnerable
    private SpriteRenderer spriteRenderer;

    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public bool IsDead { get; private set; }
    public bool IsInvulnerable => Time.time < invulnerableUntil;

    // Avisos para otros scripts
    public event Action<int> Damaged;   // con el daño recibido
    public event Action Healed;
    public event Action Died;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth;
    }

    void Update()
    {
        // Parpadeo mientras es invulnerable
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = IsDead || !IsInvulnerable || Mathf.FloorToInt(Time.time * 15f) % 2 == 0;
        }
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || IsInvulnerable)
        {
            return;
        }

        currentHealth -= amount;
        invulnerableUntil = Time.time + invulnerabilityTime;
        Damaged?.Invoke(amount);

        if (currentHealth <= 0) // Antes estaba "== 0"
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        if (IsDead)
        {
            return;
        }

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        Healed?.Invoke();
    }

    // Muerte instantánea (por ejemplo, al caer al vacío)
    public void Kill()
    {
        if (IsDead)
        {
            return;
        }

        currentHealth = 0;
        Die();
    }

    // Todos los corazones otra vez (al reaparecer)
    public void ResetHealth()
    {
        currentHealth = maxHealth;
        IsDead = false;
        invulnerableUntil = 0f;
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
        }
    }

    private void Die()
    {
        IsDead = true;
        Died?.Invoke();
    }
}
