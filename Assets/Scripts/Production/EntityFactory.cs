using UnityEngine;

public class EntityFactory : Singleton<EntityFactory>
{
    public Building CreateBuilding(BuildingData data, Vector2Int originCell)
    {
        GridManager grid = GameManager.Instance.Grid;
        Vector3 worldPosition = grid.FootprintCenterWorld(originCell, data.FootprintSize);

        GameObject instance = ObjectPoolManager.Instance.Get(data.Prefab, worldPosition, Quaternion.identity);
        Building building = instance.GetComponent<Building>();

        building.Initialize(data, originCell, grid);
        grid.Occupancy.OccupyArea(originCell, data.FootprintSize);

        return building;
    }

    public Unit CreateUnit(UnitData data, Vector3 worldPosition)
    {
        GameObject instance = ObjectPoolManager.Instance.Get(data.Prefab, worldPosition, Quaternion.identity);
        Unit unit = instance.GetComponent<Unit>();

        unit.Initialize(data, worldPosition);

        return unit;
    }
}
