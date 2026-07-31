using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class GroundResetBuilder
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";
    private const string GroundPrefabPath = "Assets/Prefabs/Groundcel.prefab";
    private const string GrassSpritePath = "Assets/Sprites/GrassSprite.png";
    private const string StrayScreenshotPath = "Assets/Sprites/Screenshot 2026-07-31 at 09.34.25.png";

    public static void Build()
    {
        try
        {
            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            GameObject gameManagerGO = GameObject.Find("GameManager");
            GridManager grid = gameManagerGO != null ? gameManagerGO.GetComponent<GridManager>() : Object.FindFirstObjectByType<GridManager>();
            float cellSize = grid != null ? grid.cellSize : 1f;

            Sprite grassSprite = AssetDatabase.LoadAssetAtPath<Sprite>(GrassSpritePath);

            if (grassSprite == null)
            {
                Debug.LogError("GroundResetBuilder: GrassSprite.png not found or not importing as a Sprite.");
                EditorApplication.Exit(1);
                return;
            }

            GameObject prefabRoot = PrefabUtility.LoadPrefabContents(GroundPrefabPath);

            var spriteRenderer = prefabRoot.GetComponent<SpriteRenderer>();

            if (spriteRenderer == null)
            {
                spriteRenderer = prefabRoot.AddComponent<SpriteRenderer>();
            }

            spriteRenderer.sprite = grassSprite;
            spriteRenderer.color = Color.white;
            spriteRenderer.drawMode = SpriteDrawMode.Sliced;
            spriteRenderer.size = new Vector2(cellSize, cellSize);
            spriteRenderer.sortingLayerName = "Ground";
            spriteRenderer.sortingOrder = 0;
            prefabRoot.transform.localScale = Vector3.one;

            PrefabUtility.SaveAsPrefabAsset(prefabRoot, GroundPrefabPath);
            PrefabUtility.UnloadPrefabContents(prefabRoot);

            if (AssetDatabase.LoadAssetAtPath<Object>(StrayScreenshotPath) != null)
            {
                AssetDatabase.DeleteAsset(StrayScreenshotPath);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("GroundResetBuilder: Build complete. cellSize=" + cellSize);
        }
        catch (System.Exception e)
        {
            Debug.LogError("GroundResetBuilder: Build FAILED: " + e);
            EditorApplication.Exit(1);
        }
    }
}
