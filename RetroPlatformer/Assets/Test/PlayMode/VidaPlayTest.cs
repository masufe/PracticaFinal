using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class VidaPlayTest
{
    private GameObject playerObj;
    private GameObject groundObj;
    private GameObject gmObj;
    private GameObject extraObj;
    private PlayerController player;
    private Health health;
    private GameManager gameManager;
    private static int numeroEscena = 1;

    [SetUp]
    public void SetUp()
    {
        Time.timeScale = 1f;

        Scene escenaLimpia = SceneManager.CreateScene("TestVida_" + numeroEscena);
        numeroEscena++;
        SceneManager.SetActiveScene(escenaLimpia);

        GameManager viejoGm = Object.FindFirstObjectByType<GameManager>();
        if (viejoGm != null) Object.DestroyImmediate(viejoGm.gameObject);

        PlayerController viejoPlayer = Object.FindFirstObjectByType<PlayerController>();
        if (viejoPlayer != null) Object.DestroyImmediate(viejoPlayer.gameObject);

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
        health.TakeDamage(1);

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

        health.TakeDamage(1);
        yield return new WaitForFixedUpdate();
        health.TakeDamage(1);

        Assert.AreEqual(2, health.CurrentHealth);
    }
}