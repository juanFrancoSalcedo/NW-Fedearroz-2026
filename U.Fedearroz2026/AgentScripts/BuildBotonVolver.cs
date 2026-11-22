using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Convierte el boton "Volver" invisible de pantalla completa (que cerraba el detalle con
/// cualquier toque) en un boton visible abajo a la izquierda, como el de Reiniciar.
/// Idempotente: se puede correr varias veces.
/// </summary>
public static class BuildBotonVolver
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";

    private const string Generated = "Assets/Art/2D/UI/Holobox/Generated";
    private const string Fonts = "Assets/ExternalAssets/TextMesh Pro/Resources/Fonts & Materials/";

    private const float BtnX = 130f;
    private const float BtnY = 1796f;
    private const float BtnW = 310f;
    private const float BtnH = 82f;

    private static readonly Color BtnTextColor = new Color32(186, 227, 212, 255);

    private static readonly string[] Pantallas =
    {
        "[Screen] Beneficio Presente",
        "[Screen] Detalle Alta Temperatura",
        "[Screen] Detalle Baja Temperatura",
        "[Screen] Detalle Alta Radiación",
        "[Screen] Detalle Baja Radiación",
        "[Screen] Detalle Alta Presión de Enfermedades",
        "[Screen] Detalle Baja Presión de Enfermedades"
    };

    public static string Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            throw new System.Exception($"Active scene is '{scene.path}', expected '{ScenePath}'.");

        Transform panel = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "[Panel] Target 2" && t.parent != null && t.parent.name == "Canvas (Holobox)") { panel = t; break; }

        if (panel == null) throw new System.Exception("[Panel] Target 2 no encontrado.");

        Target2DetailController controller = Object.FindFirstObjectByType<Target2DetailController>(FindObjectsInactive.Include);
        if (controller == null) throw new System.Exception("Target2DetailController no encontrado.");

        Sprite sprite = EnsureSprite(Generated + "/Button1 Opaque.png");
        TMP_FontAsset bold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Fonts + "Roboto-Bold SDF.asset");
        if (bold == null) throw new System.Exception("Roboto-Bold no encontrado.");

        string log = "";

        foreach (string nombre in Pantallas)
        {
            Transform screen = panel.Find(nombre);
            if (screen == null) { log += nombre + ": no existe\n"; continue; }

            Transform volver = screen.Find("[Button] Volver");
            if (volver == null) { log += nombre + ": sin boton Volver\n"; continue; }

            RectTransform rt = (RectTransform)volver;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(BtnW, BtnH);
            rt.anchoredPosition = new Vector2(BtnX + BtnW * 0.5f - 540f, 960f - BtnY - BtnH * 0.5f);
            rt.localScale = Vector3.one;
            rt.localEulerAngles = Vector3.zero;

            Image image = volver.GetComponent<Image>();
            if (image == null) image = volver.gameObject.AddComponent<Image>();

            image.sprite = sprite;
            image.type = Image.Type.Simple;
            image.color = Color.white;
            image.raycastTarget = true;

            Button button = volver.GetComponent<Button>();
            if (button == null) button = volver.gameObject.AddComponent<Button>();

            button.transition = Selectable.Transition.None;
            button.targetGraphic = image;
            button.interactable = true;

            for (int i = button.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
                UnityEventTools.RemovePersistentListener(button.onClick, i);

            UnityEventTools.AddVoidPersistentListener(button.onClick, controller.CerrarDetalle);

            CanvasGroup group = volver.GetComponent<CanvasGroup>();
            if (group == null) group = volver.gameObject.AddComponent<CanvasGroup>();

            group.alpha = 1f;
            group.interactable = true;
            group.blocksRaycasts = true;

            Transform label = volver.Find("[Text] Label");
            if (label == null)
            {
                GameObject labelObject = new GameObject("[Text] Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                labelObject.layer = 5;
                labelObject.transform.SetParent(volver, false);
                label = labelObject.transform;
            }

            TextMeshProUGUI text = label.GetComponent<TextMeshProUGUI>();
            if (text == null) text = label.gameObject.AddComponent<TextMeshProUGUI>();

            text.font = bold;
            text.fontSize = 30f;
            text.color = BtnTextColor;
            text.alignment = TextAlignmentOptions.Center;
            text.text = "VOLVER";
            text.raycastTarget = false;
            text.overflowMode = TextOverflowModes.Overflow;
            text.textWrappingMode = TextWrappingModes.NoWrap;

            RectTransform labelRect = text.rectTransform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.pivot = new Vector2(0.5f, 0.5f);
            labelRect.offsetMin = new Vector2(12f, 0f);
            labelRect.offsetMax = new Vector2(-12f, 0f);
            labelRect.anchoredPosition = Vector2.zero;
            labelRect.localScale = Vector3.one;

            volver.SetAsLastSibling();

            EditorUtility.SetDirty(image);
            EditorUtility.SetDirty(button);
            EditorUtility.SetDirty(group);
            EditorUtility.SetDirty(text);

            log += nombre + ": Volver visible\n";
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return log;
    }

    private static Sprite EnsureSprite(string path)
    {
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null) throw new System.Exception("No se pudo cargar el sprite: " + path);
        return sprite;
    }
}
