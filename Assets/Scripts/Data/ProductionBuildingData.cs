using UnityEngine;

[CreateAssetMenu(fileName = "NewProductionBuildingData", menuName = "BuildAndWar/Production Building Data")]
public class ProductionBuildingData : BuildingData
{
    [Header("Üretim")]
    [SerializeField] private UnitData[] producibleUnits;
    [SerializeField] private Vector2 spawnPointOffset = new Vector2(0f, -1f);

    public UnitData[] ProducibleUnits => producibleUnits;
    public Vector2 SpawnPointOffset => spawnPointOffset;
}
