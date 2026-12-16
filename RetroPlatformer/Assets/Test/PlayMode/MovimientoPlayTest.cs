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
        // Creamos el suelo en Y = 49 
        groundObj = new GameObject("Ground");
        groundObj.transform.position = new Vector3(0f, 49f, 0f); // Creamos el suelo por encima de lo que sería el nivel 1 para evitar solapamientos o que el personaje no este donde debe
        BoxCollider2D col = groundObj.AddComponent<BoxCollider2D>();
        col.size = new Vector2(20f, 1f); // Le ponemos un collider a ese suelo

        // Creamos al jugador ahora por encima de esa posicion en 50f en vez de 49 para que siempre aparezca arriba y le decimos que la capa del suelo es la "Default"
        GameObject prefab = Resources.Load<GameObject>("Prefabs/Player");
        playerObj = Object.Instantiate(prefab, new Vector3(0f, 50f, 0f), Quaternion.identity);
        player = playerObj.GetComponent<PlayerController>();
        player.groundLayer = LayerMask.GetMask("Default");

        // Desactivamos el Update() del jugador para que no lea el teclado vacío y frene al personaje durante el test
        player.enabled = false;
    }

    [TearDown]
    public void TearDown()
    {
        // Si existen el suelo o el player, directamente se eliminan para no dejar código residual o que no sirva
        if (playerObj != null) Object.DestroyImmediate(playerObj);
        if (groundObj != null) Object.DestroyImmediate(groundObj);
    }

    [UnityTest]
    public IEnumerator Player_MoverDerecha_AumentaPosicionX()
    {
        yield return null;
        float posInicialX = playerObj.transform.position.x;

        // Movemos a la derecha durante 10 pasos
        for (int i = 0; i < 10; i++)
        {
            player.PlayerMovement(1f, 0f);
            yield return new WaitForFixedUpdate();
        }

        // Lo comprobamos viendo que la posicion final es superior que en la que empezó 
        Assert.Greater(playerObj.transform.position.x, posInicialX);
    }

    [UnityTest]
    public IEnumerator Player_MoverIzquierda_DisminuyePosicionX()
    {
        yield return null;
        float posInicialX = playerObj.transform.position.x;

        // Movemos a la izquierda con el -1 10 pasos de nuevo
        for (int i = 0; i < 10; i++)
        {
            player.PlayerMovement(-1f, 0f);
            yield return new WaitForFixedUpdate();
        }

        // Lo comprobamos viendo que la posicion final es menor que en la que empezó 
        Assert.Less(playerObj.transform.position.x, posInicialX);
    }

    [UnityTest]
    public IEnumerator Player_Salto_AumentaPosicionY()
    {
        // Esperamos a que toque el suelo porque esta en 50 no en 49
        for (int i = 0; i < 15; i++)
            yield return new WaitForFixedUpdate();

        float posInicialY = playerObj.transform.position.y;

        // Le aplicamos un impulso en vertical
        player.Bounce();
        for (int i = 0; i < 5; i++)
            yield return new WaitForFixedUpdate();

        // Comprueba de nuevo que la posicion vertical es superior a la que se encontraba en un inicio
        Assert.Greater(playerObj.transform.position.y, posInicialY);
    }
}