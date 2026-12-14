using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class EnemyTests
{
    [Test]
    public void Slime_DañoEsUno()
    {
        // Arrange
        GameObject prefab = Resources.Load<GameObject>("Prefabs/Slime");

        Enemy enemigo = prefab.GetComponent<Enemy>();

        // Act

        //Assert
        Assert.IsNotNull(enemigo);
        Assert.AreEqual(1, enemigo.damage);
    }

    [Test]
    public void BigSlime_DañoEsDos()
    {
        // Arrange
        GameObject prefab = Resources.Load<GameObject>("Prefabs/BigSlime");

        Enemy enemigo = prefab.GetComponent<Enemy>();

        // Act

        // Assert
        Assert.IsNotNull(enemigo);
        Assert.AreEqual(2, enemigo.damage);
    }
}

