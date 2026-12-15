using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class MovimientoPlayTest
{
    private GameObject playerObj;
    private GameObject groundObj;
    private PlayerController player;

    [SetUp]
    public void SetUp()
    {
        // Creamos un suelo para que no caiga por gravedad
        groundObj = new GameObject("Ground");
        groundObj.transform.position = new Vector3(0f, -1f, 0f);
        BoxCollider2D col = groundObj.AddComponent<BoxCollider2D>();
        col.size = new Vector2(20f, 1f);

        // Instanciamos el jugador
        GameObject prefab = Resources.Load<GameObject>("Prefabs/Player");
        playerObj = Object.Instantiate(prefab, Vector3.zero, Quaternion.identity);
        player = playerObj.GetComponent<PlayerController>();
        player.groundLayer = LayerMask.GetMask("Default");

        // Desactivamos Update() para que no lea el teclado vacío y pise la velocidad del test
        player.enabled = false;
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(playerObj);
        Object.DestroyImmediate(groundObj);
    }

    [UnityTest]
    public IEnumerator Player_MoverDerecha_AumentaPosicionX()
    {
        float posInicialX = playerObj.transform.position.x;

        // Movemos a la derecha durante 10 pasos de física
        for (int i = 0; i < 10; i++)
        {
            player.PlayerMovement(1f, 0f);
            yield return new WaitForFixedUpdate();
        }

        Assert.Greater(playerObj.transform.position.x, posInicialX);
    }

    [UnityTest]
    public IEnumerator Player_MoverIzquierda_DisminuyePosicionX()
    {
        float posInicialX = playerObj.transform.position.x;

        for (int i = 0; i < 10; i++)
        {
            player.PlayerMovement(-1f, 0f);
            yield return new WaitForFixedUpdate();
        }

        Assert.Less(playerObj.transform.position.x, posInicialX);
    }

    [UnityTest]
    public IEnumerator Player_Salto_AumentaPosicionY()
    {
        // Esperamos a que toque el suelo
        for (int i = 0; i < 15; i++)
            yield return new WaitForFixedUpdate();

        float posInicialY = playerObj.transform.position.y;

        player.Bounce();
        for (int i = 0; i < 5; i++)
            yield return new WaitForFixedUpdate();

        Assert.Greater(playerObj.transform.position.y, posInicialY);
    }
}