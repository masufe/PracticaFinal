using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class KillZoneTest
{
    private GameObject player;
    private GameObject killZone;
    private Health playerHealth;

    [SetUp]
    public void SetUp()
    {
        GameObject playerPrefab = Resources.Load<GameObject>("Prefabs/Player");

        player = Object.Instantiate(playerPrefab);
        player.transform.position = new Vector2(0, 0);

        playerHealth = player.GetComponent<Health>();
        Assert.IsNotNull(playerHealth);

        killZone = new GameObject("KillZone");

        BoxCollider2D collider = killZone.AddComponent<BoxCollider2D>();

        collider.isTrigger = true;
        collider.size = new Vector2(5, 2);

        killZone.AddComponent<KillZone>();

        killZone.transform.position = new Vector2(0, -10);
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        if (player != null)
        {
            Object.Destroy(player);
        }

        if (killZone != null)
        {
            Object.Destroy(killZone);
        }

        yield return null;
    }

    [UnityTest]
    public IEnumerator KillZone_CuandoJugadorCae_Muere()
    {
        // Arrange

        // Act
        player.transform.position = killZone.transform.position;

        yield return new WaitForFixedUpdate();
        yield return null;

        // Assert
        Assert.IsTrue(playerHealth.IsDead,"El jugador no ha muerto al entrar en la KillZone.");
    }
}