using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class VidaPlayTest
{
    private GameObject playerObj;
    private GameObject groundObj;
    private GameObject gmObj;
    private GameObject extraObj;
    private PlayerController player;
    private Health health;
    private GameManager gameManager;

    [SetUp]
    public void SetUp()
    {
        // Volvemos a poner la velocidad normal del juego por si un test anterior (como la victoria en Level2) lo pausó
        Time.timeScale = 1f;

        // Si quedó algún GameManager o Player de Level1/Level2, los borramos para que no interfieran
        GameManager viejoGm = Object.FindFirstObjectByType<GameManager>();
        if (viejoGm != null) Object.DestroyImmediate(viejoGm.gameObject);

        PlayerController viejoPlayer = Object.FindFirstObjectByType<PlayerController>();
        if (viejoPlayer != null) Object.DestroyImmediate(viejoPlayer.gameObject);

        // Reiniciamos vidas a 3 y monedas a 0
        GameManager.Lives = GameManager.StartingLives;
        GameManager.Coins = 0;

        // Creamos el suelo en 49
        groundObj = new GameObject("Ground");
        groundObj.transform.position = new Vector3(0f, 49f, 0f);
        BoxCollider2D col = groundObj.AddComponent<BoxCollider2D>();
        col.size = new Vector2(30f, 1f);

        // Creamos al jugador encima del suelo en 50
        GameObject playerPrefab = Resources.Load<GameObject>("Prefabs/Player");
        playerObj = Object.Instantiate(playerPrefab, new Vector3(0f, 50f, 0f), Quaternion.identity);
        player = playerObj.GetComponent<PlayerController>();
        health = playerObj.GetComponent<Health>();
        player.groundLayer = LayerMask.GetMask("Default");

        // Creamos el GameManager
        gmObj = new GameObject("GameManager");
        gameManager = gmObj.AddComponent<GameManager>();
    }

    [TearDown]
    public void TearDown()
    {
        // Eliminamos todos los objetos que hemos creado en el test para que no se queden en la escena y no sean residuales a largo plazo
        if (playerObj != null) Object.DestroyImmediate(playerObj);
        if (groundObj != null) Object.DestroyImmediate(groundObj);
        if (gmObj != null) Object.DestroyImmediate(gmObj);
        if (extraObj != null) Object.DestroyImmediate(extraObj);
    }

    [UnityTest]
    public IEnumerator Corazon_AlTocarlo_RecuperaVida()
    {
        yield return null;
        // Le quitamos un corazón primero para poder probar que se cura
        health.TakeDamage(1);

        // Creamos un corazón justo encima de la posición del jugador para que lo toque
        GameObject heartPrefab = Resources.Load<GameObject>("Prefabs/Heart");
        extraObj = Object.Instantiate(heartPrefab, playerObj.transform.position, Quaternion.identity);

        // Esperamos a que detecte el choque y comprobamos que vuelve a tener 3
        yield return new WaitForFixedUpdate();

        // Comprobamos que está con 3 de vida de nuevo
        Assert.AreEqual(3, health.CurrentHealth);
    }

    [UnityTest]
    public IEnumerator Pinchos_AlTocarlos_PierdeUnCorazon()
    {
        yield return new WaitForFixedUpdate();

        // Creamos los pinchos encima del jugador
        GameObject spikesPrefab = Resources.Load<GameObject>("Prefabs/Spikes");
        extraObj = Object.Instantiate(spikesPrefab, playerObj.transform.position, Quaternion.identity);

        // Esperamos varios pasos de física porque los pinchos hacen daño mientras estás encima (OnTriggerStay2D)
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();

        // Comprobamos que ha bajado de 3 a 2 corazones
        Assert.AreEqual(2, health.CurrentHealth);
    }

    [UnityTest]
    public IEnumerator Enemigo_ChoqueLateral_PierdeUnCorazon()
    {
        yield return null;

        // Creamos un enemigo justo al lado del jugador (a la misma altura para que sea choque lateral y no pisotón)
        GameObject slimePrefab = Resources.Load<GameObject>("Prefabs/Slime");
        Vector3 posAlLado = playerObj.transform.position + new Vector3(0.5f, 0f, 0f);
        extraObj = Object.Instantiate(slimePrefab, posAlLado, Quaternion.identity);

        // Esperamos a que choquen y comprobamos que le quita un corazón
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();

        Assert.AreEqual(2, health.CurrentHealth);
    }

    [UnityTest]
    public IEnumerator DanoLetal_VidaACero_JugadorMuere()
    {
        yield return null;
        // Le quitamos los 3 corazones de golpe
        health.TakeDamage(3);

        // Comprobamos que su vida se queda en 0 y que el estado de muerto pasa a true
        Assert.AreEqual(0, health.CurrentHealth);
        Assert.IsTrue(health.IsDead);
    }

    [UnityTest]
    public IEnumerator AlMorir_GameManagerRestaUnaVida()
    {
        yield return null;
        yield return new WaitForFixedUpdate();

        // Matamos al jugador y esperamos un frame a que el GameManager se entere
        health.Kill();
        yield return null;

        // Comprobamos que las vidas totales bajan de 3 a 2
        Assert.AreEqual(2, GameManager.Lives);
    }

    [UnityTest]
    public IEnumerator PerderTodasLasVidas_ActivaGameOver()
    {
        yield return null;
        yield return new WaitForFixedUpdate();

        // Repetimos el proceso 3 veces para quitarle las 3 vidas
        for (int i = 0; i < 3; i++)
        {
            health.Kill();
            yield return null;

            // Si todavía le quedan vidas, lo revivimos para poder volver a matarlo
            if (GameManager.Lives > 0)
            {
                player.Respawn(player.SpawnPosition);
                yield return null;
            }
        }

        // Comprobamos que ya no le quedan vidas y que salta la pantalla de Game Over
        Assert.AreEqual(0, GameManager.Lives);
        Assert.IsTrue(gameManager.IsGameOver);
    }

    [UnityTest]
    public IEnumerator Invulnerabilidad_TrasGolpe_NoRecibeSegundoDano()
    {
        yield return null;

        // Le hacemos un golpe para que baje a 2 corazones y active el tiempo de invulnerabilidad
        health.TakeDamage(1);
        yield return new WaitForFixedUpdate();
        // Intentamos hacerle otro golpe justo después antes de que se le pase
        health.TakeDamage(1);

        // Comprobamos que sigue teniendo 2 corazones y no le ha afectado el segundo golpe
        Assert.AreEqual(2, health.CurrentHealth);
    }
}