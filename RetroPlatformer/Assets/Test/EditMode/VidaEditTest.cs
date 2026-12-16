using NUnit.Framework;
using UnityEngine;

public class VidaEditTest
{
    private GameObject playerObject;
    private Health health;

    [SetUp]
    public void SetUp()
    {
        // Arrange: reiniciamos vidas a 3 y creamos un jugador con sus 3 corazones
        GameManager.Lives = GameManager.StartingLives;

        playerObject = new GameObject("Player");
        health = playerObject.AddComponent<Health>();
        health.ResetHealth();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(playerObject);
    }

    [Test]
    public void TakeDamage_RecibeGolpe_PierdeUnCorazon()
    {
        // Act: le hacemos 1 punto de daño
        health.TakeDamage(1);

        // Assert: baja a 2 corazones y sigue vivo
        Assert.AreEqual(2, health.CurrentHealth);
        Assert.IsFalse(health.IsDead);
    }

    [Test]
    public void Heal_ConVidaBaja_RecuperaUnCorazon()
    {
        // Act: le quitamos 1 corazón y luego le curamos 1
        health.TakeDamage(1);
        health.Heal(1);

        // Assert: vuelve a tener 3 corazones
        Assert.AreEqual(3, health.CurrentHealth);
    }

    [Test]
    public void Heal_ConVidaAlMaximo_NoSuperaElMaximo()
    {
        // Act: intentamos curar cuando ya tiene el máximo (3)
        health.Heal(1);

        // Assert: se mantiene en 3 corazones
        Assert.AreEqual(3, health.CurrentHealth);
    }

    [Test]
    public void Kill_MuerteInstantanea_JugadorMuere()
    {
        // Act: matamos al jugador de golpe
        health.Kill();

        // Assert: vida a 0 y estado muerto en true
        Assert.AreEqual(0, health.CurrentHealth);
        Assert.IsTrue(health.IsDead);
    }

    [Test]
    public void VidasTotales_PierdeTresVidas_LlegaACero()
    {
        // Act: matamos al jugador 3 veces seguidas
        for (int i = 0; i < 3; i++)
        {
            health.Kill();
            GameManager.Lives--;
            health.ResetHealth();
        }

        // Assert: las vidas totales llegan a 0
        Assert.AreEqual(0, GameManager.Lives);
    }
}