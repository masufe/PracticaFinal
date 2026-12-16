using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class SpriteFaceTest
{
    private GameObject player;
    private PlayerController controller;
    private SpriteRenderer spriteRenderer;

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        GameObject prefab = Resources.Load<GameObject>("Prefabs/Player");
        Assert.IsNotNull(prefab);

        player = Object.Instantiate(prefab);
        player.transform.position = new Vector2(0, 10);

        controller = player.GetComponent<PlayerController>();
        spriteRenderer = player.GetComponent<SpriteRenderer>();

        yield return null;
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        if (player != null)
            Object.Destroy(player);

        yield return null;
    }

    private void SetGrounded(bool value)
    {
        typeof(PlayerController)
            .GetField("isGrounded", BindingFlags.NonPublic | BindingFlags.Instance)
            .SetValue(controller, value);
    }

    private Sprite GetSprite(string fieldName)
    {
        return (Sprite)typeof(PlayerController)
            .GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance)
            .GetValue(controller);
    }

    [UnityTest]
    public IEnumerator Player_SeMueveIzquierda_SpriteIzquierda()
    {
        // Arrange

        // Act
        controller.SetFacing(-1f);
        yield return null;

        // Assert
        Assert.IsTrue(spriteRenderer.flipX);
    }

    [UnityTest]
    public IEnumerator Player_SeMueveDerecha_SpriteDerecha()
    {
        // Arrange

        // Act
        controller.SetFacing(1f);
        yield return null;

        // Arrange
        Assert.IsFalse(spriteRenderer.flipX);
    }

    [UnityTest]
    public IEnumerator Player_RecibeDaño_SpriteDaño()
    {
        // Arrange

        // Act
        controller.Knockback(Vector3.left);
        controller.SendMessage("UpdateSprite");
        yield return null;

        // Assert
        Assert.AreEqual(GetSprite("hurtSprite"), spriteRenderer.sprite);
    }

    [UnityTest]
    public IEnumerator Player_Salta_SpriteSalto()
    {
        // Arrange
        SetGrounded(false);

        // Act
        controller.SendMessage("UpdateSprite");
        yield return null;

        // Assert
        Assert.AreEqual(GetSprite("jumpSprite"), spriteRenderer.sprite);
    }
}