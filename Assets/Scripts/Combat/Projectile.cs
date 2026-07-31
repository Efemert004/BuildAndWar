using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Projectile : MonoBehaviour
{
    private const float TravelDuration = 0.12f;

    private static Sprite cachedSprite;

    private SpriteRenderer spriteRenderer;
    private Coroutine travelRoutine;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = GetOrCreateSprite();
        spriteRenderer.sortingOrder = 50;
    }

    public void Fire(Vector3 from, Vector3 to)
    {
        if (travelRoutine != null)
        {
            StopCoroutine(travelRoutine);
        }

        transform.position = from;
        travelRoutine = StartCoroutine(TravelRoutine(from, to));
    }

    private IEnumerator TravelRoutine(Vector3 from, Vector3 to)
    {
        float elapsed = 0f;

        while (elapsed < TravelDuration)
        {
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(from, to, elapsed / TravelDuration);
            yield return null;
        }

        transform.position = to;
        travelRoutine = null;
        ObjectPoolManager.Instance.Release(gameObject);
    }

    private static Sprite GetOrCreateSprite()
    {
        if (cachedSprite != null)
        {
            return cachedSprite;
        }

        const int size = 8;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Bilinear;

        Vector2 center = new Vector2(size / 2f, size / 2f);
        float radius = size / 2f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center);
                float alpha = distance <= radius ? 1f : 0f;
                texture.SetPixel(x, y, new Color(1f, 0.85f, 0.2f, alpha));
            }
        }

        texture.Apply();

        const float desiredWorldSize = 0.75f;
        float pixelsPerUnit = size / desiredWorldSize;

        cachedSprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);
        return cachedSprite;
    }
}
