using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;

public static class Phase6Builder
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";
    private const string AtlasPath = "Assets/Sprites/GameplayAtlas.spriteatlas";
    private const string SpritesRootFolder = "Assets/Sprites/kenney_medieval-rts/PNG/Default size";

    public static void Build()
    {
        try
        {
            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            AttachCameraFitter();
            CreateAndPackAtlas();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("Phase6Builder: Build complete.");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Phase6Builder: Build FAILED: " + e);
            EditorApplication.Exit(1);
        }
    }

    private static void AttachCameraFitter()
    {
        GameObject mainCameraGO = GameObject.Find("Main Camera");

        if (mainCameraGO == null)
        {
            Debug.LogError("Phase6Builder: Main Camera not found.");
            return;
        }

        if (mainCameraGO.GetComponent<CameraAspectFitter>() == null)
        {
            mainCameraGO.AddComponent<CameraAspectFitter>();
        }
    }

    private static void CreateAndPackAtlas()
    {
        SpriteAtlas atlas = AssetDatabase.LoadAssetAtPath<SpriteAtlas>(AtlasPath);

        if (atlas == null)
        {
            atlas = new SpriteAtlas();

            var packingSettings = new SpriteAtlasPackingSettings
            {
                enableRotation = false,
                enableTightPacking = false,
                padding = 4
            };
            atlas.SetPackingSettings(packingSettings);

            var textureSettings = new SpriteAtlasTextureSettings
            {
                filterMode = FilterMode.Bilinear,
                generateMipMaps = false
            };
            atlas.SetTextureSettings(textureSettings);

            AssetDatabase.CreateAsset(atlas, AtlasPath);
        }

        Object spritesFolder = AssetDatabase.LoadAssetAtPath<Object>(SpritesRootFolder);

        if (spritesFolder != null)
        {
            atlas.Add(new[] { spritesFolder });
        }

        SpriteAtlasUtility.PackAtlases(new[] { atlas }, EditorUserBuildSettings.activeBuildTarget);
    }
}
