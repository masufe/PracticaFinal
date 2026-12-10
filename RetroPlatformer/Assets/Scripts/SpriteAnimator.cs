using UnityEngine;

// Animación "retro": va cambiando de sprite unas cuantas veces por segundo.
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteAnimator : MonoBehaviour
{
    public Sprite[] frames;
    public float framesPerSecond = 6f;

    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (frames == null || frames.Length == 0)
        {
            return;
        }

        int frame = Mathf.FloorToInt(Time.time * framesPerSecond) % frames.Length;
        spriteRenderer.sprite = frames[frame];
    }
}
