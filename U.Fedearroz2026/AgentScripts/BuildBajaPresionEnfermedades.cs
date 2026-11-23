using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Crea el detalle de "Baja presión de enfermedades": la planta sube desde el piso,
/// aparece el contenedor con las variedades recomendadas y despues el mapa por zonas.
/// Idempotente: se puede correr varias veces.
/// </summary>
public static class BuildBajaPresionEnfermedades
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";
    private const string SourceName = "[Screen] Detalle Alta Presión de Enfermedades";
    private const string ScreenName = "[Screen] Detalle Baja Presión de Enfermedades";

    private const string Art = "Assets/Art/2D/UI/Holobox/";
    private const string Generated = "Assets/Art/2D/UI/Holobox/Generated";
    private const string Fonts = "Assets/ExternalAssets/TextMesh Pro/Resources/Fonts & Materials/";

    private const float PlantX = 320f;
    private const float PlantY = 650f;
    private const float PlantW = 440f;
    private const float PlantH = 440f;

    private const float CardX = 170f;
    private const float CardY = 1105f;
    private const float CardW = 740f;
    private const float CardH = 250f;

    private const string Variedades = "Todas las variedades Fedearroz";

    private static readonly Color TituloColor = new Color32(186, 227, 212, 255);
    private static readonly Color ListaColor = new Color32(226, 250, 238, 255);

    public static string Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            throw new System.Exception($"Active scene is '{scene.path}', expected '{ScenePath}'.");

        Transform panel = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "[Panel] Target 2" && t.parent != null && t.parent.name == "Canvas (Holobox)") { panel = t; break; }

        if (panel == null) throw new System.Exception("[Panel] Target 2 no encontrado.");

        Transform source = panel.Find(SourceName);
        if (source == null) throw new System.Exception(SourceName + " no encontrado.");

        Sprite plantaSprite = EnsureSprite(Art + "Arroz hologr\u00e1fico con base luminosa 1.png");
        Sprite cuadroSprite = EnsureSprite(Generated + "/Cuadro fondo Opaque.png", 24f);
        Sprite mapaColombia = EnsureSprite(Art + "Map Colombia.png");
        Sprite mapaCaribe = EnsureSprite(Art + "zona caribe 1.png");
        Sprite mapaLlanos = EnsureSprite(Art + "zonas whole.png");

        TMP_FontAsset bold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Fonts + "Roboto-Bold SDF.asset");
        if (bold == null) throw new System.Exception("Roboto-Bold no encontrado.");

        Transform anterior = panel.Find(ScreenName);
        if (anterior != null)
            Object.DestroyImmediate(anterior.gameObject);

        GameObject clone = Object.Instantiate(source.gameObject, panel, false);
        clone.name = ScreenName;
        clone.transform.SetSiblingIndex(source.GetSiblingIndex() + 1);

        Transform cloneTransform = clone.transform;

        // Esta pantalla usa su propio panel de variedades y mapa; conserva el banner inferior.
        Borrar(cloneTransform, "[Panel] Contenido/[Panel] Plantas");
        Borrar(cloneTransform, "[Panel] Contenido/[Panel] Mapa");
        Borrar(cloneTransform, "[Panel] Contenido/[Panel] Variedades Planta");
        Borrar(cloneTransform, "[Handler] Transicion Enfermedades");

        Transform contenido = cloneTransform.Find("[Panel] Contenido");
        if (contenido == null) throw new System.Exception("[Panel] Contenido no encontrado.");

        // Planta que sube desde el piso
        Transform plantaAnterior = contenido.Find("[Panel] Planta");
        if (plantaAnterior != null) Object.DestroyImmediate(plantaAnterior.gameObject);

        GameObject plantaObject = new GameObject("[Panel] Planta", typeof(RectTransform));
        plantaObject.layer = 5;
        plantaObject.transform.SetParent(contenido, false);
        Stretch(plantaObject.GetComponent<RectTransform>());

        GameObject plantaImagen = new GameObject("[Image] Planta Sana", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        plantaImagen.layer = 5;
        plantaImagen.transform.SetParent(plantaObject.transform, false);

        Image imagen = plantaImagen.GetComponent<Image>();
        imagen.sprite = plantaSprite;
        imagen.type = Image.Type.Simple;
        imagen.preserveAspect = true;
        imagen.raycastTarget = false;

        Place(imagen.rectTransform, PlantX, PlantY, PlantW, PlantH);

        // Contenedor de variedades dentro del circulo
        Transform cardAnterior = contenido.Find("[Panel] Variedades Planta");
        if (cardAnterior != null) Object.DestroyImmediate(cardAnterior.gameObject);

        GameObject card = new GameObject("[Panel] Variedades Planta", typeof(RectTransform), typeof(CanvasGroup));
        card.layer = 5;
        card.transform.SetParent(contenido, false);
        Stretch(card.GetComponent<RectTransform>());

        CanvasGroup cardGroup = card.GetComponent<CanvasGroup>();
        cardGroup.alpha = 0f;
        cardGroup.interactable = false;
        cardGroup.blocksRaycasts = false;

        Image fondo = NewImage("[Image] Cuadro Variedades", card.transform, cuadroSprite, CardX, CardY, CardW, CardH);

        NewTextIn("[Text] Titulo", fondo.transform, bold, "Variedades recomendadas", 26f, TituloColor,
            0f, 92f, CardW - 40f, 34f);

        NewTextIn("[Text] Variedades", fondo.transform, bold, Variedades, 24f, ListaColor,
            0f, -16f, CardW - 40f, 170f);

        // Mapa por zonas (fase 2)
        GameObject mapaObject = new GameObject("[Panel] Mapa", typeof(RectTransform));
        mapaObject.layer = 5;
        mapaObject.transform.SetParent(contenido, false);
        Stretch(mapaObject.GetComponent<RectTransform>());
        mapaObject.transform.SetAsLastSibling();

        float mapaW = 646f;
        float mapaH = 870f;
        float mapaX = 540f - mapaW * 0.5f;
        float mapaY = 925f - mapaH * 0.5f;

        Image imagenBase = CrearMapa("[Image] Mapa Colombia", mapaObject.transform, mapaColombia, mapaX, mapaY, mapaW, mapaH);
        Image imagenCaribe = CrearMapa("[Image] Mapa Zona Caribe", mapaObject.transform, mapaCaribe, mapaX, mapaY, mapaW, mapaH);
        Image imagenLlanos = CrearMapa("[Image] Mapa Zonas", mapaObject.transform, mapaLlanos, mapaX, mapaY, mapaW, mapaH);

        AlinearConBase(imagenLlanos.rectTransform, imagenBase.rectTransform, mapaLlanos);

        // Fades del circulo y radar
        Transform haloTransform = contenido.Find("[Image] Halo");
        Transform radarTransform = contenido.Find("[Image] Radar");
        if (haloTransform == null) throw new System.Exception("[Image] Halo no encontrado.");
        if (radarTransform == null) throw new System.Exception("[Image] Radar no encontrado.");

        CanvasGroup radarGroup = radarTransform.GetComponent<CanvasGroup>();
        if (radarGroup == null)
            radarGroup = radarTransform.gameObject.AddComponent<CanvasGroup>();

        radarGroup.alpha = 1f;
        radarGroup.interactable = false;
        radarGroup.blocksRaycasts = false;
        EditorUtility.SetDirty(radarGroup);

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

        // Textos del titulo
        Transform titulo = cloneTransform.Find("[Panel] Titulo/[Text] Titulo");
        if (titulo != null)
        {
            TMP_Text textoTituloPantalla = titulo.GetComponent<TMP_Text>();
            textoTituloPantalla.text = "BAJA PRESI\u00d3N DE ENFERMEDADES:";
            textoTituloPantalla.fontSize = 42f;
            EditorUtility.SetDirty(titulo);
        }

        Transform descripcion = cloneTransform.Find("[Panel] Titulo/[Text] Descripcion");
        if (descripcion != null)
        {
            descripcion.GetComponent<TMP_Text>().text =
                "Un ambiente limpio\nUn cultivo sano y productivo";
            EditorUtility.SetDirty(descripcion);
        }

        Transform bannerTitulo = cloneTransform.Find("[Panel] Variedades/[Text] Titulo");
        if (bannerTitulo != null)
        {
            bannerTitulo.GetComponent<TMP_Text>().text = "Variedades recomendadas";
            EditorUtility.SetDirty(bannerTitulo);
        }

        Transform bannerVariedades = cloneTransform.Find("[Panel] Variedades/[Text] Variedades");
        if (bannerVariedades != null)
        {
            bannerVariedades.GetComponent<TMP_Text>().text = "Pa\u00eds";
            EditorUtility.SetDirty(bannerVariedades);
        }

        // Handler
        GameObject handlerObject = new GameObject("[Handler] Transicion Baja Enfermedades", typeof(RectTransform));
        handlerObject.layer = 5;
        handlerObject.transform.SetParent(cloneTransform, false);
        handlerObject.transform.SetSiblingIndex(0);
        Stretch(handlerObject.GetComponent<RectTransform>());

        DetalleBajaEnfermedadesTransition handler = handlerObject.AddComponent<DetalleBajaEnfermedadesTransition>();

        SerializedObject so = new SerializedObject(handler);
        so.FindProperty("planta").objectReferenceValue = imagen.rectTransform;
        so.FindProperty("variedades").objectReferenceValue = cardGroup;
        so.FindProperty("halo").objectReferenceValue = haloTransform.GetComponent<Graphic>();
        so.FindProperty("radar").objectReferenceValue = radarGroup;
        so.FindProperty("radarFondo").objectReferenceValue = radarFondoGroup;
        so.FindProperty("mapaBase").objectReferenceValue = imagenBase;
        so.FindProperty("mapaCaribe").objectReferenceValue = imagenCaribe;
        so.FindProperty("mapaLlanos").objectReferenceValue = imagenLlanos;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(handler);

        // Boton de reinicio del clon
        Transform restart = cloneTransform.Find("[Button] Reiniciar");
        if (restart != null)
        {
            Button button = restart.GetComponent<Button>();
            for (int i = button.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
                UnityEventTools.RemovePersistentListener(button.onClick, i);

            UnityEventTools.AddVoidPersistentListener(button.onClick, handler.ReiniciarTransicion);
            EditorUtility.SetDirty(button);
        }

        // --- Controller y boton del menu ---
        Target2DetailController controller = Object.FindFirstObjectByType<Target2DetailController>(FindObjectsInactive.Include);
        if (controller == null) throw new System.Exception("Target2DetailController no encontrado.");

        SerializedObject controllerObject = new SerializedObject(controller);
        controllerObject.FindProperty("detailBajaPresionEnfermedades").objectReferenceValue = clone;
        controllerObject.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(controller);

        Transform menu = panel.Find("[Screen] Holobox Target 2");
        Transform menuButton = menu != null ? FindDeep(menu, "[Button] Baja presion enfermedades") : null;
        if (menuButton == null) throw new System.Exception("[Button] Baja presion enfermedades no encontrado.");

        Button menuBtn = menuButton.GetComponent<Button>();
        for (int i = menuBtn.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(menuBtn.onClick, i);

        UnityEventTools.AddVoidPersistentListener(menuBtn.onClick, controller.AbrirBajaPresionEnfermedades);
        EditorUtility.SetDirty(menuBtn);

        clone.SetActive(false);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return "Detalle Baja presión de enfermedades creado (planta desde el piso + contenedor de variedades + mapas).";
    }

    private static Image NewImage(string name, Transform parent, Sprite sprite, float x, float y, float w, float h)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.layer = 5;
        go.transform.SetParent(parent, false);

        Image image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.type = Image.Type.Sliced;
        image.color = Color.white;
        image.raycastTarget = false;
        image.preserveAspect = false;

        Place(image.rectTransform, x, y, w, h);
        return image;
    }

    private static TextMeshProUGUI NewTextIn(string name, Transform parent, TMP_FontAsset font, string value,
        float size, Color color, float offsetX, float offsetY, float w, float h)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.layer = 5;
        go.transform.SetParent(parent, false);

        TextMeshProUGUI text = go.GetComponent<TextMeshProUGUI>();
        text.font = font;
        text.fontSize = size;
        text.color = color;
        text.alignment = TextAlignmentOptions.Top;
        text.text = value;
        text.raycastTarget = false;
        text.overflowMode = TextOverflowModes.Overflow;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.lineSpacing = 6f;

        RectTransform rt = text.rectTransform;
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(offsetX, offsetY);
        rt.localScale = Vector3.one;

        return text;
    }

    private static Image CrearMapa(string name, Transform parent, Sprite sprite, float x, float y, float w, float h)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.layer = 5;
        go.transform.SetParent(parent, false);

        Image image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.type = Image.Type.Simple;
        image.preserveAspect = false;
        image.raycastTarget = false;
        image.color = new Color(1f, 1f, 1f, 0f);

        Place(image.rectTransform, x, y, w, h);
        return image;
    }

    /// <summary>Escala el mapa de la zona con la escala del mapa base y lo alinea arriba-izquierda.</summary>
    private static void AlinearConBase(RectTransform destino, RectTransform baseRect, Sprite sprite)
    {
        float baseWidth = baseRect.sizeDelta.x;
        float baseHeight = baseRect.sizeDelta.y;

        Sprite baseSprite = baseRect.GetComponent<Image>().sprite;
        float escala = Mathf.Min(baseWidth / baseSprite.rect.width, baseHeight / baseSprite.rect.height);

        Vector2 nuevo = new Vector2(sprite.rect.width * escala, sprite.rect.height * escala);

        Vector2 topLeft = new Vector2(
            baseRect.anchoredPosition.x - baseWidth * 0.5f,
            baseRect.anchoredPosition.y + baseHeight * 0.5f);

        destino.sizeDelta = nuevo;
        destino.anchoredPosition = new Vector2(
            topLeft.x + nuevo.x * 0.5f,
            topLeft.y - nuevo.y * 0.5f);
        destino.localScale = Vector3.one;

        EditorUtility.SetDirty(destino);
    }

    private static void Borrar(Transform root, string path)
    {
        Transform t = root.Find(path);
        if (t != null) Object.DestroyImmediate(t.gameObject);
    }

    private static Transform FindDeep(Transform root, string name)
    {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            if (t.name == name) return t;
        return null;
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
