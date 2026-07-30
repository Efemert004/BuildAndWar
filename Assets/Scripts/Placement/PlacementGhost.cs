using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PlacementGhost : MonoBehaviour
{
    private static readonly Color ValidColor = new Color(0.4f, 1f, 0.4f, 0.6f);
    private static readonly Color InvalidColor = new Color(1f, 0.3f, 0.3f, 0.6f);

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sortingOrder = 100;
    }

    public void Setup(Sprite sprite, Vector2 worldSize)
    {
        spriteRenderer.sprite = sprite;
        spriteRenderer.drawMode = SpriteDrawMode.Sliced;
        spriteRenderer.size = worldSize;
    }

    public void SetValid(bool isValid)
    {
        spriteRenderer.color = isValid ? ValidColor : InvalidColor;
    }
}
