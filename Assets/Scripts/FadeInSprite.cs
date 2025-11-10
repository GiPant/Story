using System.Collections;
using UnityEngine;

public class SpriteFader : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public float fadeDuration = 1.0f;
    public float delayTime = 1.0f;

    private void Start()
    {
        // If spriteRenderer is not assigned, try to get it from the GameObject
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        // Set the sprite's initial color to fully transparent
        if (spriteRenderer != null)
            spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 0.0f);

        // Start the fading coroutine after the delay
        StartCoroutine(StartFadingAfterDelay());
    }

    IEnumerator StartFadingAfterDelay()
    {
        // Wait for the delay time
        yield return new WaitForSeconds(delayTime);

        // Start fading after the delay
        StartCoroutine(FadeInSprite());
    }

    IEnumerator FadeInSprite()
    {
        // Make sure spriteRenderer is not null
        if (spriteRenderer != null)
        {
            // Set the sprite's target color to fully opaque
            Color targetColor = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 1.0f);

            // Calculate the fade increment based on duration
            float fadeIncrement = Time.deltaTime / fadeDuration;

            // Fade in the sprite
            while (spriteRenderer.color.a < 1.0f)
            {
                spriteRenderer.color = Color.Lerp(spriteRenderer.color, targetColor, fadeIncrement);
                yield return null;
            }
        }
        else
        {
            Debug.LogError("SpriteRenderer not assigned to SpriteFader script or GameObject.");
        }
    }
}
