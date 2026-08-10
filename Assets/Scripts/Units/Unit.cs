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

        // The collider's local size is authored on the prefab (small, e.g. 0.06) specifically so
        // that scaling it by VisualScale above lands close to one grid cell. Overwriting it with
        // the sprite's own native bounds looked more "accurate" but these sprites are alpha-trimmed
        // to their visible pixels, not the padded canvas - after the same VisualScale multiply that
        // produced a ~3-4 unit hitbox (several cells wide), so a unit standing near a building could
        // be blocked/shoved by its own oversized collider well before it visually looked adjacent.

        if (TryGetComponent(out UnitMover mover))
        {
            mover.ClaimCurrentCell(GameManager.Instance.Grid);
        }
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
