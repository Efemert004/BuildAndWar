using System.Collections.Generic;

public interface IUnitProducer
{
    IReadOnlyList<UnitData> ProducibleUnits { get; }

    void Produce(UnitData unitData);
}
