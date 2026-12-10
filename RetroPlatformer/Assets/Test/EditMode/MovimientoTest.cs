using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class MovimientoTest
{
    [Test]
    public void PlayerMovement_SeMueveALaDerecha_JugadorVaALaDerecha()
    {
        // Arrange
        GameObject playerObject = new GameObject("Player"); // creamos el jugador
        Rigidbody2D rb = playerObject.AddComponent<Rigidbody2D>(); // creamos el rigidbody y se lo añadimos al jugador
        PlayerController player = playerObject.GetComponent<PlayerController>(); // añadimos el script que controla al jugador
        player.speed = 5.0f; // cambiamos la velocidad base del jugador al moverse
        rb.linearVelocity = Vector2.zero; // hacer que el jugador no se mueva

        // Act
        player.PlayerMovement(1.0f, 0.0f); // 1 mov hacia la derecha porque es positivo, 0 porque la plataforma no se mueve

        // Assert
        Assert.AreEqual(5f, rb.linearVelocity.x); // comprueba que la velocidad establecida es efectivamente la que consigue el jugador
    }
}
