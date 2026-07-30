using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class Phase3UIBuilder
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";
    private const string UiPrefabFolder = "Assets/Prefabs/UI";

    public static void Build()
    {
        try
        {
            EnsureFolder(UiPrefabFolder);

            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            EnsureEventSystem();

            Canvas canvas = CreateCanvas();

            GameObject productionMenuItemPrefab = CreateProductionMenuItemPrefab(font);
            GameObject producibleUnitIconPrefab = CreateProducibleUnitIconPrefab();

            BuildProductionMenu(canvas.transform, productionMenuItemPrefab);
            BuildInfoPanel(canvas.transform, font, producibleUnitIconPrefab);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("Phase3UIBuilder: Build complete.");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Phase3UIBuilder: Build FAILED: " + e);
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

    private static void EnsureEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() != null)
        {
            return;
        }

        var go = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    private static Canvas CreateCanvas()
    {
        Canvas existing = Object.FindFirstObjectByType<Canvas>();

        if (existing != null)
        {
            return existing;
        }

        var go = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        return canvas;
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
            Debug.LogError($"Phase3UIBuilder: field '{fieldName}' not found on {target.GetType().Name}");
            return;
        }

        if (value is Object unityObj)
        {
            prop.objectReferenceValue = unityObj;
        }

        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static GameObject CreateProductionMenuItemPrefab(Font font)
    {
        var root = CreateUIObject("ProductionMenuItem", null);
        root.sizeDelta = new Vector2(200, 72);

        var bg = root.gameObject.AddComponent<Image>();
        bg.color = new Color(1f, 1f, 1f, 0.9f);

        var button = root.gameObject.AddComponent<Button>();
        button.targetGraphic = bg;

        RectTransform iconRt = CreateUIObject("Icon", root);
        iconRt.anchorMin = new Vector2(0f, 0.5f);
        iconRt.anchorMax = new Vector2(0f, 0.5f);
        iconRt.pivot = new Vector2(0f, 0.5f);
        iconRt.anchoredPosition = new Vector2(8, 0);
        iconRt.sizeDelta = new Vector2(56, 56);
        var iconImage = iconRt.gameObject.AddComponent<Image>();
        iconImage.preserveAspect = true;

        RectTransform labelRt = CreateUIObject("Label", root);
        labelRt.anchorMin = new Vector2(0f, 0f);
        labelRt.anchorMax = new Vector2(1f, 1f);
        labelRt.offsetMin = new Vector2(72, 4);
        labelRt.offsetMax = new Vector2(-8, -4);
        var labelText = labelRt.gameObject.AddComponent<Text>();
        labelText.font = font;
        labelText.fontSize = 16;
        labelText.alignment = TextAnchor.MiddleLeft;
        labelText.color = Color.black;
        labelText.text = "Building";

        var view = root.gameObject.AddComponent<ProductionMenuItemView>();
        SetField(view, "icon", iconImage);
        SetField(view, "label", labelText);
        SetField(view, "button", button);

        string path = UiPrefabFolder + "/ProductionMenuItem.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root.gameObject, path);
        Object.DestroyImmediate(root.gameObject);

        return prefab;
    }

    private static GameObject CreateProducibleUnitIconPrefab()
    {
        var root = CreateUIObject("ProducibleUnitIcon", null);
        root.sizeDelta = new Vector2(64, 64);

        var image = root.gameObject.AddComponent<Image>();
        image.preserveAspect = true;

        var button = root.gameObject.AddComponent<Button>();
        button.targetGraphic = image;

        string path = UiPrefabFolder + "/ProducibleUnitIcon.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root.gameObject, path);
        Object.DestroyImmediate(root.gameObject);

        return prefab;
    }

    private static void BuildProductionMenu(Transform canvasTransform, GameObject itemPrefab)
    {
        RectTransform panel = CreateUIObject("ProductionMenu", canvasTransform);
        panel.anchorMin = new Vector2(0f, 0f);
        panel.anchorMax = new Vector2(0f, 1f);
        panel.pivot = new Vector2(0f, 0.5f);
        panel.anchoredPosition = Vector2.zero;
        panel.sizeDelta = new Vector2(220, 0);

        var panelImage = panel.gameObject.AddComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.35f);

        var scrollRect = panel.gameObject.AddComponent<ScrollRect>();
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;

        RectTransform viewport = CreateUIObject("Viewport", panel);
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

        var recyclingScrollView = panel.gameObject.AddComponent<RecyclingScrollView>();
        SetField(recyclingScrollView, "content", content);
        SetField(recyclingScrollView, "itemPrefab", itemPrefab);

        BuildingData[] buildings = LoadAllBuildingData();

        var controller = panel.gameObject.AddComponent<ProductionMenuController>();
        SetField(controller, "scrollView", recyclingScrollView);

        var so = new SerializedObject(controller);
        var arrayProp = so.FindProperty("buildings");
        arrayProp.arraySize = buildings.Length;

        for (int i = 0; i < buildings.Length; i++)
        {
            arrayProp.GetArrayElementAtIndex(i).objectReferenceValue = buildings[i];
        }

        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void BuildInfoPanel(Transform canvasTransform, Font font, GameObject producibleUnitIconPrefab)
    {
        RectTransform panel = CreateUIObject("InfoPanel", canvasTransform);
        panel.anchorMin = new Vector2(1f, 0f);
        panel.anchorMax = new Vector2(1f, 1f);
        panel.pivot = new Vector2(1f, 0.5f);
        panel.anchoredPosition = Vector2.zero;
        panel.sizeDelta = new Vector2(240, 0);

        var panelImage = panel.gameObject.AddComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.35f);

        RectTransform panelContent = CreateUIObject("PanelContent", panel);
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
