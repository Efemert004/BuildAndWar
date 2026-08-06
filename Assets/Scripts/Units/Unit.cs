using UnityEngine;

public abstract class Unit : SelectableDamageableEntity
{
    private const float VisualScale = 15f;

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

        if (TryGetComponent(out BoxCollider2D bodyCollider))
        {
            bodyCollider.size = spriteRenderer.sprite.bounds.size;
        }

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
