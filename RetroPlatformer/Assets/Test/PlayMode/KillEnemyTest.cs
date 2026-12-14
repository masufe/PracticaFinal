using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class KillEnemyTest
{
    [UnityTest]
    public IEnumerator Enemigo_AlMorir_SeDesactivanComponentes()
    {
        // Arrange
        GameObject prefab = Resources.Load<GameObject>("Prefabs/Slime");

        GameObject enemigoObjeto = Object.Instantiate(prefab);

        Enemy enemigo = enemigoObjeto.GetComponent<Enemy>();
        Rigidbody2D rb = enemigoObjeto.GetComponent<Rigidbody2D>();
        Collider2D col = enemigoObjeto.GetComponent<Collider2D>();

        // Act
        enemigo.SendMessage("Die");

        // Assert
        Assert.IsTrue(enemigo.IsDead);
        Assert.IsFalse(rb.simulated);
        Assert.IsFalse(col.enabled);

        Assert.AreEqual(Vector2.zero, rb.linearVelocity);
        yield return new WaitForSeconds(0.5f);

        Assert.IsTrue(enemigoObjeto == null);
    }

    [UnityTest]
    public IEnumerator Slime_JugadorSaltaEncima_EnemigoMuere()
    {
        // Arrange
        GameObject prefabEnemigo = Resources.Load<GameObject>("Prefabs/Slime");
        GameObject enemigoObjeto = Object.Instantiate(prefabEnemigo);
        Enemy enemigo = enemigoObjeto.GetComponent<Enemy>();

        GameObject jugadorObjeto = new GameObject("JugadorTest");

        Rigidbody2D rbJugador = jugadorObjeto.AddComponent<Rigidbody2D>();
        rbJugador.gravityScale = 1;

        jugadorObjeto.AddComponent<BoxCollider2D>();
        jugadorObjeto.AddComponent<SpriteRenderer>();

        PlayerController jugador =
            jugadorObjeto.AddComponent<PlayerController>();

        Rigidbody2D rbEnemigo =
            enemigoObjeto.GetComponent<Rigidbody2D>();

        rbEnemigo.gravityScale = 0;
        rbEnemigo.linearVelocity = Vector2.zero;

        // Act
        Collider2D colEnemigo = enemigoObjeto.GetComponent<Collider2D>();

        Collider2D colJugador = jugadorObjeto.GetComponent<Collider2D>();

        jugadorObjeto.transform.position = new Vector2(enemigoObjeto.transform.position.x, colEnemigo.bounds.max.y + colJugador.bounds.extents.y + 0.5f);

        rbJugador.linearVelocity = new Vector2(0, -5);
        
        float tiempoEspera = 2f;

        while (!enemigo.IsDead && tiempoEspera > 0)
        {
            tiempoEspera -= Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        // Assert
        Assert.IsTrue(enemigo.IsDead, "El enemigo debería morir cuando el jugador salta encima.");
        Assert.Greater(rbJugador.linearVelocity.y, 0, "El jugador debería rebotar al matar.");

        // Destroy
        Object.Destroy(jugadorObjeto);
        Object.Destroy(enemigoObjeto);
    }

    [UnityTest]
    public IEnumerator BigSlime_JugadorSaltaEncima_EnemigoMuere()
    {
        // Arrange
        GameObject prefabEnemigo = Resources.Load<GameObject>("Prefabs/BigSlime");
        GameObject enemigoObjeto = Object.Instantiate(prefabEnemigo);
        Enemy enemigo = enemigoObjeto.GetComponent<Enemy>();

        GameObject jugadorObjeto = new GameObject("JugadorTest");

        Rigidbody2D rbJugador = jugadorObjeto.AddComponent<Rigidbody2D>();
        rbJugador.gravityScale = 1;

        jugadorObjeto.AddComponent<BoxCollider2D>();
        jugadorObjeto.AddComponent<SpriteRenderer>();

        PlayerController jugador =
            jugadorObjeto.AddComponent<PlayerController>();

        Rigidbody2D rbEnemigo =
            enemigoObjeto.GetComponent<Rigidbody2D>();

        rbEnemigo.gravityScale = 0;
        rbEnemigo.linearVelocity = Vector2.zero;

        // Act
        Collider2D colEnemigo = enemigoObjeto.GetComponent<Collider2D>();

        Collider2D colJugador = jugadorObjeto.GetComponent<Collider2D>();

        jugadorObjeto.transform.position = new Vector2(enemigoObjeto.transform.position.x, colEnemigo.bounds.max.y + colJugador.bounds.extents.y + 0.5f);

        rbJugador.linearVelocity = new Vector2(0, -5);

        float tiempoEspera = 2f;

        while (!enemigo.IsDead && tiempoEspera > 0)
        {
            tiempoEspera -= Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        // Assert
        Assert.IsTrue(enemigo.IsDead, "El enemigo debería morir cuando el jugador salta encima.");
        Assert.Greater(rbJugador.linearVelocity.y, 0, "El jugador debería rebotar al matar.");

        // Destroy
        Object.Destroy(jugadorObjeto);
        Object.Destroy(enemigoObjeto);
    }

}
