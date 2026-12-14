using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class SpriteDirectionTest
{
    [Test]
    public void Player_MiraALaIzq_SpriteIzq()
    {
        GameObject playerObject = new GameObject("Player");

        playerObject.AddComponent<Rigidbody2D>();
        playerObject.AddComponent<BoxCollider2D>();
        playerObject.AddComponent<SpriteRenderer>();

        PlayerController player = playerObject.AddComponent<PlayerController>();

        player.PlayerMovement(-1f, 0f);

        Assert.IsTrue(playerObject.GetComponent<SpriteRenderer>().flipX);

        Object.DestroyImmediate(playerObject);
    }
}
