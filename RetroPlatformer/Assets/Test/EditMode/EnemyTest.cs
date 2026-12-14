using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class EnemyTests
{
    [Test]
    public void Enemy01_DañoEsUno()
    {
        GameObject enemyObject = new GameObject("Enemy01");

        Enemy enemy = enemyObject.AddComponent<Enemy>();

        enemy.damage = 1;

        Assert.AreEqual(1, enemy.damage);

        Object.DestroyImmediate(enemyObject);
    }

    [Test]
    public void Enemy02_DamageIsTwo()
    {
        GameObject enemyObject = new GameObject("Enemy02");

        Enemy enemy = enemyObject.AddComponent<Enemy>();

        enemy.damage = 2;

        Assert.AreEqual(2, enemy.damage);

        Object.DestroyImmediate(enemyObject);
    }

}

