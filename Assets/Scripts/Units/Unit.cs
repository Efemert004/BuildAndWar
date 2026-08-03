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

        InitializeHealth(data.MaxHealth);

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        transform.localScale = Vector3.one * VisualScale;
        spriteRenderer.sprite = data.Icon;
        spriteRenderer.color = data.Tint;
    }

    protected override void HandleDeath()
    {
        ObjectPoolManager.Instance.Release(gameObject);
    }
}
