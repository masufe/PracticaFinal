using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class CaerTest
{
    [UnityTest]
    public IEnumerator Player_CaeYEntraEnKillZone_Muere()
    {
        GameObject player = new GameObject("Player");

        player.AddComponent<SpriteRenderer>();

        Health health = player.AddComponent<Health>();

        BoxCollider2D playerCollider =
            player.AddComponent<BoxCollider2D>();

        playerCollider.isTrigger = false;

        GameObject zone = new GameObject("KillZone");

        BoxCollider2D zoneCollider =
            zone.AddComponent<BoxCollider2D>();

        zoneCollider.isTrigger = true;

        zone.AddComponent<KillZone>();

        player.transform.position = Vector2.zero;
        zone.transform.position = Vector2.zero;

        Physics2D.SyncTransforms();

        yield return new WaitForFixedUpdate();

        Assert.IsTrue(health.IsDead);
        Assert.AreEqual(0, health.CurrentHealth);

        Object.Destroy(player);
        Object.Destroy(zone);
    }
}
