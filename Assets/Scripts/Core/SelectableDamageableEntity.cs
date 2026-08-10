using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public abstract class SelectableDamageableEntity : MonoBehaviour, ISelectableEntity
{
    private static readonly Color SelectedTint = new Color(1f, 1f, 0.6f, 1f);
    private static readonly Color HitFlashColor = new Color(1f, 0.3f, 0.3f, 1f);
    private const float HitFlashDuration = 0.12f;

    // Shared by Unit (re-applied every frame, since it moves) and Building (applied once at
    // Initialize, since it doesn't) so both kinds of entity sort into the same Y-depth order.
    // Buildings previously never set this at all, so they sat at the SpriteRenderer's default
    // sortingOrder (0) while Units' dynamic order swung deeply negative for any positive world Y
    // - on this project's grid, world Y is always positive, so every Unit ended up permanently
    // behind every Building regardless of actual screen position, making a unit standing right
    // below a building (its oversized visual sprite reaching up into the building's art) look like
    // it was sunk into/stuck on the building instead of just standing next to it.
    private const float SortingPrecision = 100f;

    protected SpriteRenderer spriteRenderer;

    private Health health;
    private bool isSelected;
    private Coroutine hitFlashRoutine;

    public abstract Sprite Icon { get; }
    public abstract string DisplayName { get; }
    public abstract Faction Faction { get; }
    protected abstract Color BaseTint { get; }

    protected void RefreshSortingOrder()
    {
        spriteRenderer.sortingOrder = -Mathf.RoundToInt(transform.position.y * SortingPrecision);
    }

    public int CurrentHealth => health.CurrentHealth;
    public int MaxHealth => health.MaxHealth;
    public bool IsDead => health.IsDead;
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
        if (SelectionManager.Exists)
        {
            SelectionManager.Instance.Unregister(this);
        }
    }

    protected void InitializeHealth(int maxHealth)
    {
        isSelected = false;
        hitFlashRoutine = null;

        health = new Health(maxHealth);
        health.OnDeath += HandleDeath;
        health.OnHealthChanged += HandleDamaged;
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
        spriteRenderer.color = BaseTint;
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
        spriteRenderer.color = isSelected ? SelectedTint : BaseTint;
        hitFlashRoutine = null;
    }

    protected abstract void HandleDeath();
}
