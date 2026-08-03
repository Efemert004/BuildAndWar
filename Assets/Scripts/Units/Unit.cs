using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public abstract class Unit : MonoBehaviour, ISelectableEntity
{
    private static readonly Color SelectedTint = new Color(1f, 1f, 0.6f, 1f);
    private static readonly Color HitFlashColor = new Color(1f, 0.3f, 0.3f, 1f);
    private const float HitFlashDuration = 0.12f;
    private const float VisualScale = 15f;

    [SerializeField] protected UnitData data;

    private SpriteRenderer spriteRenderer;
    private Health health;
    private bool isSelected;
    private Coroutine hitFlashRoutine;

    public UnitData Data => data;

    public int CurrentHealth => health.CurrentHealth;
    public int MaxHealth => health.MaxHealth;
    public bool IsDead => health.IsDead;

    public Sprite Icon => data.Icon;
    public string DisplayName => data.DisplayName;
    public Bounds WorldBounds => spriteRenderer.bounds;
    public Faction Faction => data.Faction;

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
        if (SelectionManager.Exists)
        {
            SelectionManager.Instance.Unregister(this);
        }
    }

    public virtual void Initialize(UnitData unitData, Vector3 worldPosition)
    {
        data = unitData;
        transform.position = worldPosition;
        isSelected = false;
        hitFlashRoutine = null;

        health = new Health(data.MaxHealth);
        health.OnDeath += HandleDeath;
        health.OnHealthChanged += HandleDamaged;

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        transform.localScale = Vector3.one * VisualScale;
        spriteRenderer.sprite = data.Icon;
        spriteRenderer.color = data.Tint;
    }

    public void TakeDamage(int amount)
    {
        health.TakeDamage(amount);
    }

    public virtual void Select()
    {
        isSelected = true;
        spriteRenderer.color = SelectedTint;
    }

    public virtual void Deselect()
    {
        isSelected = false;
        spriteRenderer.color = data.Tint;
    }

    private void HandleDamaged(int current, int max)
    {
        if (hitFlashRoutine != null)
        {
            StopCoroutine(hitFlashRoutine);
        }

        hitFlashRoutine = StartCoroutine(HitFlashRoutine());
    }

    private IEnumerator HitFlashRoutine()
    {
        spriteRenderer.color = HitFlashColor;
        yield return new WaitForSeconds(HitFlashDuration);
        spriteRenderer.color = isSelected ? SelectedTint : data.Tint;
        hitFlashRoutine = null;
    }

    protected virtual void HandleDeath()
    {
        ObjectPoolManager.Instance.Release(gameObject);
    }
}
