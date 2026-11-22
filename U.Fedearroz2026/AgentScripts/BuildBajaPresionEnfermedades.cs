using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Crea el detalle de "Baja presión de enfermedades": la planta sube desde el piso y
/// después aparece el banner de variedades recomendadas con la lista completa.
/// Idempotente: se puede correr varias veces.
/// </summary>
public static class BuildBajaPresionEnfermedades
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";
    private const string SourceName = "[Screen] Detalle Alta Presión de Enfermedades";
    private const string ScreenName = "[Screen] Detalle Baja Presión de Enfermedades";

    private const string Art = "Assets/Art/2D/UI/Holobox/";

    private const float PlantX = 280f;
    private const float PlantY = 670f;
    private const float PlantW = 520f;
    private const float PlantH = 520f;

    private const string Variedades =
        "Fedearroz 70, Fedearroz 2000,\n" +
        "Fedearroz Ibis CL, FL Fedearroz Itagua,\n" +
        "Fedearroz 75, Fl Fedearroz Llanero,\n" +
        "Fedearroz Aramus CL..";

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

        Transform anterior = panel.Find(ScreenName);
        if (anterior != null)
            Object.DestroyImmediate(anterior.gameObject);

        GameObject clone = Object.Instantiate(source.gameObject, panel, false);
        clone.name = ScreenName;
        clone.transform.SetSiblingIndex(source.GetSiblingIndex() + 1);

        Transform cloneTransform = clone.transform;

        // Esta pantalla no usa las etapas ni el mapa.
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
        plantaObject.transform.SetAsLastSibling();

        GameObject plantaImagen = new GameObject("[Image] Planta Sana", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        plantaImagen.layer = 5;
        plantaImagen.transform.SetParent(plantaObject.transform, false);

        Image imagen = plantaImagen.GetComponent<Image>();
        imagen.sprite = plantaSprite;
        imagen.type = Image.Type.Simple;
        imagen.preserveAspect = true;
        imagen.raycastTarget = false;

        Place(imagen.rectTransform, PlantX, PlantY, PlantW, PlantH);

        // Banner de variedades recomendadas
        Transform banner = cloneTransform.Find("[Panel] Variedades");
        if (banner == null) throw new System.Exception("[Panel] Variedades no encontrado.");

        Transform textoTitulo = banner.Find("[Text] Titulo");
        if (textoTitulo == null) throw new System.Exception("[Text] Titulo del banner no encontrado.");

        TMP_Text tituloBanner = textoTitulo.GetComponent<TMP_Text>();
        tituloBanner.text = "Variedades recomendadas:";
        tituloBanner.fontSize = 30f;
        Place(tituloBanner.rectTransform, 140f, 1582f, 800f, 40f);
        EditorUtility.SetDirty(tituloBanner);

        Transform textoLista = banner.Find("[Text] Variedades");
        if (textoLista == null) throw new System.Exception("[Text] Variedades del banner no encontrado.");

        TMP_Text listaBanner = textoLista.GetComponent<TMP_Text>();
        listaBanner.text = Variedades;
        listaBanner.fontSize = 24f;
        listaBanner.lineSpacing = 6f;
        listaBanner.alignment = TextAlignmentOptions.Center;
        listaBanner.textWrappingMode = TextWrappingModes.NoWrap;
        Place(listaBanner.rectTransform, 140f, 1626f, 800f, 150f);
        EditorUtility.SetDirty(listaBanner);

        CanvasGroup bannerGroup = banner.GetComponent<CanvasGroup>();
        if (bannerGroup == null)
            bannerGroup = banner.gameObject.AddComponent<CanvasGroup>();

        bannerGroup.alpha = 0f;
        bannerGroup.interactable = false;
        bannerGroup.blocksRaycasts = false;
        EditorUtility.SetDirty(bannerGroup);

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
                "Con baja presi\u00f3n el cultivo se desarrolla sano\nEstas variedades mantienen el rendimiento";
            EditorUtility.SetDirty(descripcion);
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
        so.FindProperty("variedades").objectReferenceValue = bannerGroup;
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

        return "Detalle Baja presión de enfermedades creado (planta desde el piso + banner con la lista de variedades).";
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
