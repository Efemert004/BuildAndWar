using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class Phase5HealthTextBuilder
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";

    public static void Build()
    {
        try
        {
            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            Transform infoPanel = GameObject.Find("Canvas/InfoPanel")?.transform;

            if (infoPanel == null)
            {
                Debug.LogError("Phase5HealthTextBuilder: Canvas/InfoPanel not found.");
                EditorApplication.Exit(1);
                return;
            }

            Transform panelContent = infoPanel.Find("CollapseWrapper/PanelContent");
            Transform nameRt = panelContent.Find("SelectedNameText");
            Transform row = panelContent.Find("ProducibleUnitsRow");

            Transform existingHealth = panelContent.Find("SelectedHealthText");

            if (existingHealth != null)
            {
                Object.DestroyImmediate(existingHealth.gameObject);
            }

            var healthGO = new GameObject("SelectedHealthText", typeof(RectTransform));
            var healthRt = healthGO.GetComponent<RectTransform>();
            healthRt.SetParent(panelContent, false);
            healthRt.anchorMin = new Vector2(0f, 1f);
            healthRt.anchorMax = new Vector2(1f, 1f);
            healthRt.pivot = new Vector2(0.5f, 1f);
            healthRt.anchoredPosition = new Vector2(0, -160);
            healthRt.sizeDelta = new Vector2(0, 24);

            var healthText = healthGO.AddComponent<Text>();
            healthText.font = font;
            healthText.fontSize = 16;
            healthText.alignment = TextAnchor.MiddleCenter;
            healthText.color = Color.white;
            healthText.text = string.Empty;

            var rowRt = row.GetComponent<RectTransform>();
            rowRt.anchoredPosition = new Vector2(0, -192);

            var view = infoPanel.GetComponent<InfoPanelView>();
            var so = new SerializedObject(view);
            so.FindProperty("selectedHealth").objectReferenceValue = healthText;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("Phase5HealthTextBuilder: Build complete.");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Phase5HealthTextBuilder: Build FAILED: " + e);
            EditorApplication.Exit(1);
        }
    }
}
