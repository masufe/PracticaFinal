using NUnit.Framework;
using UnityEngine;

public class VidaEditTest
{
    private GameObject playerObject;
    private Health health;

    [SetUp]
    public void SetUp()
    {
        // Reiniciamos las vidas globales antes de cada prueba dejandolas en 3 que es lo que viene por defecto en el player controller
        GameManager.Lives = GameManager.StartingLives;

        playerObject = new GameObject("Player");
        health = playerObject.AddComponent<Health>();
        health.ResetHealth(); // Los 3 corazones
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(playerObject);
    }

    [Test]
    public void TakeDamage_RecibeGolpe_PierdeUnCorazon()
    {
        health.TakeDamage(1);

        Assert.AreEqual(2, health.CurrentHealth);
        Assert.IsFalse(health.IsDead);
    }

    [Test]
    public void Heal_ConVidaBaja_RecuperaUnCorazon()
    {
        health.TakeDamage(1); // Baja a 2
        health.Heal(1);       // Sube a 3

        Assert.AreEqual(3, health.CurrentHealth);
    }

    [Test]
    public void Heal_ConVidaAlMaximo_NoSuperaElMaximo()
    {
        // Ya tiene 3 corazones (el máximo)
        health.Heal(1);

        Assert.AreEqual(3, health.CurrentHealth);
    }

    [Test]
    public void Kill_MuerteInstantanea_JugadorMuere()
    {
        health.Kill();

        Assert.AreEqual(0, health.CurrentHealth);
        Assert.IsTrue(health.IsDead);
    }

    [Test]
    public void VidasTotales_PierdeTresVidas_LlegaACero()
    {
        for (int i = 0; i < 3; i++)
        {
            health.Kill();
            GameManager.Lives--;
            health.ResetHealth();
        }

        Assert.AreEqual(0, GameManager.Lives);
    }
}