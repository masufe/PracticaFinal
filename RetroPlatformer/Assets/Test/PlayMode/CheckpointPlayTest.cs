using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class CheckpointPlayTest
{
    private GameObject playerObj;
    private GameObject groundObj;
    private GameObject gmObj;
    private GameObject checkpointObj;
    private PlayerController player;
    private Health health;
    private Checkpoint checkpoint;

    [SetUp]
    public void SetUp()
    {
        // Arrange: borramos si quedó algún GameManager viejo y preparamos el escenario limpio
        GameManager viejoGm = Object.FindFirstObjectByType<GameManager>();
        if (viejoGm != null) Object.DestroyImmediate(viejoGm.gameObject);

        GameManager.Lives = GameManager.StartingLives;

        groundObj = new GameObject("Ground");
        groundObj.transform.position = new Vector3(0f, 49f, 0f);
        BoxCollider2D col = groundObj.AddComponent<BoxCollider2D>();
        col.size = new Vector2(40f, 1f);

        GameObject playerPrefab = Resources.Load<GameObject>("Prefabs/Player");
        playerObj = Object.Instantiate(playerPrefab, new Vector3(0f, 50f, 0f), Quaternion.identity);
        player = playerObj.GetComponent<PlayerController>();
        health = playerObj.GetComponent<Health>();
        player.groundLayer = LayerMask.GetMask("Default");

        gmObj = new GameObject("GameManager");
        gmObj.AddComponent<GameManager>();

        checkpointObj = new GameObject("Checkpoint");
        checkpointObj.transform.position = new Vector3(5f, 50f, 0f);
        BoxCollider2D cpCol = checkpointObj.AddComponent<BoxCollider2D>();
        cpCol.size = new Vector2(2f, 2f);
        cpCol.isTrigger = true;
        checkpoint = checkpointObj.AddComponent<Checkpoint>();
    }

    [TearDown]
    public void TearDown()
    {
        if (playerObj != null) Object.DestroyImmediate(playerObj);
        if (groundObj != null) Object.DestroyImmediate(groundObj);
        if (gmObj != null) Object.DestroyImmediate(gmObj);
        if (checkpointObj != null) Object.DestroyImmediate(checkpointObj);
    }

    [UnityTest]
    public IEnumerator Checkpoint_AlTocarlo_SeActivaYGuardaPosicion()
    {
        yield return null;

        // Act: movemos al jugador encima del checkpoint
        playerObj.transform.position = checkpointObj.transform.position;
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();

        // Assert: se activa y guarda esa posición como punto de respawn
        Assert.IsTrue(checkpoint.isActivated);
        Assert.AreEqual(checkpointObj.transform.position, player.SpawnPosition);
    }

    [UnityTest]
    public IEnumerator Respawn_SinCheckpoint_VuelveAlInicio()
    {
        yield return null;

        // Act: avanzamos sin tocar el checkpoint y matamos al jugador
        playerObj.transform.position = new Vector3(2f, 50f, 0f);
        health.Kill();
        yield return new WaitForSeconds(1.2f);

        // Assert: vuelve al punto inicial (X = 0)
        Assert.AreEqual(0f, playerObj.transform.position.x);
    }

    [UnityTest]
    public IEnumerator Respawn_ConCheckpointActivado_ReapareceEnCheckpoint()
    {
        yield return null;

        // Act: tocamos el checkpoint en 5, avanzamos a 10 y morimos
        playerObj.transform.position = checkpointObj.transform.position;
        playerObj.GetComponent<Rigidbody2D>().position = checkpointObj.transform.position;
        yield return null;
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();

        playerObj.transform.position = new Vector3(10f, 50f, 0f);
        health.Kill();
        yield return new WaitForSeconds(1.2f);

        // Assert: reaparece en el checkpoint
        Assert.AreEqual(5, Mathf.RoundToInt(playerObj.transform.position.x));
    }
}