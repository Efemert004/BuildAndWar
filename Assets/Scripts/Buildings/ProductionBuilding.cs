using System.Collections.Generic;
using UnityEngine;

public abstract class ProductionBuilding : Building, IUnitProducer
{
    private ProductionBuildingData ProductionData => data as ProductionBuildingData;

    public IReadOnlyList<UnitData> ProducibleUnits => ProductionData != null ? ProductionData.ProducibleUnits : System.Array.Empty<UnitData>();

    protected Vector3 SpawnPointWorld
    {
        get
        {
            Vector2 offset = ProductionData != null ? ProductionData.SpawnPointOffset : Vector2.zero;
            return transform.position + new Vector3(offset.x, offset.y, 0f);
        }
    }

    public abstract void Produce(UnitData unitData);
}
