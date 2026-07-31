using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class Phase5PanelToggleBuilder
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";
    private const string UiPrefabFolder = "Assets/Prefabs/UI";

    public static void Build()
    {
        try
        {
            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Canvas canvas = Object.FindFirstObjectByType<Canvas>();

            GameObject itemPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(UiPrefabFolder + "/ProductionMenuItem.prefab");
            GameObject producibleUnitIconPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(UiPrefabFolder + "/ProducibleUnitIcon.prefab");

            DestroyIfExists(canvas.transform, "ProductionMenu");
            DestroyIfExists(canvas.transform, "InfoPanel");

            BuildProductionMenu(canvas.transform, itemPrefab, font);
            BuildInfoPanel(canvas.transform, font, producibleUnitIconPrefab);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("Phase5PanelToggleBuilder: Build complete.");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Phase5PanelToggleBuilder: Build FAILED: " + e);
            EditorApplication.Exit(1);
        }
    }

    private static void DestroyIfExists(Transform parent, string name)
    {
        Transform existing = parent.Find(name);

        if (existing != null)
        {
            Object.DestroyImmediate(existing.gameObject);
        }
    }

    private static RectTransform CreateUIObject(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);

        return rt;
    }

    private static void SetField(Object target, string fieldName, object value)
    {
        var so = new SerializedObject(target);
        var prop = so.FindProperty(fieldName);

        if (prop == null)
        {
            Debug.LogError($"Phase5PanelToggleBuilder: field '{fieldName}' not found on {target.GetType().Name}");
            return;
        }

        if (value is Object unityObj)
        {
            prop.objectReferenceValue = unityObj;
        }

        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static RectTransform CreateToggleButton(Transform parent, float anchorX, Vector2 anchoredPosition, Font font, string initialLabel, out Button button, out Text label)
    {
        RectTransform buttonRt = CreateUIObject("ToggleButton", parent);
        buttonRt.anchorMin = new Vector2(anchorX, 0.5f);
        buttonRt.anchorMax = new Vector2(anchorX, 0.5f);
        buttonRt.pivot = new Vector2(0.5f, 0.5f);
        buttonRt.anchoredPosition = anchoredPosition;
        buttonRt.sizeDelta = new Vector2(28, 48);

        var image = buttonRt.gameObject.AddComponent<Image>();
        image.color = new Color(0f, 0f, 0f, 0.6f);

        button = buttonRt.gameObject.AddComponent<Button>();
        button.targetGraphic = image;

        RectTransform labelRt = CreateUIObject("Label", buttonRt);
        labelRt.anchorMin = Vector2.zero;
        labelRt.anchorMax = Vector2.one;
        labelRt.offsetMin = Vector2.zero;
        labelRt.offsetMax = Vector2.zero;

        label = labelRt.gameObject.AddComponent<Text>();
        label.font = font;
        label.fontSize = 20;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
        label.text = initialLabel;

        return buttonRt;
    }

    private static void BuildProductionMenu(Transform canvasTransform, GameObject itemPrefab, Font font)
    {
        RectTransform panel = CreateUIObject("ProductionMenu", canvasTransform);
        panel.anchorMin = new Vector2(0f, 0f);
        panel.anchorMax = new Vector2(0f, 1f);
        panel.pivot = new Vector2(0f, 0.5f);
        panel.anchoredPosition = Vector2.zero;
        panel.sizeDelta = new Vector2(220, 0);

        RectTransform background = CreateUIObject("Background", panel);
        background.anchorMin = Vector2.zero;
        background.anchorMax = Vector2.one;
        background.offsetMin = Vector2.zero;
        background.offsetMax = Vector2.zero;
        var backgroundImage = background.gameObject.AddComponent<Image>();
        backgroundImage.color = new Color(0f, 0f, 0f, 0.35f);

        RectTransform panelBody = CreateUIObject("PanelBody", panel);
        panelBody.anchorMin = Vector2.zero;
        panelBody.anchorMax = Vector2.one;
        panelBody.offsetMin = Vector2.zero;
        panelBody.offsetMax = Vector2.zero;

        var scrollRect = panelBody.gameObject.AddComponent<ScrollRect>();
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;

        RectTransform viewport = CreateUIObject("Viewport", panelBody);
        viewport.anchorMin = Vector2.zero;
        viewport.anchorMax = Vector2.one;
        viewport.offsetMin = new Vector2(8, 8);
        viewport.offsetMax = new Vector2(-8, -8);
        viewport.gameObject.AddComponent<RectMask2D>();

        RectTransform content = CreateUIObject("Content", viewport);
        content.anchorMin = new Vector2(0f, 1f);
        content.anchorMax = new Vector2(1f, 1f);
        content.pivot = new Vector2(0.5f, 1f);
        content.anchoredPosition = Vector2.zero;
        content.sizeDelta = new Vector2(0, 0);

        var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 8;
        layout.padding = new RectOffset(4, 4, 4, 4);
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scrollRect.viewport = viewport;
        scrollRect.content = content;

        var recyclingScrollView = panelBody.gameObject.AddComponent<RecyclingScrollView>();
        SetField(recyclingScrollView, "content", content);
        SetField(recyclingScrollView, "itemPrefab", itemPrefab);

        BuildingData[] buildings = LoadAllBuildingData();

        var controller = panelBody.gameObject.AddComponent<ProductionMenuController>();
        SetField(controller, "scrollView", recyclingScrollView);

        var controllerSo = new SerializedObject(controller);
        var arrayProp = controllerSo.FindProperty("buildings");
        arrayProp.arraySize = buildings.Length;

        for (int i = 0; i < buildings.Length; i++)
        {
            arrayProp.GetArrayElementAtIndex(i).objectReferenceValue = buildings[i];
        }

        controllerSo.ApplyModifiedPropertiesWithoutUndo();

        CreateToggleButton(panel, 1f, new Vector2(14, 0), font, "<", out Button toggleButton, out Text toggleLabel);

        var collapsible = panel.gameObject.AddComponent<CollapsiblePanel>();
        var collapsibleSo = new SerializedObject(collapsible);
        var contentArrayProp = collapsibleSo.FindProperty("content");
        contentArrayProp.arraySize = 2;
        contentArrayProp.GetArrayElementAtIndex(0).objectReferenceValue = background.gameObject;
        contentArrayProp.GetArrayElementAtIndex(1).objectReferenceValue = panelBody.gameObject;
        collapsibleSo.FindProperty("toggleLabel").objectReferenceValue = toggleLabel;
        collapsibleSo.FindProperty("expandedText").stringValue = "<";
        collapsibleSo.FindProperty("collapsedText").stringValue = ">";
        collapsibleSo.ApplyModifiedPropertiesWithoutUndo();

        UnityEventTools.AddPersistentListener(toggleButton.onClick, collapsible.Toggle);
    }

    private static void BuildInfoPanel(Transform canvasTransform, Font font, GameObject producibleUnitIconPrefab)
    {
        RectTransform panel = CreateUIObject("InfoPanel", canvasTransform);
        panel.anchorMin = new Vector2(1f, 0f);
        panel.anchorMax = new Vector2(1f, 1f);
        panel.pivot = new Vector2(1f, 0.5f);
        panel.anchoredPosition = Vector2.zero;
        panel.sizeDelta = new Vector2(240, 0);

        RectTransform background = CreateUIObject("Background", panel);
        background.anchorMin = Vector2.zero;
        background.anchorMax = Vector2.one;
        background.offsetMin = Vector2.zero;
        background.offsetMax = Vector2.zero;
        var backgroundImage = background.gameObject.AddComponent<Image>();
        backgroundImage.color = new Color(0f, 0f, 0f, 0.35f);

        RectTransform collapseWrapper = CreateUIObject("CollapseWrapper", panel);
        collapseWrapper.anchorMin = Vector2.zero;
        collapseWrapper.anchorMax = Vector2.one;
        collapseWrapper.offsetMin = Vector2.zero;
        collapseWrapper.offsetMax = Vector2.zero;

        RectTransform panelContent = CreateUIObject("PanelContent", collapseWrapper);
        panelContent.anchorMin = Vector2.zero;
        panelContent.anchorMax = Vector2.one;
        panelContent.offsetMin = Vector2.zero;
        panelContent.offsetMax = Vector2.zero;

        RectTransform icon = CreateUIObject("SelectedIcon", panelContent);
        icon.anchorMin = new Vector2(0.5f, 1f);
        icon.anchorMax = new Vector2(0.5f, 1f);
        icon.pivot = new Vector2(0.5f, 1f);
        icon.anchoredPosition = new Vector2(0, -20);
        icon.sizeDelta = new Vector2(96, 96);
        var iconImage = icon.gameObject.AddComponent<Image>();
        iconImage.preserveAspect = true;

        RectTransform nameRt = CreateUIObject("SelectedNameText", panelContent);
        nameRt.anchorMin = new Vector2(0f, 1f);
        nameRt.anchorMax = new Vector2(1f, 1f);
        nameRt.pivot = new Vector2(0.5f, 1f);
        nameRt.anchoredPosition = new Vector2(0, -124);
        nameRt.sizeDelta = new Vector2(0, 32);
        var nameText = nameRt.gameObject.AddComponent<Text>();
        nameText.font = font;
        nameText.fontSize = 20;
        nameText.alignment = TextAnchor.MiddleCenter;
        nameText.color = Color.white;
        nameText.text = string.Empty;

        RectTransform row = CreateUIObject("ProducibleUnitsRow", panelContent);
        row.anchorMin = new Vector2(0f, 1f);
        row.anchorMax = new Vector2(1f, 1f);
        row.pivot = new Vector2(0.5f, 1f);
        row.anchoredPosition = new Vector2(0, -164);
        row.sizeDelta = new Vector2(0, 72);
        var rowLayout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
        rowLayout.spacing = 8;
        rowLayout.padding = new RectOffset(8, 8, 4, 4);
        rowLayout.childControlWidth = false;
        rowLayout.childControlHeight = false;
        rowLayout.childForceExpandWidth = false;
        rowLayout.childForceExpandHeight = false;
        rowLayout.childAlignment = TextAnchor.UpperCenter;

        var view = panel.gameObject.AddComponent<InfoPanelView>();
        SetField(view, "root", panelContent.gameObject);
        SetField(view, "selectedIcon", iconImage);
        SetField(view, "selectedName", nameText);
        SetField(view, "producibleUnitsRow", row);
        SetField(view, "producibleUnitIconPrefab", producibleUnitIconPrefab);

        var controller = panel.gameObject.AddComponent<InfoPanelController>();
        SetField(controller, "view", view);

        panelContent.gameObject.SetActive(false);

        CreateToggleButton(panel, 0f, new Vector2(-14, 0), font, ">", out Button toggleButton, out Text toggleLabel);

        var collapsible = panel.gameObject.AddComponent<CollapsiblePanel>();
        var collapsibleSo = new SerializedObject(collapsible);
        var contentArrayProp = collapsibleSo.FindProperty("content");
        contentArrayProp.arraySize = 2;
        contentArrayProp.GetArrayElementAtIndex(0).objectReferenceValue = background.gameObject;
        contentArrayProp.GetArrayElementAtIndex(1).objectReferenceValue = collapseWrapper.gameObject;
        collapsibleSo.FindProperty("toggleLabel").objectReferenceValue = toggleLabel;
        collapsibleSo.FindProperty("expandedText").stringValue = ">";
        collapsibleSo.FindProperty("collapsedText").stringValue = "<";
        collapsibleSo.ApplyModifiedPropertiesWithoutUndo();

        UnityEventTools.AddPersistentListener(toggleButton.onClick, collapsible.Toggle);
    }

    private static BuildingData[] LoadAllBuildingData()
    {
        string[] guids = AssetDatabase.FindAssets("t:BuildingData", new[] { "Assets/Data/Buildings" });

        return guids
            .Select(AssetDatabase.GUIDToAssetPath)
            .Select(AssetDatabase.LoadAssetAtPath<BuildingData>)
            .Where(b => b != null)
            .OrderBy(b => b.DisplayName)
            .ToArray();
    }
}
