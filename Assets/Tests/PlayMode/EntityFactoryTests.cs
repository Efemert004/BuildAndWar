using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class EntityFactoryTests
{
    private static void SetPrivateField(object target, string fieldName, object value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
        field.SetValue(target, value);
    }

    private GameObject CreateGridWithGameManager(int width, int height)
    {
        var go = new GameObject("TestGridManager");
        var grid = go.AddComponent<GridManager>();
        grid.width = width;
        grid.height = height;
        grid.cellSize = 1f;
        go.AddComponent<GameManager>();

        return go;
    }

    // EntityFactory.CreateBuilding reaches ObjectPoolManager.Instance, which lazily spawns its
    // own GameObject the first time anything touches it (see Singleton<T>.Instance). Tests that
    // never create an ObjectPoolManager explicitly still trigger that lazy spawn indirectly, so
    // they must tear it down too - otherwise it leaks past the test as an object the scene never
    // expected, which is what the Editor's "not cleaned up when closing the scene" warning flags.
    private static void DestroyLazyObjectPoolManager()
    {
        if (ObjectPoolManager.Exists)
        {
            Object.DestroyImmediate(ObjectPoolManager.Instance.gameObject);
        }
    }

    private GameObject CreatePlainBuildingTemplate()
    {
        var template = new GameObject("PlainBuildingTemplate");
        template.AddComponent<SpriteRenderer>();
        template.AddComponent<PlainBuilding>();
        template.SetActive(false);

        return template;
    }

    [UnityTest]
    public IEnumerator CreateBuilding_InstantiatesAtFootprintCenter_AndOccupiesCells()
    {
        GameObject gridGO = CreateGridWithGameManager(10, 10);
        var grid = gridGO.GetComponent<GridManager>();

        GameObject template = CreatePlainBuildingTemplate();
        var data = ScriptableObject.CreateInstance<BuildingData>();
        SetPrivateField(data, "prefab", template);
        SetPrivateField(data, "footprintSize", new Vector2Int(2, 2));
        SetPrivateField(data, "maxHealth", 50);

        var factoryGO = new GameObject("EntityFactory");
        var factory = factoryGO.AddComponent<EntityFactory>();

        yield return null;

        var building = factory.CreateBuilding(data, new Vector2Int(0, 0));

        Assert.IsNotNull(building);
        Assert.AreEqual(new Vector3(1f, 1f, 0f), building.transform.position);
        Assert.IsFalse(grid.IsAreaFree(new Vector2Int(0, 0), new Vector2Int(2, 2)));
        Assert.IsFalse(grid.IsAreaFree(new Vector2Int(1, 1), new Vector2Int(1, 1)));

        Object.DestroyImmediate(building.gameObject);
        Object.DestroyImmediate(template);
        Object.DestroyImmediate(factoryGO);
        Object.DestroyImmediate(gridGO);
        Object.DestroyImmediate(data);
        DestroyLazyObjectPoolManager();
    }

    [UnityTest]
    public IEnumerator Building_Death_FreesOccupiedCells_AndReturnsToPool()
    {
        GameObject gridGO = CreateGridWithGameManager(10, 10);
        var grid = gridGO.GetComponent<GridManager>();

        GameObject template = CreatePlainBuildingTemplate();
        var data = ScriptableObject.CreateInstance<BuildingData>();
        SetPrivateField(data, "prefab", template);
        SetPrivateField(data, "footprintSize", new Vector2Int(1, 1));
        SetPrivateField(data, "maxHealth", 10);

        var factoryGO = new GameObject("EntityFactory");
        var factory = factoryGO.AddComponent<EntityFactory>();

        yield return null;

        var building = factory.CreateBuilding(data, new Vector2Int(3, 3));
        building.TakeDamage(10);

        yield return null;

        Assert.IsTrue(grid.IsAreaFree(new Vector2Int(3, 3), new Vector2Int(1, 1)));
        Assert.IsFalse(building.gameObject.activeSelf);

        Object.DestroyImmediate(building.gameObject);
        Object.DestroyImmediate(template);
        Object.DestroyImmediate(factoryGO);
        Object.DestroyImmediate(gridGO);
        Object.DestroyImmediate(data);
        DestroyLazyObjectPoolManager();
    }

    [UnityTest]
    public IEnumerator CreateUnit_SpawnPointOccupied_PlacesUnitOnNearestFreeCell()
    {
        GameObject gridGO = CreateGridWithGameManager(10, 10);
        var grid = gridGO.GetComponent<GridManager>();

        var unitTemplate = new GameObject("SoldierTemplate", typeof(SpriteRenderer), typeof(UnitMover), typeof(Soldier));
        unitTemplate.SetActive(false);

        var data = ScriptableObject.CreateInstance<UnitData>();
        SetPrivateField(data, "prefab", unitTemplate);
        SetPrivateField(data, "maxHealth", 10);

        var factoryGO = new GameObject("EntityFactory");
        var factory = factoryGO.AddComponent<EntityFactory>();

        yield return null;

        Vector2Int occupiedCell = new Vector2Int(5, 5);
        grid.Occupancy.OccupyArea(occupiedCell, Vector2Int.one);
        Vector3 desiredPosition = grid.CellToWorldCenter(occupiedCell);

        var unit = factory.CreateUnit(data, desiredPosition);

        Assert.IsNotNull(unit);
        Assert.AreEqual(grid.CellToWorldCenter(new Vector2Int(3, 3)), unit.transform.position);

        Object.DestroyImmediate(unit.gameObject);
        Object.DestroyImmediate(unitTemplate);
        Object.DestroyImmediate(factoryGO);
        Object.DestroyImmediate(gridGO);
        Object.DestroyImmediate(data);
        DestroyLazyObjectPoolManager();
    }

    // Regression test: a unit whose real footprint is bigger than 1 cell (e.g. Soldier's collider
    // was intentionally sized up) used to still be spawn-deconflicted using a hardcoded 1x1 check,
    // so it could land one cell away from another unit's occupied block while its own larger
    // footprint still overlapped it. FindFreeSpawnPosition must search using the unit's real
    // footprint, not always Vector2Int.one.
    [UnityTest]
    public IEnumerator CreateUnit_LargerFootprint_AvoidsOverlappingExistingOccupant()
    {
        GameObject gridGO = CreateGridWithGameManager(20, 20);
        var grid = gridGO.GetComponent<GridManager>();

        var unitTemplate = new GameObject("SoldierTemplate", typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(UnitMover), typeof(Soldier));
        unitTemplate.GetComponent<BoxCollider2D>().size = new Vector2(2f, 2f) / Unit.VisualScale;
        unitTemplate.SetActive(false);

        var data = ScriptableObject.CreateInstance<UnitData>();
        SetPrivateField(data, "prefab", unitTemplate);
        SetPrivateField(data, "maxHealth", 10);

        var factoryGO = new GameObject("EntityFactory");
        var factory = factoryGO.AddComponent<EntityFactory>();

        yield return null;

        Vector2Int occupiedOrigin = new Vector2Int(5, 5);
        grid.Occupancy.OccupyArea(occupiedOrigin, new Vector2Int(2, 2));
        Vector3 desiredPosition = grid.CellToWorldCenter(occupiedOrigin);

        var unit = factory.CreateUnit(data, desiredPosition);

        Assert.IsNotNull(unit);
        Assert.AreEqual(grid.CellToWorldCenter(new Vector2Int(3, 3)), unit.transform.position);

        Object.DestroyImmediate(unit.gameObject);
        Object.DestroyImmediate(unitTemplate);
        Object.DestroyImmediate(factoryGO);
        Object.DestroyImmediate(gridGO);
        Object.DestroyImmediate(data);
        DestroyLazyObjectPoolManager();
    }

    [UnityTest]
    public IEnumerator CreateUnit_ThreeByFourCells_AvoidsDiagonalVisualOverlap()
    {
        GameObject gridGO = CreateGridWithGameManager(20, 20);
        var grid = gridGO.GetComponent<GridManager>();

        var unitTemplate = new GameObject("SoldierTemplate", typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(UnitMover), typeof(Soldier));
        unitTemplate.GetComponent<BoxCollider2D>().size = new Vector2(3f, 4f) / Unit.VisualScale;
        unitTemplate.SetActive(false);

        var data = ScriptableObject.CreateInstance<UnitData>();
        SetPrivateField(data, "prefab", unitTemplate);
        SetPrivateField(data, "maxHealth", 10);

        var factoryGO = new GameObject("EntityFactory");
        var factory = factoryGO.AddComponent<EntityFactory>();

        yield return null;

        Vector2Int desiredCell = new Vector2Int(10, 10);
        // The on-screen soldier occupies three horizontal and four vertical cells. A candidate
        // two cells away diagonally still overlaps this rectangle and must be rejected.
        grid.Occupancy.OccupyArea(new Vector2Int(9, 8), new Vector2Int(3, 4), OccupantKind.Unit);

        Unit unit = factory.CreateUnit(data, grid.CellToWorldCenter(desiredCell));

        Assert.IsNotNull(unit);
        Assert.AreEqual(grid.CellToWorldCenter(new Vector2Int(7, 7)), unit.transform.position);

        Object.DestroyImmediate(unit.gameObject);
        Object.DestroyImmediate(unitTemplate);
        Object.DestroyImmediate(factoryGO);
        Object.DestroyImmediate(gridGO);
        Object.DestroyImmediate(data);
        DestroyLazyObjectPoolManager();
    }

    [UnityTest]
    public IEnumerator CreateUnit_NearbyAreaFull_SearchesTheRestOfTheGrid()
    {
        GameObject gridGO = CreateGridWithGameManager(20, 20);
        var grid = gridGO.GetComponent<GridManager>();

        var unitTemplate = new GameObject("SoldierTemplate", typeof(SpriteRenderer), typeof(UnitMover), typeof(Soldier));
        unitTemplate.SetActive(false);

        var data = ScriptableObject.CreateInstance<UnitData>();
        SetPrivateField(data, "prefab", unitTemplate);
        SetPrivateField(data, "maxHealth", 10);

        var factoryGO = new GameObject("EntityFactory");
        var factory = factoryGO.AddComponent<EntityFactory>();

        yield return null;

        // Fill the old eight-cell search radius around the preferred barracks exit.
        grid.Occupancy.OccupyArea(Vector2Int.zero, new Vector2Int(17, 17));
        Vector3 desiredPosition = grid.CellToWorldCenter(new Vector2Int(8, 8));

        Unit unit = factory.CreateUnit(data, desiredPosition);

        Assert.IsNotNull(unit);

        // (8,8) sits on the diagonal of the filled square, so more than one farthest-ring cell is
        // an equally valid "nearest free cell" (e.g. (17,0) and (0,17) are both outside the filled
        // block at the same distance) - which one wins is an iteration-order implementation detail,
        // not a behavioral contract. What actually matters: the search must not give up inside the
        // filled 17x17 block and must land somewhere genuinely free.
        Vector2Int spawnCell = grid.WorldToCell(unit.transform.position);
        Assert.IsTrue(spawnCell.x > 16 || spawnCell.y > 16,
            $"Expected a free cell outside the filled 17x17 block, got {spawnCell}");

        Object.DestroyImmediate(unit.gameObject);
        Object.DestroyImmediate(unitTemplate);
        Object.DestroyImmediate(factoryGO);
        Object.DestroyImmediate(gridGO);
        Object.DestroyImmediate(data);
        DestroyLazyObjectPoolManager();
    }

    [UnityTest]
    public IEnumerator CreateUnit_GridFull_DoesNotStackOnOccupiedSpawnPoint()
    {
        GameObject gridGO = CreateGridWithGameManager(3, 3);
        var grid = gridGO.GetComponent<GridManager>();

        var unitTemplate = new GameObject("SoldierTemplate", typeof(SpriteRenderer), typeof(UnitMover), typeof(Soldier));
        unitTemplate.SetActive(false);

        var data = ScriptableObject.CreateInstance<UnitData>();
        SetPrivateField(data, "prefab", unitTemplate);
        SetPrivateField(data, "maxHealth", 10);

        var factoryGO = new GameObject("EntityFactory");
        var factory = factoryGO.AddComponent<EntityFactory>();

        yield return null;

        grid.Occupancy.OccupyArea(Vector2Int.zero, new Vector2Int(3, 3));

        Unit unit = factory.CreateUnit(data, grid.CellToWorldCenter(Vector2Int.one));

        Assert.IsNull(unit);

        Object.DestroyImmediate(unitTemplate);
        Object.DestroyImmediate(factoryGO);
        Object.DestroyImmediate(gridGO);
        Object.DestroyImmediate(data);
        DestroyLazyObjectPoolManager();
    }

    [UnityTest]
    public IEnumerator ObjectPoolManager_ReusesReleasedInstance_InsteadOfInstantiatingNew()
    {
        GameObject template = CreatePlainBuildingTemplate();

        var poolGO = new GameObject("ObjectPoolManager");
        var pool = poolGO.AddComponent<ObjectPoolManager>();

        yield return null;

        GameObject first = pool.Get(template, Vector3.zero, Quaternion.identity);
        pool.Release(first);
        GameObject second = pool.Get(template, Vector3.one, Quaternion.identity);

        Assert.AreSame(first, second);
        Assert.AreEqual(Vector3.one, second.transform.position);
        Assert.IsTrue(second.activeSelf);

        Object.DestroyImmediate(first);
        Object.DestroyImmediate(template);
        Object.DestroyImmediate(poolGO);
    }
}
