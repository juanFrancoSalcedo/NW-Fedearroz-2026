using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class BuildTarget1Final
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";
    private const string Art = "Assets/Art/2D/UI/Holobox/";
    private const string Generated = "Assets/Art/2D/UI/Holobox/Generated";
    private const string Fonts = "Assets/ExternalAssets/TextMesh Pro/Resources/Fonts & Materials/";
    private const string ScreenName = "[Screen] Beneficio Presente Final";

    private static readonly Color Yellow = new Color32(255, 204, 0, 255);
    private static readonly Color PillFill = new Color32(112, 255, 85, 255);
    private static readonly Color PillText = new Color32(8, 20, 8, 255);

    // Medidas tomadas de MockUp1.5.png.
    private static readonly string[] PlantNames =
    {
        "Fedearroz Llanero", "Fedearroz Aramus CL", "Fedearroz 70", "Fedearroz 75",
        "Fedearroz 2000", "Fedearroz Itagua", "Fedearroz Ibis CL"
    };

    private static readonly Rect[] PlantRects =
    {
        new Rect(316f, 469f, 190f, 251f),
        new Rect(591f, 468f, 190f, 251f),
        new Rect(96f, 664f, 200f, 264f),
        new Rect(791f, 706f, 190f, 251f),
        new Rect(199f, 978f, 190f, 251f),
        new Rect(709f, 992f, 200f, 264f),
        new Rect(451f, 1066f, 190f, 251f)
    };

    private static readonly Rect[] PillRects =
    {
        new Rect(296f, 713f, 226f, 34f),
        new Rect(554f, 713f, 260f, 34f),
        new Rect(105f, 923f, 176f, 34f),
        new Rect(797f, 952f, 176f, 34f),
        new Rect(187f, 1229f, 204f, 34f),
        new Rect(700f, 1251f, 204f, 34f),
        new Rect(439f, 1318f, 204f, 34f)
    };

    private const float PillPad = 12f;

    public static string Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            throw new System.Exception($"Active scene is '{scene.path}', expected '{ScenePath}'.");

        GameObject panel = FindPanel("[Panel] Target 1");
        if (panel == null) throw new System.Exception("[Panel] Target 1 no encontrado.");

        Transform baseScreen = panel.transform.Find("[Screen] Holobox Target 1");
        if (baseScreen == null) throw new System.Exception("[Screen] Holobox Target 1 no encontrado.");

        Transform previous = panel.transform.Find(ScreenName);
        if (previous != null) Object.DestroyImmediate(previous.gameObject);

        Sprite cuadro = EnsureSprite(Generated + "/Cuadro fondo Opaque.png", 24f);
        Sprite radar = EnsureSprite(Generated + "/Radar Detalle.png", 0f);
        Sprite lines = EnsureSprite(Art + "RotationLinesRadar.png", 0f);
        Sprite halo = EnsureSprite(Generated + "/Halo Beneficio.png", 0f);
        Sprite plant = EnsureSprite(Art + "Holograma Ne\u00f3n de Planta de Arroz.png", 0f);
        Sprite pill = EnsurePillSprite();

        TMP_FontAsset bold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Fonts + "Roboto-Bold SDF.asset");
        TMP_FontAsset regular = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Fonts + "Roboto-Regular-Outline SDF.asset");
        if (bold == null || regular == null) throw new System.Exception("Fuentes Roboto no encontradas.");

        GameObject detail = NewGroup(ScreenName, panel.transform);
        Stretch(detail.GetComponent<RectTransform>());

        // Título
        GameObject title = NewGroup("[Panel] Titulo", detail.transform);
        Stretch(title.GetComponent<RectTransform>());
        NewImage("[Image] Cuadro Titulo", title.transform, cuadro, Image.Type.Sliced, 114f, 205f, 851f, 227f);
        NewText("[Text] Titulo", title.transform, bold, "BENEFICIO PRESENTE", 48f, Yellow,
            TextAlignmentOptions.Center, 136f, 233f, 800f, 60f);
        NewText("[Text] Descripcion", title.transform, regular,
            "Lo que hoy aporta la diversidad\nVariedades Fedearroz que hoy llegan al agricultor y a su mesa", 28f, Yellow,
            TextAlignmentOptions.Center, 132f, 327f, 800f, 81f);

        // Contenido
        GameObject content = NewGroup("[Panel] Contenido", detail.transform);
        Stretch(content.GetComponent<RectTransform>());

        NewImage("[Image] Cuadro", content.transform, cuadro, Image.Type.Sliced, 87f, 459f, 906f, 923f);
        NewImage("[Image] Halo", content.transform, halo, Image.Type.Simple, 120f, 520f, 840f, 840f);

        Image radarImage = NewImage("[Image] Radar", content.transform, radar, Image.Type.Simple, 125f, 525f, 830f, 830f);
        Color crossColor = new Color32(96, 124, 80, 235);
        NewImage("[Image] Linea Horizontal", radarImage.transform, null, Image.Type.Simple, 660f, 2f, centered: true).color = crossColor;
        NewImage("[Image] Linea Vertical", radarImage.transform, null, Image.Type.Simple, 2f, 660f, centered: true).color = crossColor;
        NewImage("[Image] RotationLinesRadar", radarImage.transform, lines, Image.Type.Simple, 700f, 700f, centered: true);

        for (int i = 0; i < PlantRects.Length; i++)
        {
            Rect r = PlantRects[i];
            NewImage("[Image] Planta " + (i + 1), content.transform, plant, Image.Type.Simple, r.x, r.y, r.width, r.height);
        }

        // Etiquetas
        for (int i = 0; i < PillRects.Length; i++)
        {
            Rect r = PillRects[i];
            Image pillImage = NewImage("[Image] Etiqueta " + (i + 1), content.transform, pill, Image.Type.Sliced,
                r.x - PillPad, r.y - PillPad, r.width + PillPad * 2f, r.height + PillPad * 2f);

            NewText("[Text] Label", pillImage.transform, bold, PlantNames[i], 24f, PillText,
                TextAlignmentOptions.Center, 0f, 0f, 0f, 0f, stretch: true);
        }

        // Selector (copia del original)
        Transform selector = baseScreen.Find("[Panel] Selector");
        if (selector != null)
        {
            GameObject copy = Object.Instantiate(selector.gameObject, detail.transform, false);
            copy.name = "[Panel] Selector";
            copy.SetActive(true);
        }

        // Banner
        GameObject dato = NewGroup("[Panel] Dato", detail.transform);
        Stretch(dato.GetComponent<RectTransform>());
        NewImage("[Image] Cuadro Dato", dato.transform, cuadro, Image.Type.Sliced, 114f, 1565f, 851f, 222f);
        NewText("[Text] Tipos de arroz", dato.transform, bold, "Más de 7.000 tipos de arroz conservados", 40f, Yellow,
            TextAlignmentOptions.Center, 138f, 1633f, 800f, 88f);

        // Marca W
        foreach (Transform child in baseScreen)
        {
            if (!child.name.StartsWith("[Image] W")) continue;
            GameObject copy = Object.Instantiate(child.gameObject, detail.transform, false);
            copy.name = child.name;
        }

        // Manager
        ManagerTargetOne manager = Object.FindFirstObjectByType<ManagerTargetOne>(FindObjectsInactive.Include);
        if (manager != null)
        {
            SerializedObject so = new SerializedObject(manager);
            so.FindProperty("pantallaFinal").objectReferenceValue = detail;
            so.FindProperty("pantallaBase").objectReferenceValue = baseScreen.gameObject;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(manager);
        }

        detail.SetActive(false);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return "Pantalla final 1.5 construida y asignada al ManagerTargetOne.";
    }

    private static Sprite EnsurePillSprite()
    {
        const string name = "Etiqueta Beneficio.png";
        string assetPath = Generated + "/" + name;

        int ss = 4;
        int pad = Mathf.RoundToInt(PillPad);
        int width = 320;
        int height = 34 + pad * 2;
        int texW = width * ss;
        int texH = height * ss;
        float halfW = width * 0.5f;
        float halfH = height * 0.5f;
        float radius = 17f;
        float glowFalloff = 7f;
        float glowStrength = 0.55f;

        Texture2D texture = new Texture2D(texW, texH, TextureFormat.RGBA32, false);
        Color32[] pixels = new Color32[texW * texH];

        for (int py = 0; py < texH; py++)
        {
            float y = (py + 0.5f) / ss - halfH;
            for (int px = 0; px < texW; px++)
            {
                float x = (px + 0.5f) / ss - halfW;
                float qx = Mathf.Abs(x) - (halfW - radius - pad);
                float qy = Mathf.Abs(y) - (halfH - radius - pad);
                float ox = Mathf.Max(qx, 0f);
                float oy = Mathf.Max(qy, 0f);
                float dist = Mathf.Sqrt(ox * ox + oy * oy) + Mathf.Min(Mathf.Max(qx, qy), 0f) - radius;

                Color c;
                if (dist <= 0f)
                    c = PillFill;
                else
                {
                    float a = glowStrength * Mathf.Exp(-Mathf.Pow(dist / glowFalloff, 1.6f));
                    c = new Color(PillFill.r, PillFill.g, PillFill.b, a);
                }

                pixels[py * texW + px] = c;
            }
        }

        // downsample
        Texture2D outTex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        Color32[] outPixels = new Color32[width * height];
        float inv = 1f / (ss * ss);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float r = 0f, g = 0f, b = 0f, a = 0f;
                for (int sy = 0; sy < ss; sy++)
                {
                    int row = (y * ss + sy) * texW;
                    for (int sx = 0; sx < ss; sx++)
                    {
                        Color32 p = pixels[row + x * ss + sx];
                        float pa = p.a / 255f;
                        r += p.r * pa;
                        g += p.g * pa;
                        b += p.b * pa;
                        a += pa;
                    }
                }
                if (a <= 0.0001f) outPixels[y * width + x] = new Color32(0, 0, 0, 0);
                else outPixels[y * width + x] = new Color32(
                    (byte)Mathf.Clamp(Mathf.RoundToInt(r / a), 0, 255),
                    (byte)Mathf.Clamp(Mathf.RoundToInt(g / a), 0, 255),
                    (byte)Mathf.Clamp(Mathf.RoundToInt(b / a), 0, 255),
                    (byte)Mathf.Clamp(Mathf.RoundToInt(a * inv * 255f), 0, 255));
            }
        }

        outTex.SetPixels32(outPixels);
        outTex.Apply();
        Object.DestroyImmediate(texture);

        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        byte[] png = outTex.EncodeToPNG();
        Object.DestroyImmediate(outTex);

        File.WriteAllBytes(Path.Combine(projectRoot, assetPath), png);
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);

        TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer != null)
        {
            int slice = Mathf.RoundToInt(radius + pad);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.spriteBorder = new Vector4(slice, slice, slice, slice);
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
    }

    private static GameObject NewGroup(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = 5;
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().localScale = Vector3.one;
        return go;
    }

    private static Image NewImage(string name, Transform parent, Sprite sprite, Image.Type type, float x, float y, float w, float h)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.layer = 5;
        go.transform.SetParent(parent, false);
        Image image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.type = type;
        image.color = Color.white;
        image.raycastTarget = false;
        image.preserveAspect = false;
        image.rectTransform.localScale = Vector3.one;
        Place(image.rectTransform, x, y, w, h);
        return image;
    }

    private static Image NewImage(string name, Transform parent, Sprite sprite, Image.Type type, float w, float h, bool centered)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.layer = 5;
        go.transform.SetParent(parent, false);
        Image image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.type = type;
        image.color = Color.white;
        image.raycastTarget = false;
        image.preserveAspect = false;
        image.rectTransform.localScale = Vector3.one;
        RectTransform rt = image.rectTransform;
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = Vector2.zero;
        return image;
    }

    private static TextMeshProUGUI NewText(string name, Transform parent, TMP_FontAsset font, string value,
        float size, Color color, TextAlignmentOptions alignment, float x, float y, float w, float h, bool stretch = false)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.layer = 5;
        go.transform.SetParent(parent, false);
        TextMeshProUGUI text = go.GetComponent<TextMeshProUGUI>();
        text.font = font;
        text.fontSize = size;
        text.color = color;
        text.alignment = alignment;
        text.text = value;
        text.raycastTarget = false;
        text.overflowMode = TextOverflowModes.Overflow;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.rectTransform.localScale = Vector3.one;

        if (stretch)
        {
            RectTransform rt = text.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(6f, 0f);
            rt.offsetMax = new Vector2(-6f, 0f);
            rt.anchoredPosition = Vector2.zero;
        }
        else
        {
            Place(text.rectTransform, x, y, w, h);
        }
        return text;
    }

    private static Sprite EnsureSprite(string path, float border)
    {
        if (AssetImporter.GetAtPath(path) == null || path.Contains("/Generated/"))
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            bool dirty = false;
            if (importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                dirty = true;
            }
            if (!Mathf.Approximately(importer.spritePixelsPerUnit, 100f))
            {
                importer.spritePixelsPerUnit = 100f;
                dirty = true;
            }
            if (border > 0f && !Mathf.Approximately(importer.spriteBorder.x, border))
            {
                importer.spriteBorder = new Vector4(border, border, border, border);
                dirty = true;
            }
            if (!importer.alphaIsTransparency)
            {
                importer.alphaIsTransparency = true;
                dirty = true;
            }
            if (dirty) importer.SaveAndReimport();
        }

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

    private static GameObject FindPanel(string name)
    {
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == name && t.parent != null && t.parent.name == "Canvas (Holobox)")
                return t.gameObject;
        return null;
    }
}
