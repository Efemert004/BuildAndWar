using UnityEditor;
using UnityEngine;

public static class Phase4AssetBuilder
{
    private const string UnitDataFolder = "Assets/Data/Units";
    private const string PrefabFolder = "Assets/Prefabs/Units";
    private const string UnitSpritePath = "Assets/Sprites/kenney_medieval-rts/PNG/Default size/Unit";

    public static void Build()
    {
        try
        {
            EnsureFolder(UnitDataFolder);
            EnsureFolder(PrefabFolder);

            GameObject soldierPrefab = CreateSoldierPrefab();

            Sprite soldier1Icon = LoadSprite("medievalUnit_09");
            Sprite soldier2Icon = LoadSprite("medievalUnit_10");
            Sprite soldier3Icon = LoadSprite("medievalUnit_11");

            UnitData soldier1 = CreateUnitData("Soldier1Data", "Soldier 1", soldier1Icon, soldierPrefab, 10);
            UnitData soldier2 = CreateUnitData("Soldier2Data", "Soldier 2", soldier2Icon, soldierPrefab, 5);
            UnitData soldier3 = CreateUnitData("Soldier3Data", "Soldier 3", soldier3Icon, soldierPrefab, 2);

            WireBarracksProducibleUnits(soldier1, soldier2, soldier3);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("Phase4AssetBuilder: Build complete.");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Phase4AssetBuilder: Build FAILED: " + e);
            EditorApplication.Exit(1);
        }
    }

    private static void EnsureFolder(string path)
    {
        string[] parts = path.Split('/');
        string current = parts[0];

        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];

            if (!AssetDatabase.IsValidFolder(next))
            {
                AssetDatabase.CreateFolder(current, parts[i]);
            }

            current = next;
        }
    }

    private static Sprite LoadSprite(string fileNameWithoutExtension)
    {
        string path = $"{UnitSpritePath}/{fileNameWithoutExtension}.png";
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static GameObject CreateSoldierPrefab()
    {
        var root = new GameObject("Soldier");
        root.AddComponent<SpriteRenderer>();
        root.AddComponent<UnitMover>();
        root.AddComponent<Soldier>();

        string path = PrefabFolder + "/Soldier.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);

        return prefab;
    }

    private static UnitData CreateUnitData(string assetName, string displayName, Sprite icon, GameObject prefab, int attackDamage)
    {
        var data = ScriptableObject.CreateInstance<UnitData>();

        var so = new SerializedObject(data);
        so.FindProperty("displayName").stringValue = displayName;
        so.FindProperty("icon").objectReferenceValue = icon;
        so.FindProperty("prefab").objectReferenceValue = prefab;
        so.FindProperty("attackDamage").intValue = attackDamage;
        so.ApplyModifiedPropertiesWithoutUndo();

        string path = $"{UnitDataFolder}/{assetName}.asset";
        AssetDatabase.CreateAsset(data, path);

        return AssetDatabase.LoadAssetAtPath<UnitData>(path);
    }

    private static void WireBarracksProducibleUnits(params UnitData[] units)
    {
        string[] guids = AssetDatabase.FindAssets("t:ProductionBuildingData", new[] { "Assets/Data/Buildings" });

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var barracksData = AssetDatabase.LoadAssetAtPath<ProductionBuildingData>(path);

            var so = new SerializedObject(barracksData);
            var arrayProp = so.FindProperty("producibleUnits");
            arrayProp.arraySize = units.Length;

            for (int i = 0; i < units.Length; i++)
            {
                arrayProp.GetArrayElementAtIndex(i).objectReferenceValue = units[i];
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
