using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Crea el detalle de "Alta presión de enfermedades": una sola imagen de fondo,
/// plantas gemelas que suben desde el piso y se funden entre etapas.
/// Idempotente: se puede correr varias veces.
/// </summary>
public static class BuildAltaPresionEnfermedades
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";
    private const string SourceName = "[Screen] Detalle Alta Temperatura";
    private const string ScreenName = "[Screen] Detalle Alta Presión de Enfermedades";

    private const string Art = "Assets/Art/2D/UI/Holobox/";
    private const string Folder = "PresentacionEnfermedades/";

    private const float PlantX = 150f;
    private const float PlantY = 680f;
    private const float PlantW = 780f;
    private const float PlantH = 520f;

    private static readonly string[] Etapas =
    {
        "Plantas de arroz hologr\u00e1ficas gemelas-1 1.png",
        "Plantas de arroz hologr\u00e1ficas gemelas-1 2.png",
        "Plantas de arroz hologr\u00e1ficas gemelas-1 3.png"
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

        Transform source = panel.Find(SourceName);
        if (source == null) throw new System.Exception(SourceName + " no encontrado.");

        List<Sprite> sprites = new List<Sprite>();
        foreach (string etapa in Etapas)
            sprites.Add(EnsureSprite(Art + Folder + etapa));

        Sprite mapaColombia = EnsureSprite(Art + "Map Colombia.png");
        Sprite mapaCaribe = EnsureSprite(Art + "zona caribe 1.png");
        Sprite mapaLlanos = EnsureSprite(Art + "zona caribe y zona llanos.png");

        Transform anterior = panel.Find(ScreenName);
        if (anterior != null)
            Object.DestroyImmediate(anterior.gameObject);

        GameObject clone = Object.Instantiate(source.gameObject, panel, false);
        clone.name = ScreenName;
        clone.transform.SetSiblingIndex(source.GetSiblingIndex() + 1);

        Transform cloneTransform = clone.transform;

        // La pantalla de enfermedades usa solo la tarjeta base.
        Borrar(cloneTransform, "[Panel] Contenido/[Image] Cuadro Warm");
        Borrar(cloneTransform, "[Panel] Contenido/[Image] Planta sana");
        Borrar(cloneTransform, "[Panel] Contenido/[Image] Planta estres");
        Borrar(cloneTransform, "[Panel] Contenido/[Image] Termometro");
        Borrar(cloneTransform, "[Panel] Contenido/[Panel] Variedades Planta");
        Borrar(cloneTransform, "[Panel] Contenido/[Panel] Mapa");
        Borrar(cloneTransform, "[Handler] Transicion Alta Temperatura");

        Transform contenido = cloneTransform.Find("[Panel] Contenido");
        if (contenido == null) throw new System.Exception("[Panel] Contenido no encontrado.");

        // Etapas de las plantas gemelas
        Transform plantasAnterior = contenido.Find("[Panel] Plantas");
        if (plantasAnterior != null)
            Object.DestroyImmediate(plantasAnterior.gameObject);

        GameObject plantasObject = new GameObject("[Panel] Plantas", typeof(RectTransform));
        plantasObject.layer = 5;
        plantasObject.transform.SetParent(contenido, false);
        Stretch(plantasObject.GetComponent<RectTransform>());
        plantasObject.transform.SetAsLastSibling();

        List<Image> etapas = new List<Image>();

        for (int i = 0; i < sprites.Count; i++)
        {
            GameObject go = new GameObject("[Image] Etapa " + (i + 1), typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.layer = 5;
            go.transform.SetParent(plantasObject.transform, false);

            Image image = go.GetComponent<Image>();
            image.sprite = sprites[i];
            image.type = Image.Type.Simple;
            image.preserveAspect = true;
            image.raycastTarget = false;
            image.color = new Color(1f, 1f, 1f, 0f);

            Place(image.rectTransform, PlantX, PlantY, PlantW, PlantH);
            etapas.Add(image);
        }

        // Mapa por zonas (fase 2)
        Transform mapaAnterior = contenido.Find("[Panel] Mapa");
        if (mapaAnterior != null)
            Object.DestroyImmediate(mapaAnterior.gameObject);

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
        Image imagenLlanos = CrearMapa("[Image] Mapa Zona Caribe y Llanos", mapaObject.transform, mapaLlanos, mapaX, mapaY, mapaW, mapaH);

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

        // Textos
        Transform titulo = cloneTransform.Find("[Panel] Titulo/[Text] Titulo");
        if (titulo != null)
        {
            TMP_Text textoTitulo = titulo.GetComponent<TMP_Text>();
            textoTitulo.text = "ALTA PRESI\u00d3N DE ENFERMEDADES:";
            textoTitulo.fontSize = 42f;
            EditorUtility.SetDirty(titulo);
        }

        Transform descripcion = cloneTransform.Find("[Panel] Titulo/[Text] Descripcion");
        if (descripcion != null)
        {
            descripcion.GetComponent<TMP_Text>().text =
                "Las enfermedades ponen a prueba la planta\nLas variedades tolerantes protegen el grano";
            EditorUtility.SetDirty(descripcion);
        }

        // Handler
        GameObject handlerObject = new GameObject("[Handler] Transicion Enfermedades", typeof(RectTransform));
        handlerObject.layer = 5;
        handlerObject.transform.SetParent(cloneTransform, false);
        handlerObject.transform.SetSiblingIndex(0);
        Stretch(handlerObject.GetComponent<RectTransform>());

        DetalleEnfermedadesTransition handler = handlerObject.AddComponent<DetalleEnfermedadesTransition>();

        SerializedObject so = new SerializedObject(handler);
        SerializedProperty lista = so.FindProperty("etapas");
        lista.arraySize = etapas.Count;

        for (int i = 0; i < etapas.Count; i++)
            lista.GetArrayElementAtIndex(i).objectReferenceValue = etapas[i];

        so.FindProperty("halo").objectReferenceValue = haloTransform.GetComponent<Graphic>();
        so.FindProperty("radar").objectReferenceValue = radarGroup;
        so.FindProperty("radarFondo").objectReferenceValue = radarFondoGroup;
        so.FindProperty("mapaBase").objectReferenceValue = imagenBase;
        so.FindProperty("mapaCaribe").objectReferenceValue = imagenCaribe;
        so.FindProperty("mapaLlanos").objectReferenceValue = imagenLlanos;

        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(handler);

        // Boton de reinicio del clon -> handler nuevo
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
        controllerObject.FindProperty("detailAltaPresionEnfermedades").objectReferenceValue = clone;
        controllerObject.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(controller);

        Transform menu = panel.Find("[Screen] Holobox Target 2");
        Transform menuButton = menu != null ? FindDeep(menu, "[Button] Alta presion enfermedades") : null;
        if (menuButton == null) throw new System.Exception("[Button] Alta presion enfermedades no encontrado.");

        Button menuBtn = menuButton.GetComponent<Button>();
        for (int i = menuBtn.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(menuBtn.onClick, i);

        UnityEventTools.AddVoidPersistentListener(menuBtn.onClick, controller.AbrirAltaPresionEnfermedades);
        EditorUtility.SetDirty(menuBtn);

        clone.SetActive(false);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return "Detalle Alta presión de enfermedades creado (subida desde el piso + fundido entre etapas).";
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

    private static Sprite EnsureSprite(string path)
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
