using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Monta las pantallas iniciales de Target 3 y Target 4 (MockUp 3 y MockUp 4):
/// titulo CALIDAD y los botones de calidad dentro del circulo.
/// Idempotente: se puede correr varias veces.
/// </summary>
public static class BuildTargetsCalidad
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";
    private const string Generated = "Assets/Art/2D/UI/Holobox/Generated";
    private const string Fonts = "Assets/ExternalAssets/TextMesh Pro/Resources/Fonts & Materials/";

    private const float PillW = 390f;
    private const float PillH = 100f;
    private const float PillCenterX = 540f;
    private const float PillFontSize = 36f;

    private static readonly Color PillText = Color.white;

    private sealed class Config
    {
        public int Target;
        public string[] Botones;
        public float[] CentrosY;
    }

    public static string Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            throw new System.Exception($"Active scene is '{scene.path}', expected '{ScenePath}'.");

        Sprite botonSprite = EnsureSprite(Generated + "/Boton Beneficio.png", 40f);
        TMP_FontAsset bold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Fonts + "Roboto-Bold SDF.asset");
        if (bold == null) throw new System.Exception("Roboto-Bold no encontrado.");

        List<Config> configs = new List<Config>
        {
            new Config
            {
                Target = 3,
                Botones = new[] { "Calidad industrial", "Calidad de cocci\u00f3n", "Nutrici\u00f3n" },
                CentrosY = new[] { 734f, 921f, 1108f }
            },
            new Config
            {
                Target = 4,
                Botones = new[] { "Calidad gen\u00e9tica", "Calidad sanitaria", "Calidad fisiol\u00f3gica", "Calidad f\u00edsica" },
                CentrosY = new[] { 639f, 826f, 1013f, 1200f }
            }
        };

        string log = "";

        foreach (Config config in configs)
        {
            string panelName = "[Panel] Target " + config.Target;
            string screenName = "[Screen] Holobox Target " + config.Target;

            Transform panel = null;
            foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (t.name == panelName && t.parent != null && t.parent.name == "Canvas (Holobox)") { panel = t; break; }

            if (panel == null) { log += panelName + ": no existe\n"; continue; }

            // Etiqueta de debug ("This is the target (N)")
            foreach (Transform child in panel)
                if (child.name.StartsWith("[Text] Target")) child.gameObject.SetActive(false);

            Transform screen = panel.Find(screenName);
            if (screen == null) { log += screenName + ": no existe\n"; continue; }

            Transform calidad = screen.Find("[Panel] Beneficio Presente");
            if (calidad == null) calidad = screen.Find("[Panel] Calidad");
            if (calidad == null) { log += screenName + ": sin panel de titulo\n"; continue; }

            calidad.name = "[Panel] Calidad";

            // Titulo
            Transform titulo = calidad.Find("[Text] Titulo");
            if (titulo != null)
            {
                TMP_Text texto = titulo.GetComponent<TMP_Text>();
                texto.text = "CALIDAD";
                texto.alignment = TextAlignmentOptions.Center;
                Place(texto.rectTransform, 140f, 283f, 800f, 60f);
                EditorUtility.SetDirty(texto);
            }

            // Sin descripcion ni selector
            Transform descripcion = calidad.Find("[Text] Descripcion");
            if (descripcion != null) descripcion.gameObject.SetActive(false);

            // El circulo con el radar si se muestra (venia apagado en estas pantallas)
            Transform radar = screen.Find("[Panel] Radar");
            if (radar != null) radar.gameObject.SetActive(true);

            Transform selector = screen.Find("[Panel] Selector");
            if (selector != null) Object.DestroyImmediate(selector.gameObject);

            // Banner inferior vacio (como en el mockup)
            Transform dato = screen.Find("[Panel] Dato/[Text] Tipos de arroz");
            if (dato != null)
            {
                dato.GetComponent<TMP_Text>().text = "";
                EditorUtility.SetDirty(dato);
            }

            Transform handlerTexto = screen.Find("[Handler] Animacion Texto");
            if (handlerTexto != null) handlerTexto.gameObject.SetActive(false);

            // Botones de calidad
            Transform opcionesAnterior = screen.Find("[Panel] Opciones");
            if (opcionesAnterior != null) Object.DestroyImmediate(opcionesAnterior.gameObject);

            GameObject opciones = new GameObject("[Panel] Opciones", typeof(RectTransform));
            opciones.layer = 5;
            opciones.transform.SetParent(screen, false);
            Stretch(opciones.GetComponent<RectTransform>());
            opciones.transform.SetAsLastSibling();

            for (int i = 0; i < config.Botones.Length; i++)
            {
                string nombre = config.Botones[i];
                float centroY = config.CentrosY[i];

                GameObject go = new GameObject("[Button] " + nombre,
                    typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(CanvasGroup));
                go.layer = 5;
                go.transform.SetParent(opciones.transform, false);

                RectTransform rt = go.GetComponent<RectTransform>();
                Place(rt, PillCenterX - PillW * 0.5f, centroY - PillH * 0.5f, PillW, PillH);

                Image image = go.GetComponent<Image>();
                image.sprite = botonSprite;
                image.type = Image.Type.Sliced;
                image.color = Color.white;
                image.raycastTarget = true;

                Button button = go.GetComponent<Button>();
                button.transition = Selectable.Transition.None;
                button.targetGraphic = image;

                CanvasGroup group = go.GetComponent<CanvasGroup>();
                group.alpha = 1f;
                group.interactable = true;
                group.blocksRaycasts = true;

                GameObject labelObject = new GameObject("[Text] Label",
                    typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                labelObject.layer = 5;
                labelObject.transform.SetParent(go.transform, false);

                TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
                label.font = bold;
                label.fontSize = PillFontSize;
                label.color = PillText;
                label.alignment = TextAlignmentOptions.Center;
                label.text = nombre;
                label.raycastTarget = false;
                label.overflowMode = TextOverflowModes.Overflow;
                label.textWrappingMode = TextWrappingModes.NoWrap;

                RectTransform labelRect = label.rectTransform;
                labelRect.anchorMin = Vector2.zero;
                labelRect.anchorMax = Vector2.one;
                labelRect.pivot = new Vector2(0.5f, 0.5f);
                labelRect.offsetMin = new Vector2(14f, 0f);
                labelRect.offsetMax = new Vector2(-14f, 0f);
                labelRect.anchoredPosition = Vector2.zero;
                labelRect.localScale = Vector3.one;

                EditorUtility.SetDirty(image);
                EditorUtility.SetDirty(button);
                EditorUtility.SetDirty(group);
                EditorUtility.SetDirty(label);
            }

            log += panelName + ": " + config.Botones.Length + " botones\n";
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return log;
    }

    private static Sprite EnsureSprite(string path, float border)
    {
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null) throw new System.Exception("No se pudo cargar el sprite: " + path);
        return sprite;
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.anchoredPosition = Vector2.zero;
        rt.localScale = Vector3.one;
    }

    private static void Place(RectTransform rt, float x, float y, float width, float height)
    {
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(width, height);
        rt.anchoredPosition = new Vector2(x + width * 0.5f - 540f, 960f - y - height * 0.5f);
        rt.localScale = Vector3.one;
        rt.localEulerAngles = Vector3.zero;
    }
}
