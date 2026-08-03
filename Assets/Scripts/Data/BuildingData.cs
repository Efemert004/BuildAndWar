using UnityEngine;

[CreateAssetMenu(fileName = "NewBuildingData", menuName = "BuildAndWar/Building Data")]
public class BuildingData : ScriptableObject
{
    [Header("Kimlik")]
    [SerializeField] private string displayName;
    [SerializeField] private Sprite icon;

    [Header("Prefab")]
    [SerializeField] private GameObject prefab;

    [Header("Yerleşim")]
    [SerializeField] private Vector2Int footprintSize = Vector2Int.one;

    [Header("İstatistikler")]
    [SerializeField] private int maxHealth = 100;

    [Header("Görsel")]
    [SerializeField] private Color tint = Color.white;

    [Header("Taraf")]
    [SerializeField] private Faction faction = Faction.Player;

    public string DisplayName => displayName;
    public Sprite Icon => icon;
    public GameObject Prefab => prefab;
    public Vector2Int FootprintSize => footprintSize;
    public int MaxHealth => maxHealth;
    public Color Tint => tint;
    public Faction Faction => faction;
}

