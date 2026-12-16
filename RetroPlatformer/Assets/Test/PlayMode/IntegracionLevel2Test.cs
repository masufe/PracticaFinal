using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class IntegracionLevel2Test
{
    [UnitySetUp]
    public IEnumerator SetUp()
    {
        // Arrange: reiniciamos y volvemos a cargar la escena Level 2
        GameManager.Lives = GameManager.StartingLives;
        GameManager.Coins = 0;

        SceneManager.LoadScene("Level2");
        yield return null;
        yield return new WaitForFixedUpdate();
    }

    [UnityTest]
    public IEnumerator EscenaLevel2_CargaElementosBasicosCorrectamente()
    {
        // Act: buscamos los objetos principales en la escena
        PlayerController player = Object.FindFirstObjectByType<PlayerController>();
        GameManager gm = Object.FindFirstObjectByType<GameManager>();
        Goal goal = Object.FindFirstObjectByType<Goal>();
        CameraFollow cam = Object.FindFirstObjectByType<CameraFollow>();

        // Assert: comprobamos que no falta ninguno
        Assert.IsNotNull(player);
        Assert.IsNotNull(gm);
        Assert.IsNotNull(goal);
        Assert.IsNotNull(cam);

        yield return null;
    }

    [UnityTest]
    public IEnumerator EscenaLevel2_ActivarCheckpointYMorir_ReapareceEnCheckpoint()
    {
        PlayerController player = Object.FindFirstObjectByType<PlayerController>();
        Health health = player.GetComponent<Health>();
        Checkpoint checkpoint = Object.FindFirstObjectByType<Checkpoint>();

        // Act: movemos al jugador hasta el checkpoint
        player.transform.position = checkpoint.transform.position;
        player.GetComponent<Rigidbody2D>().position = checkpoint.transform.position;
        yield return null;
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
        Assert.IsTrue(checkpoint.isActivated);

        // Avanzamos un poco y matamos al jugador
        player.transform.position += new Vector3(2f, 0f, 0f);
        health.Kill();
        yield return new WaitForSeconds(1.2f);

        // Assert: reaparece en la misma X del checkpoint y pierde 1 vida
        Assert.AreEqual(Mathf.RoundToInt(checkpoint.transform.position.x), Mathf.RoundToInt(player.transform.position.x));
        Assert.AreEqual(2, GameManager.Lives);
    }

    [UnityTest]
    public IEnumerator EscenaLevel2_LlegarALaMetaFinal_ActivaVictoria()
    {
        PlayerController player = Object.FindFirstObjectByType<PlayerController>();
        GameManager gm = Object.FindFirstObjectByType<GameManager>();
        Goal goal = Object.FindFirstObjectByType<Goal>();

        // Act: llevamos al jugador hasta la meta del Level 2
        player.transform.position = goal.transform.position;
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();

        // Assert: se completa el nivel y salta la victoria
        Assert.IsTrue(gm.IsLevelComplete);
        Assert.IsTrue(gm.IsVictory);
    }
}