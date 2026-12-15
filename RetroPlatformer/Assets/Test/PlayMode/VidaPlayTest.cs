using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class VidaPlayTest
{
    private GameObject playerObj;
    private GameObject groundObj;
    private GameObject gmObj;
    private GameObject extraObj; // Para guardar el corazón, pincho o enemigo de cada test y borrarlo al final
    private PlayerController player;
    private Health health;
    private GameManager gameManager;

    [SetUp]
    public void SetUp()
    {
        GameManager.Lives = GameManager.StartingLives;
        GameManager.Coins = 0;

        groundObj = new GameObject("Ground");
        groundObj.transform.position = new Vector3(0f, -1f, 0f);
        BoxCollider2D col = groundObj.AddComponent<BoxCollider2D>();
        col.size = new Vector2(30f, 1f);

        GameObject playerPrefab = Resources.Load<GameObject>("Prefabs/Player");
        playerObj = Object.Instantiate(playerPrefab, Vector3.zero, Quaternion.identity);
        player = playerObj.GetComponent<PlayerController>();
        health = playerObj.GetComponent<Health>();
        player.groundLayer = LayerMask.GetMask("Default");

        gmObj = new GameObject("GameManager");
        gameManager = gmObj.AddComponent<GameManager>();
    }

    [TearDown]
    public void TearDown()
    {
        if (playerObj != null) Object.DestroyImmediate(playerObj);
        if (groundObj != null) Object.DestroyImmediate(groundObj);
        if (gmObj != null) Object.DestroyImmediate(gmObj);
        if (extraObj != null) Object.DestroyImmediate(extraObj);
    }

    [UnityTest]
    public IEnumerator Corazon_AlTocarlo_RecuperaVida()
    {
        yield return null;
        health.TakeDamage(1); // Bajamos de 3 a 2

        GameObject heartPrefab = Resources.Load<GameObject>("Prefabs/Heart");
        extraObj = Object.Instantiate(heartPrefab, playerObj.transform.position, Quaternion.identity);

        yield return new WaitForFixedUpdate();

        Assert.AreEqual(3, health.CurrentHealth);
    }

    [UnityTest]
    public IEnumerator Pinchos_AlTocarlos_PierdeUnCorazon()
    {
        yield return new WaitForFixedUpdate();

        GameObject spikesPrefab = Resources.Load<GameObject>("Prefabs/Spikes");
        extraObj = Object.Instantiate(spikesPrefab, playerObj.transform.position, Quaternion.identity);

        // Esperamos varios pasos de física porque Spikes usa OnTriggerStay2D
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();

        Assert.AreEqual(2, health.CurrentHealth);
    }

    [UnityTest]
    public IEnumerator Enemigo_ChoqueLateral_PierdeUnCorazon()
    {
        yield return null;

        GameObject slimePrefab = Resources.Load<GameObject>("Prefabs/Slime");
        Vector3 posAlLado = playerObj.transform.position + new Vector3(0.5f, 0f, 0f);
        extraObj = Object.Instantiate(slimePrefab, posAlLado, Quaternion.identity);

        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();

        Assert.AreEqual(2, health.CurrentHealth);
    }

    [UnityTest]
    public IEnumerator DanoLetal_VidaACero_JugadorMuere()
    {
        yield return null;
        health.TakeDamage(3);

        Assert.AreEqual(0, health.CurrentHealth);
        Assert.IsTrue(health.IsDead);
    }

    [UnityTest]
    public IEnumerator AlMorir_GameManagerRestaUnaVida()
    {
        yield return null;
        yield return new WaitForFixedUpdate();

        health.Kill();
        yield return null;

        Assert.AreEqual(2, GameManager.Lives);
    }

    [UnityTest]
    public IEnumerator PerderTodasLasVidas_ActivaGameOver()
    {
        yield return null;
        yield return new WaitForFixedUpdate();

        for (int i = 0; i < 3; i++)
        {
            health.Kill();
            yield return null;

            if (GameManager.Lives > 0)
            {
                player.Respawn(player.SpawnPosition);
                yield return null;
            }
        }

        Assert.AreEqual(0, GameManager.Lives);
        Assert.IsTrue(gameManager.IsGameOver);
    }

    [UnityTest]
    public IEnumerator Invulnerabilidad_TrasGolpe_NoRecibeSegundoDano()
    {
        yield return null;

        health.TakeDamage(1); // Baja a 2 y activa 1s de invulnerabilidad
        yield return new WaitForFixedUpdate();
        health.TakeDamage(1); // Intenta golpear otra vez al instante

        Assert.AreEqual(2, health.CurrentHealth);
    }
}