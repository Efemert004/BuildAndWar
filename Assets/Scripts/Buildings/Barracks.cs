public class Barracks : ProductionBuilding
{
    public override void Produce(UnitData unitData)
    {
        if (unitData == null)
        {
            return;
        }

        EntityFactory.Instance.CreateUnit(unitData, SpawnPointWorld);
    }
}
