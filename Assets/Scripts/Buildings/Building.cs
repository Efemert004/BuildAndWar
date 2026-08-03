using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public abstract class Building : MonoBehaviour, ISelectableEntity
{
    private static readonly Color SelectedTint = new Color(1f, 1f, 0.6f, 1f);
    private static readonly Color HitFlashColor = new Color(1f, 0.3f, 0.3f, 1f);
    private const float HitFlashDuration = 0.12f;
    private const float VisualScale = 1f;

    [SerializeField] protected BuildingData data;

    private SpriteRenderer spriteRenderer;
    private Health health;
    private GridManager grid;
    private bool isSelected;
    private Coroutine hitFlashRoutine;

    public BuildingData Data => data;
    public Vector2Int OriginCell { get; private set; }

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

    public virtual void Initialize(BuildingData buildingData, Vector2Int originCell, GridManager gridManager)
    {
        data = buildingData;
        OriginCell = originCell;
        grid = gridManager;
        isSelected = false;
        hitFlashRoutine = null;

        health = new Health(data.MaxHealth);
        health.OnDeath += HandleDeath;
        health.OnHealthChanged += HandleDamaged;

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        transform.localScale = Vector3.one;
        spriteRenderer.sprite = data.Icon;
        spriteRenderer.color = data.Tint;

        ApplyFootprintSize(gridManager.cellSize);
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
        float diameter = Mathf.Max(data.FootprintSize.x, data.FootprintSize.y) * grid.cellSize;
        ExplosionManager.Instance.Spawn(transform.position, diameter);

        grid.Occupancy.FreeArea(OriginCell, data.FootprintSize);
        ObjectPoolManager.Instance.Release(gameObject);
    }
}
