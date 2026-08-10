using UnityEngine;

[CreateAssetMenu(fileName = "NewUnitData", menuName = "BuildAndWar/Unit Data")]
public class UnitData : ScriptableObject
{
    [Header("Kimlik")]
    [SerializeField] private string displayName;
    [SerializeField] private Sprite icon;

    [Header("Prefab")]
    [SerializeField] private GameObject prefab;

    [Header("İstatistikler")]
    [SerializeField] private int maxHealth = 10;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float attackRange = 0.75f;
    [SerializeField] private float attackInterval = 1f;

    [Header("Görsel")]
    [SerializeField] private Color tint = Color.white;
    // Deliberately separate from the collider/footprint size (Unit.Initialize applies this to the
    // sprite only) - lets the unit read as a clearly larger, more visible character on the board
    // without changing its actual pathfinding/collision footprint.
    [SerializeField] private Vector2 visualSize = new Vector2(3.3f, 4f);

    [Header("Taraf")]
    [SerializeField] private Faction faction = Faction.Player;

    public string DisplayName => displayName;
    public Sprite Icon => icon;
    public GameObject Prefab => prefab;
    public int MaxHealth => maxHealth;
    public int AttackDamage => attackDamage;
    public float MoveSpeed => moveSpeed;
    public float AttackRange => attackRange;
    public float AttackInterval => attackInterval;
    public Color Tint => tint;
    public Vector2 VisualSize => visualSize;
    public Faction Faction => faction;
}
