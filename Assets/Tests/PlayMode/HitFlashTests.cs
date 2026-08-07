using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class HitFlashTests
{
    private static readonly Color HitFlashColor = new Color(1f, 0.3f, 0.3f, 1f);

    private static void SetPrivateField(object target, string fieldName, object value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
        field.SetValue(target, value);
    }

    [UnityTest]
    public IEnumerator Building_TakeDamage_FlashesRed_ThenRevertsToWhite()
    {
        var gridGO = new GameObject("TestGridManager");
        var grid = gridGO.AddComponent<GridManager>();
        grid.width = 10;
        grid.height = 10;
        grid.cellSize = 1f;
        gridGO.AddComponent<GameManager>();

        var template = new GameObject("PlainBuildingTemplate");
        template.AddComponent<SpriteRenderer>();
        template.AddComponent<PlainBuilding>();
        template.SetActive(false);

        var data = ScriptableObject.CreateInstance<BuildingData>();
        SetPrivateField(data, "prefab", template);
        SetPrivateField(data, "footprintSize", new Vector2Int(1, 1));
        SetPrivateField(data, "maxHealth", 10);

        var factoryGO = new GameObject("EntityFactory");
        var factory = factoryGO.AddComponent<EntityFactory>();

        yield return null;

        var building = factory.CreateBuilding(data, new Vector2Int(2, 2));
        var spriteRenderer = building.GetComponent<SpriteRenderer>();

        building.TakeDamage(3);

        Assert.AreEqual(HitFlashColor, spriteRenderer.color);

        yield return new WaitForSeconds(0.2f);

        Assert.AreEqual(Color.white, spriteRenderer.color);

        Object.DestroyImmediate(building.gameObject);
        Object.DestroyImmediate(template);
        Object.DestroyImmediate(factoryGO);
        Object.DestroyImmediate(gridGO);
        Object.DestroyImmediate(data);
    }

    [UnityTest]
    public IEnumerator Unit_TakeDamage_FlashesRed_ThenRevertsToWhite()
    {
        var gridGO = new GameObject("TestGridManager");
        var grid = gridGO.AddComponent<GridManager>();
        grid.width = 10;
        grid.height = 10;
        grid.cellSize = 1f;
        gridGO.AddComponent<GameManager>();

        var unitGO = new GameObject("Soldier", typeof(SpriteRenderer), typeof(UnitMover), typeof(Soldier));
        var soldier = unitGO.GetComponent<Soldier>();

        var data = ScriptableObject.CreateInstance<UnitData>();
        SetPrivateField(data, "maxHealth", 10);

        soldier.Initialize(data, Vector3.zero);

        var spriteRenderer = unitGO.GetComponent<SpriteRenderer>();

        soldier.TakeDamage(4);

        Assert.AreEqual(HitFlashColor, spriteRenderer.color);

        yield return new WaitForSeconds(0.2f);

        Assert.AreEqual(Color.white, spriteRenderer.color);

        Object.DestroyImmediate(unitGO);
        Object.DestroyImmediate(data);
        Object.DestroyImmediate(gridGO);
    }
}
