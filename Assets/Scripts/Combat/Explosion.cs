using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Explosion : MonoBehaviour
{
    private const float Duration = 0.45f;
    private const float StartScaleRatio = 0.4f;
    private const float EndScaleRatio = 1.4f;
    private const float FadeStartRatio = 0.55f;

    private static Sprite cachedSprite;

    private SpriteRenderer spriteRenderer;
    private Coroutine playRoutine;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = GetOrCreateSprite();
        spriteRenderer.sortingOrder = 60;
    }

    public void Play(Vector3 position, float diameter)
    {
        if (playRoutine != null)
        {
            StopCoroutine(playRoutine);
        }

        transform.position = position;
        playRoutine = StartCoroutine(PlayRoutine(diameter));
    }

    private IEnumerator PlayRoutine(float diameter)
    {
        float elapsed = 0f;
        Color color = spriteRenderer.color;

        while (elapsed < Duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / Duration;

            float scale = Mathf.Lerp(diameter * StartScaleRatio, diameter * EndScaleRatio, t);
            transform.localScale = Vector3.one * scale;

            color.a = t < FadeStartRatio ? 1f : 1f - (t - FadeStartRatio) / (1f - FadeStartRatio);
            spriteRenderer.color = color;

            yield return null;
        }

        playRoutine = null;
        ObjectPoolManager.Instance.Release(gameObject);
    }

    private static Sprite GetOrCreateSprite()
    {
        if (cachedSprite != null)
        {
            return cachedSprite;
        }

        const int size = 32;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Bilinear;

        Vector2 center = new Vector2(size / 2f, size / 2f);
        float radius = size / 2f;
        const float solidRadiusRatio = 0.55f;
        Color core = new Color(1f, 0.95f, 0.55f, 1f);
        Color mid = new Color(1f, 0.45f, 0.05f, 1f);
        Color edge = new Color(0.6f, 0.05f, 0f, 0f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center);
                float t = Mathf.Clamp01(distance / radius);

                Color pixel = t < solidRadiusRatio
                    ? Color.Lerp(core, mid, t / solidRadiusRatio)
                    : Color.Lerp(mid, edge, (t - solidRadiusRatio) / (1f - solidRadiusRatio));

                texture.SetPixel(x, y, pixel);
            }
        }

        texture.Apply();

        const float desiredWorldSize = 1f;
        float pixelsPerUnit = size / desiredWorldSize;

        cachedSprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);
        return cachedSprite;
    }
}
