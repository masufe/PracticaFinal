using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using System.Reflection;
using UnityEngine.SceneManagement;

public class CoinTest
{
    private GameObject player;
    private GameObject coin;

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        GameManager.Coins = 0;

        SceneManager.LoadScene("Level1");
        yield return null;

        HUD hud = Object.FindFirstObjectByType<HUD>();
        Assert.IsNotNull(hud, "No se encontró el HUD.");

        GameObject playerPrefab = Resources.Load<GameObject>("Prefabs/Player");
        GameObject coinPrefab = Resources.Load<GameObject>("Prefabs/Coin");

        Assert.IsNotNull(playerPrefab);
        Assert.IsNotNull(coinPrefab);

        player = Object.Instantiate(playerPrefab);
        coin = Object.Instantiate(coinPrefab);

        player.transform.position = new Vector2(0, 0);
        coin.transform.position = new Vector2(100, 0);

        player.GetComponent<Rigidbody2D>().gravityScale = 0;
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        if (player != null)
            Object.Destroy(player);

        if (coin != null)
            Object.Destroy(coin);

        yield return null;

        player = null;
        coin = null;

        GameManager.Coins = 0;
    }

    [UnityTest]
    public IEnumerator Coin_CuandoJugadorLaRecoge_DesapareceYSumaUna()
    {
        // Arrange

        // Act
        coin.transform.position = player.transform.position;

        yield return new WaitForFixedUpdate();
        yield return null;

        // Assert
        Assert.AreEqual(1, GameManager.Coins);

        Assert.IsTrue(coin == null, "La moneda se destruye.");
    }

    [UnityTest]
    public IEnumerator HUD_AlCogerMoneda_ActualizaContadorPantalla()
    {
        // Arrange
        HUD hud = Object.FindFirstObjectByType<HUD>();

        // Act
        coin.transform.position = player.transform.position;

        yield return new WaitForFixedUpdate();
        yield return null;

        FieldInfo field = typeof(HUD).GetField(
            "coinsText",
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        Text coinsText = (Text)field.GetValue(hud);

        // Assert
        Assert.AreEqual(1, GameManager.Coins);
        Assert.AreEqual("x01", coinsText.text);
        Assert.IsTrue(coin == null);
    }
}