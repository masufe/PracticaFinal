using System.CodeDom;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class CoinTest
{
    [SetUp]
    public void SetUp()
    {
        GameManager.Coins = 0;
    }

    [TearDown]
    public void TearDown()
    {
        GameManager.Coins = 0;
    }

    [Test]
    public void Coin_ValorNormal_EsUno()
    {
        // Arrange
        GameObject coinObject = new GameObject("Coin");
        Coin coin = coinObject.AddComponent<Coin>();

        // Act

        // Assert
        Assert.AreEqual(1, coin.value);

        // Destroy
        Object.DestroyImmediate(coinObject);
    }

    [Test]
    public void AddCoins_Positivo_ContadorAumenta()
    {
        // Arrange

        // Act
        GameManager.AddCoins(1);
        GameManager.AddCoins(1);

        // Assert
        Assert.AreEqual(2, GameManager.Coins);
    }
    

    [Test]
    public void AddCoins_Negativo_NoHaceNada()
    {
        // Arrange

        // Act
        GameManager.AddCoins(-1);
        GameManager.AddCoins(-1);

        // Assert
        Assert.AreEqual(0, GameManager.Coins);
    }

    [Test]
    public void AddCoins_Cero_NoHaceNada()
    {
        // Arrange

        // Act
        GameManager.AddCoins(0);

        // Assert
        Assert.AreEqual(0, GameManager.Coins);
    }

    [Test]
    public void ResetCoins_ReiniciaMonedas()
    {
        // Arrange
        GameManager.Coins = 5;

        // Act
        GameManager.ResetCoins();

        // Assert
        Assert.AreEqual(0, GameManager.Coins);
    }
}
