using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public abstract class Unit : MonoBehaviour, ISelectableEntity
{
    private static readonly Color SelectedTint = new Color(1f, 1f, 0.6f, 1f);

    [SerializeField] protected UnitData data;

    private SpriteRenderer spriteRenderer;
    private Health health;

    public UnitData Data => data;

    public int CurrentHealth => health.CurrentHealth;
    public int MaxHealth => health.MaxHealth;
    public bool IsDead => health.IsDead;

    public Sprite Icon => data.Icon;
    public string DisplayName => data.DisplayName;
    public Bounds WorldBounds => spriteRenderer.bounds;

    public event Action<int, int> OnHealthChanged
    {
        add => health.OnHealthChanged += value;
        remove => health.OnHealthChanged -= value;
    }

    public event Action OnDeath
    {
        add => health.OnDeath += value;
        remove => health.OnDeath -= value;
    }

    protected virtual void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    protected virtual void OnEnable()
    {
        SelectionManager.Instance.Register(this);
    }

    protected virtual void OnDisable()
    {
        if (SelectionManager.Instance != null)
        {
            SelectionManager.Instance.Unregister(this);
        }
    }

    public virtual void Initialize(UnitData unitData, Vector3 worldPosition)
    {
        data = unitData;
        transform.position = worldPosition;

        health = new Health(data.MaxHealth);
        health.OnDeath += HandleDeath;

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        spriteRenderer.sprite = data.Icon;
        spriteRenderer.color = Color.white;
    }

    public void TakeDamage(int amount)
    {
        health.TakeDamage(amount);
    }

    public virtual void Select()
    {
        spriteRenderer.color = SelectedTint;
    }

    public virtual void Deselect()
    {
        spriteRenderer.color = Color.white;
    }

    protected virtual void HandleDeath()
    {
        ObjectPoolManager.Instance.Release(gameObject);
    }
}
