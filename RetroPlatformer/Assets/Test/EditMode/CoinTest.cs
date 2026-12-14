using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class CoinTest
{
    [Test]
    public void Coin_ValorNormal_EsUno()
    {
        GameObject coinObject = new GameObject("Coin");

        Coin coin = coinObject.AddComponent<Coin>();

        Assert.AreEqual(1, coin.value);

        Object.DestroyImmediate(coinObject);
    }
    [Test]
    public void AddCoins_ContadorAumenta()
    {
        GameManager.AddCoins(1);
        Assert.AreEqual(1, GameManager.Coins);

        GameManager.AddCoins(1);
        Assert.AreEqual(2, GameManager.Coins);

        GameManager.AddCoins(2);
        Assert.AreEqual(4, GameManager.Coins);
    }
}
