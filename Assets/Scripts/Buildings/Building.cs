using UnityEngine;

public abstract class Building : SelectableDamageableEntity
{
    private const float VisualScale = 1f;

    [SerializeField] protected BuildingData data;

    private GridManager grid;
    private BoxCollider2D bodyCollider;

    public BuildingData Data => data;
    public Vector2Int OriginCell { get; private set; }

    public override Sprite Icon => data.Icon;
    public override string DisplayName => data.DisplayName;
    public override Faction Faction => data.Faction;
    protected override Color BaseTint => data.Tint;

    public virtual void Initialize(BuildingData buildingData, Vector2Int originCell, GridManager gridManager)
    {
        data = buildingData;
        OriginCell = originCell;
        grid = gridManager;

        InitializeHealth(data.MaxHealth);

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (bodyCollider == null)
        {
            bodyCollider = GetComponent<BoxCollider2D>();
        }

        transform.localScale = Vector3.one;
        spriteRenderer.sprite = data.Icon;
        spriteRenderer.color = data.Tint;

        ApplyFootprintSize(gridManager.cellSize);
        RefreshSortingOrder();
    }

    private void ApplyFootprintSize(float cellSize)
    {
        if (spriteRenderer.sprite == null)
        {
            return;
        }

        spriteRenderer.drawMode = SpriteDrawMode.Sliced;
        spriteRenderer.size = new Vector2(
            data.FootprintSize.x * cellSize * VisualScale,
            data.FootprintSize.y * cellSize * VisualScale
        );

        if (bodyCollider != null)
        {
            bodyCollider.size = spriteRenderer.size;
        }
    }

    protected override void HandleDeath()
    {
        float diameter = Mathf.Max(data.FootprintSize.x, data.FootprintSize.y) * grid.cellSize;
        ExplosionManager.Instance.Spawn(transform.position, diameter);

        grid.Occupancy.FreeArea(OriginCell, data.FootprintSize);
        ObjectPoolManager.Instance.Release(gameObject);
    }
}
