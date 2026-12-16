using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using System.Reflection;

public class CoinTest
{
    private GameObject player;
    private GameObject coin;

    [SetUp]
    public void SetUp()
    {
        GameManager.Coins = 0;

        GameObject playerPrefab = Resources.Load<GameObject>("Prefabs/Player");
        GameObject coinPrefab = Resources.Load<GameObject>("Prefabs/Coin");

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

        GameManager.Coins = 0;
    }

    [UnityTest]
    public IEnumerator Coin_CuandoJugadorLaRecoge_Desaparece()
    {
        // Arrange

        // Act
        coin.transform.position = player.transform.position;

        yield return new WaitForFixedUpdate();
        yield return null;

        // Assert
        Assert.IsTrue(coin == null, "La moneda no ha desaparecido.");
    }
}