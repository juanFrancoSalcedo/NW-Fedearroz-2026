using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Monta la transicion de "Alta temperatura" en la pantalla de detalle:
/// fondo calido con blend, termometro caliente, planta al centro, recuadro de
/// variedades recomendadas y desaparicion final de la planta.
/// Idempotente: se puede correr varias veces.
/// </summary>
public static class BuildAltaTemperaturaTransition
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";
    private const string ScreenName = "[Screen] Detalle Alta Temperatura";
    private const string ContentName = "[Panel] Contenido";
    private const string HandlerName = "[Handler] Transicion Alta Temperatura";

    private const string Art = "Assets/Art/2D/UI/Holobox/";
    private const string Generated = "Assets/Art/2D/UI/Holobox/Generated";
    private const string Fonts = "Assets/ExternalAssets/TextMesh Pro/Resources/Fonts & Materials/";

    private const float CardX = 360f;
    private const float CardY = 1250f;
    private const float CardW = 360f;
    private const float CardH = 170f;

    private static readonly Color CardTitleColor = new Color32(186, 227, 212, 255);
    private static readonly Color CardTextColor = new Color32(226, 250, 238, 255);

    public static string Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            throw new System.Exception($"Active scene is '{scene.path}', expected '{ScenePath}'.");

        Transform screen = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == ScreenName && t.parent != null && t.parent.name == "[Panel] Target 2") { screen = t; break; }

        if (screen == null) throw new System.Exception(ScreenName + " no encontrado.");

        Transform content = screen.Find(ContentName);
        if (content == null) throw new System.Exception(ContentName + " no encontrado.");

        Transform cuadro = content.Find("[Image] Cuadro");
        Transform plantaSana = content.Find("[Image] Planta sana");
        Transform plantaEstres = content.Find("[Image] Planta estres");
        Transform termometro = content.Find("[Image] Termometro");

        if (cuadro == null) throw new System.Exception("[Image] Cuadro no encontrado.");
        if (plantaSana == null) throw new System.Exception("[Image] Planta sana no encontrada.");
        if (plantaEstres == null) throw new System.Exception("[Image] Planta estres no encontrada.");
        if (termometro == null) throw new System.Exception("[Image] Termometro no encontrado.");

        Sprite warm = EnsureSprite(Art + "Cuadro fondo Warm.png");
        Sprite termoCaliente = EnsureSprite(Art + "termometroRecurso 2 1.png");
        Sprite termoFrio = EnsureSprite(Art + "termometroRecurso 2 1 Normal.png");
        Sprite cuadroCard = EnsureSprite(Generated + "/Cuadro fondo Opaque.png", 24f);
        Sprite spriteMapa = EnsureSprite(Art + "Map Colombia.png");
        Sprite spriteCaribe = EnsureSprite(Art + "zona caribe 1.png");
        Sprite spriteCaribeCentro = EnsureSprite(Art + "zona caribe y centro 1.png");

        TMP_FontAsset bold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Fonts + "Roboto-Bold SDF.asset");
        if (bold == null) throw new System.Exception("Roboto-Bold no encontrado.");

        // --- Fondo calido (cruce de opacidad sobre el fondo frio) ---
        Transform warmAnterior = content.Find("[Image] Cuadro Warm");
        if (warmAnterior != null) Object.DestroyImmediate(warmAnterior.gameObject);

        GameObject warmObject = new GameObject("[Image] Cuadro Warm", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        warmObject.layer = 5;
        warmObject.transform.SetParent(content, false);
        warmObject.transform.SetSiblingIndex(cuadro.GetSiblingIndex() + 1);

        RectTransform warmRect = warmObject.GetComponent<RectTransform>();
        RectTransform cuadroRect = cuadro as RectTransform;
        warmRect.anchorMin = cuadroRect.anchorMin;
        warmRect.anchorMax = cuadroRect.anchorMax;
        warmRect.pivot = cuadroRect.pivot;
        warmRect.sizeDelta = cuadroRect.sizeDelta;
        warmRect.anchoredPosition = cuadroRect.anchoredPosition;
        warmRect.localScale = Vector3.one;
        warmRect.localEulerAngles = Vector3.zero;

        Image warmImage = warmObject.GetComponent<Image>();
        warmImage.sprite = warm;
        warmImage.type = Image.Type.Simple;
        warmImage.preserveAspect = false;
        warmImage.raycastTarget = false;
        warmImage.color = new Color(1f, 1f, 1f, 0f);

        // --- Recuadro de variedades recomendadas ---
        Transform variedadesAnterior = content.Find("[Panel] Variedades Planta");
        if (variedadesAnterior != null) Object.DestroyImmediate(variedadesAnterior.gameObject);

        GameObject variedades = new GameObject("[Panel] Variedades Planta", typeof(RectTransform), typeof(CanvasGroup));
        variedades.layer = 5;
        variedades.transform.SetParent(content, false);
        Stretch(variedades.GetComponent<RectTransform>());
        variedades.transform.SetAsLastSibling();

        CanvasGroup variedadesGroup = variedades.GetComponent<CanvasGroup>();
        variedadesGroup.alpha = 0f;
        variedadesGroup.interactable = false;
        variedadesGroup.blocksRaycasts = false;

        Image card = NewImage("[Image] Cuadro Variedades", variedades.transform, cuadroCard, Image.Type.Sliced,
            CardX, CardY, CardW, CardH);

        NewTextIn("[Text] Titulo", card.transform, bold, "Variedades recomendadas", 24f, CardTitleColor,
            TextAlignmentOptions.Center, 0f, 46f, CardW - 40f, 34f);

        NewTextIn("[Text] Variedades", card.transform, bold, "Zona Caribe y zona centro", 26f, CardTextColor,
            TextAlignmentOptions.Center, 0f, -14f, CardW - 40f, 86f);

        // Corrige textos que quedaron mal codificados en la escena.
        Transform descripcion = screen.Find("[Panel] Titulo/[Text] Descripcion");
        if (descripcion != null)
        {
            descripcion.GetComponent<TMP_Text>().text =
                "El calor pone a prueba la floraci\u00f3n:\n" +
                "Gen\u00e9tica que resiste el calor y llena el grano.";
            EditorUtility.SetDirty(descripcion);
        }

        Transform variedadesTexto = screen.Find("[Panel] Variedades/[Text] Variedades");
        if (variedadesTexto != null)
        {
            variedadesTexto.GetComponent<TMP_Text>().text = "Zona Caribe y zona centro";
            EditorUtility.SetDirty(variedadesTexto);
        }

        // --- Mapa por zonas (fase 2) ---
        Transform mapaAnterior = content.Find("[Panel] Mapa");
        if (mapaAnterior != null) Object.DestroyImmediate(mapaAnterior.gameObject);

        GameObject mapa = new GameObject("[Panel] Mapa", typeof(RectTransform));
        mapa.layer = 5;
        mapa.transform.SetParent(content, false);
        Stretch(mapa.GetComponent<RectTransform>());
        mapa.transform.SetAsLastSibling();

        float mapaW = 646f;
        float mapaH = 870f;
        float mapaX = 540f - mapaW * 0.5f;
        float mapaY = 925f - mapaH * 0.5f;

        Image mapaBase = NewImage("[Image] Mapa Colombia", mapa.transform, spriteMapa, Image.Type.Simple,
            mapaX, mapaY, mapaW, mapaH);
        Image mapaCaribe = NewImage("[Image] Mapa Zona Caribe", mapa.transform, spriteCaribe, Image.Type.Simple,
            mapaX, mapaY, mapaW, mapaH);
        Image mapaCaribeCentro = NewImage("[Image] Mapa Zona Caribe y Centro", mapa.transform, spriteCaribeCentro,
            Image.Type.Simple, mapaX, mapaY, mapaW, mapaH);

        SetAlpha(mapaBase, 0f);
        SetAlpha(mapaCaribe, 0f);
        SetAlpha(mapaCaribeCentro, 0f);

        // El radar se apaga con un CanvasGroup para incluir sus lineas.
        Transform radarTransform = content.Find("[Image] Radar");
        if (radarTransform == null) throw new System.Exception("[Image] Radar no encontrado.");

        CanvasGroup radarGroup = radarTransform.GetComponent<CanvasGroup>();
        if (radarGroup == null)
            radarGroup = radarTransform.gameObject.AddComponent<CanvasGroup>();

        radarGroup.alpha = 1f;
        radarGroup.interactable = false;
        radarGroup.blocksRaycasts = false;

        // Radar de fondo del canvas: se ve a traves de la tarjeta semitransparente.
        Transform radarFondoTransform = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "[Panel] Radar" && t.parent != null && t.parent.name == "Canvas (Holobox)") { radarFondoTransform = t; break; }

        if (radarFondoTransform == null) throw new System.Exception("[Panel] Radar (fondo) no encontrado.");

        CanvasGroup radarFondoGroup = radarFondoTransform.GetComponent<CanvasGroup>();
        if (radarFondoGroup == null)
            radarFondoGroup = radarFondoTransform.gameObject.AddComponent<CanvasGroup>();

        radarFondoGroup.alpha = 1f;
        radarFondoGroup.interactable = false;
        radarFondoGroup.blocksRaycasts = false;
        EditorUtility.SetDirty(radarFondoGroup);

        // --- Handler ---
        Transform handlerAnterior = screen.Find(HandlerName);
        if (handlerAnterior != null) Object.DestroyImmediate(handlerAnterior.gameObject);

        GameObject handlerObject = new GameObject(HandlerName, typeof(RectTransform));
        handlerObject.layer = 5;
        handlerObject.transform.SetParent(screen, false);
        handlerObject.transform.SetSiblingIndex(0);
        Stretch(handlerObject.GetComponent<RectTransform>());

        AltaTemperaturaTransition handler = handlerObject.AddComponent<AltaTemperaturaTransition>();

        SerializedObject so = new SerializedObject(handler);
        so.FindProperty("cuadroWarm").objectReferenceValue = warmImage;
        so.FindProperty("termometro").objectReferenceValue = termometro.GetComponent<Image>();
        so.FindProperty("termometroFrio").objectReferenceValue = termoFrio;
        so.FindProperty("termometroCaliente").objectReferenceValue = termoCaliente;
        so.FindProperty("plantaSana").objectReferenceValue = plantaSana as RectTransform;
        so.FindProperty("plantaEstres").objectReferenceValue = plantaEstres.GetComponent<Graphic>();
        so.FindProperty("variedades").objectReferenceValue = variedadesGroup;
        so.FindProperty("posicionPlantaCentro").vector2Value = new Vector2(0f, -50f);
        so.FindProperty("escalaPlantaCentro").floatValue = 1.18f;
        so.FindProperty("tiempoLectura").floatValue = 7f;
        so.FindProperty("halo").objectReferenceValue = content.Find("[Image] Halo").GetComponent<Graphic>();
        so.FindProperty("radar").objectReferenceValue = radarGroup;
        so.FindProperty("radarFondo").objectReferenceValue = radarFondoGroup;
        so.FindProperty("mapaBase").objectReferenceValue = mapaBase;
        so.FindProperty("mapaCaribe").objectReferenceValue = mapaCaribe;
        so.FindProperty("mapaCaribeCentro").objectReferenceValue = mapaCaribeCentro;
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorUtility.SetDirty(radarGroup);
        EditorUtility.SetDirty(mapaBase);
        EditorUtility.SetDirty(mapaCaribe);
        EditorUtility.SetDirty(mapaCaribeCentro);

        EditorUtility.SetDirty(warmImage);
        EditorUtility.SetDirty(variedadesGroup);
        EditorUtility.SetDirty(handler);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return "Transicion Alta temperatura montada (fondo warm, termometro caliente, planta al centro, variedades, salida).";
    }

    private static Image NewImage(string name, Transform parent, Sprite sprite, Image.Type type,
        float x, float y, float w, float h)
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

        Place(image.rectTransform, x, y, w, h);
        return image;
    }

    private static TextMeshProUGUI NewTextIn(string name, Transform parent, TMP_FontAsset font, string value,
        float size, Color color, TextAlignmentOptions alignment, float offsetX, float offsetY, float w, float h)
    {
        TextMeshProUGUI text = NewText(name, parent, font, value, size, color, alignment, 0f, 0f, w, h);

        RectTransform rt = text.rectTransform;
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(offsetX, offsetY);
        rt.localScale = Vector3.one;

        return text;
    }

    private static TextMeshProUGUI NewText(string name, Transform parent, TMP_FontAsset font, string value,
        float size, Color color, TextAlignmentOptions alignment, float x, float y, float w, float h)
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
        text.lineSpacing = 6f;

        Place(text.rectTransform, x, y, w, h);
        return text;
    }

    private static Sprite EnsureSprite(string path, float border = 0f)
    {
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

    private static void SetAlpha(Image image, float alpha)
    {
        Color color = image.color;
        color.a = alpha;
        image.color = color;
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
