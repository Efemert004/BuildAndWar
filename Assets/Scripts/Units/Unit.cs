using UnityEngine;

public abstract class Unit : SelectableDamageableEntity
{
    // Public so EntityFactory (and tests) can predict a unit's real world-space footprint before
    // spawning it, without duplicating this constant.
    public const float VisualScale = 15f;

    [SerializeField] protected UnitData data;

    public UnitData Data => data;

    public override Sprite Icon => data.Icon;
    public override string DisplayName => data.DisplayName;
    public override Faction Faction => data.Faction;
    protected override Color BaseTint => data.Tint;

    public virtual void Initialize(UnitData unitData, Vector3 worldPosition)
    {
        data = unitData;
        transform.position = worldPosition;

        if (TryGetComponent(out Rigidbody2D rb))
        {
            rb.linearVelocity = Vector2.zero;
        }

        InitializeHealth(data.MaxHealth);

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        transform.localScale = Vector3.one * VisualScale;
        spriteRenderer.sprite = data.Icon;
        spriteRenderer.color = data.Tint;

        // Rendering the sprite at its own native size (the default Simple draw mode) tied the
        // visible art size to however much alpha-padding that specific PNG happens to have, with
        // no relation to the collider - previously producing an uncontrolled, much-bigger-than-
        // intended visual. Sliced mode with an explicit size (in world units, converted back to
        // local space by undoing the VisualScale transform multiply below) lets the drawn sprite be
        // deliberately bigger than the collision/pathfinding footprint for visibility, independent
        // of both the collider size and the source art's padding.
        spriteRenderer.drawMode = SpriteDrawMode.Sliced;
        spriteRenderer.size = data.VisualSize / VisualScale;

        if (TryGetComponent(out UnitMover mover))
        {
            mover.ClaimCurrentCell(GameManager.Instance.Grid);
        }
    }

    // VisualSize is intentionally bigger than the collision footprint (see Initialize), so nearby
    // units' (and buildings') art frequently overlaps on screen. Re-sorting every frame by world Y
    // makes that overlap read as depth (whatever's lower on screen draws in front) instead of
    // looking like a rendering glitch - Building applies the same RefreshSortingOrder once, since
    // it never moves.
    private void LateUpdate()
    {
        RefreshSortingOrder();
    }

    protected override void HandleDeath()
    {
        if (TryGetComponent(out UnitMover mover))
        {
            mover.ReleaseCell();
        }

        ObjectPoolManager.Instance.Release(gameObject);
    }
}
