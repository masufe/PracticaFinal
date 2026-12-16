using NUnit.Framework;
using UnityEngine;

public class MovimientoTest
{
    private GameObject playerObject;
    private Rigidbody2D rb;
    private PlayerController player;

    [SetUp]
    public void SetUp()
    {
        GameObject prefab = Resources.Load<GameObject>("Prefabs/Player");
        playerObject = Object.Instantiate(prefab);
        player = playerObject.GetComponent<PlayerController>();
        rb = playerObject.GetComponent<Rigidbody2D>();

        player.Awake(); // He cambiado a public el awake de player controller para poder llamarlo desde aquí y quedarme con las propiedades y lo llamo en el setup para solucionar el problema de que los valores diesen null

        player.speed = 5f;
        player.jumpForce = 14f;
        player.stompBounce = 10f;
        rb.linearVelocity = Vector2.zero;
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(playerObject);
    }

    [Test]
    public void PlayerMovement_Derecha_VelocidadPositiva()
    {
        // Act: movemos a la derecha (1) sin plataforma móvil (0)
        player.PlayerMovement(1f, 0f);

        // Assert: la velocidad en X debe ser 5
        Assert.AreEqual(5f, rb.linearVelocity.x);
    }

    [Test]
    public void PlayerMovement_Izquierda_VelocidadNegativa()
    {
        // Act: movemos a la izquierda (-1)
        player.PlayerMovement(-1f, 0f);

        // Assert: la velocidad en X debe ser -5
        Assert.AreEqual(-5f, rb.linearVelocity.x);
    }

    [Test]
    public void PlayerJump_SinPulsarTecla_NoSalta()
    {
        // Act: llamamos a saltar sin haber pulsado botón ni tocar suelo
        player.PlayerJump();

        // Assert: la velocidad vertical sigue en 0
        Assert.AreEqual(0f, rb.linearVelocity.y);
    }

    [Test]
    public void Bounce_ImpulsoVertical_VelocidadHaciaArriba()
    {
        // Act: aplicamos el impulso vertical
        player.Bounce();

        // Assert: la velocidad vertical sube a 10
        Assert.AreEqual(10f, rb.linearVelocity.y);
    }
}