using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Crea el detalle de "Baja radiación" a partir del de Alta radiación:
/// fondo Nite, medidor de radiación bajo, mapa Zona Caribe y luego Caribe + Llanos.
/// Idempotente: se puede correr varias veces.
/// </summary>
public static class BuildBajaRadiacion
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";
    private const string SourceName = "[Screen] Detalle Alta Radiación";
    private const string ScreenName = "[Screen] Detalle Baja Radiación";

    private const string Art = "Assets/Art/2D/UI/Holobox/";
    private const string MedidorBaja = "medidor radiaci\u00f3nRecurso Baja.png";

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

        Sprite fondoNite = EnsureSprite(Art + "Cuadro fondo Nite.png");
        Sprite medidor = EnsureSprite(Art + MedidorBaja);
        Sprite zonaCaribe = EnsureSprite(Art + "zona caribe 1.png");
        Sprite zonaCaribeLlanos = EnsureSprite(Art + "zona caribe y zona llanos.png");

        Transform anterior = panel.Find(ScreenName);
        if (anterior != null)
            Object.DestroyImmediate(anterior.gameObject);

        GameObject clone = Object.Instantiate(source.gameObject, panel, false);
        clone.name = ScreenName;
        clone.transform.SetSiblingIndex(source.GetSiblingIndex() + 1);

        Transform cloneTransform = clone.transform;

        DetalleClimaTransition handler = clone.GetComponentInChildren<DetalleClimaTransition>(true);
        if (handler == null) throw new System.Exception("El clon no tiene DetalleClimaTransition.");

        // Fondo nocturno
        Transform cuadro = cloneTransform.Find("[Panel] Contenido/[Image] Cuadro Temp");
        if (cuadro != null)
        {
            cuadro.name = "[Image] Cuadro Nite";
            cuadro.GetComponent<Image>().sprite = fondoNite;
        }

        Transform mapaPanel = cloneTransform.Find("[Panel] Contenido/[Panel] Mapa");
        if (mapaPanel != null)
            mapaPanel.gameObject.SetActive(true);

        // Medidor de radiacion baja (misma posicion y tamano)
        Transform medidorTransform = cloneTransform.Find("[Panel] Contenido/[Image] Medidor Radiacion");
        if (medidorTransform != null)
        {
            Image image = medidorTransform.GetComponent<Image>();
            image.sprite = medidor;
            EditorUtility.SetDirty(image);
        }

        // Mapa base y primera zona
        Transform mapaBase = cloneTransform.Find("[Panel] Contenido/[Panel] Mapa/[Image] Mapa Colombia");
        Transform mapaZonaCaribe = cloneTransform.Find("[Panel] Contenido/[Panel] Mapa/[Image] Mapa Zona Caribe");

        if (mapaBase == null) throw new System.Exception("Mapa base no encontrado.");
        if (mapaZonaCaribe == null) throw new System.Exception("Mapa Zona Caribe no encontrado.");

        mapaZonaCaribe.GetComponent<Image>().sprite = zonaCaribe;

        RectTransform baseRect = (RectTransform)mapaBase;
        RectTransform caribeRect = (RectTransform)mapaZonaCaribe;
        caribeRect.sizeDelta = baseRect.sizeDelta;
        caribeRect.anchoredPosition = baseRect.anchoredPosition;
        caribeRect.localScale = baseRect.localScale;

        // Segunda zona: Caribe + Llanos (lienzo mas ancho por la etiqueta)
        Transform anteriorSegunda = cloneTransform.Find("[Panel] Contenido/[Panel] Mapa/[Image] Mapa Zona Caribe y Llanos");
        if (anteriorSegunda != null)
            Object.DestroyImmediate(anteriorSegunda.gameObject);

        GameObject segundaObject = new GameObject("[Image] Mapa Zona Caribe y Llanos",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        segundaObject.layer = 5;
        segundaObject.transform.SetParent(mapaBase.parent, false);
        segundaObject.transform.SetAsLastSibling();

        Image segunda = segundaObject.GetComponent<Image>();
        segunda.sprite = zonaCaribeLlanos;
        segunda.type = Image.Type.Simple;
        segunda.preserveAspect = false;
        segunda.raycastTarget = false;
        segunda.color = new Color(1f, 1f, 1f, 0f);

        AlinearConBase(segunda.rectTransform, baseRect, zonaCaribeLlanos);

        // Textos
        Transform titulo = cloneTransform.Find("[Panel] Titulo/[Text] Titulo");
        if (titulo != null)
        {
            titulo.GetComponent<TMP_Text>().text = "BAJA RADIACI\u00d3N:";
            EditorUtility.SetDirty(titulo);
        }

        Transform descripcion = cloneTransform.Find("[Panel] Titulo/[Text] Descripcion");
        if (descripcion != null)
        {
            descripcion.GetComponent<TMP_Text>().text =
                "Poca luz afecta el rendimiento:\n" +
                "Gen\u00e9tica que mantiene el rendimiento con poca luz.";
            EditorUtility.SetDirty(descripcion);
        }

        Transform variedadesPlanta = cloneTransform.Find(
            "[Panel] Contenido/[Panel] Variedades Planta/[Image] Cuadro Variedades/[Text] Variedades");
        if (variedadesPlanta != null)
        {
            TMP_Text textoVariedades = variedadesPlanta.GetComponent<TMP_Text>();
            textoVariedades.text =
                "Fedearroz 70 \u00b7 Fedearroz 2000\n" +
                "Fedearroz Ibis CL \u00b7\n" +
                "FL Fedearroz Itagua";
            textoVariedades.fontSize = 20f;
            textoVariedades.enableAutoSizing = false;
            textoVariedades.textWrappingMode = TextWrappingModes.NoWrap;
            textoVariedades.overflowMode = TextOverflowModes.Overflow;
            EditorUtility.SetDirty(textoVariedades);
        }

        Transform variedadesBanner = cloneTransform.Find("[Panel] Variedades/[Text] Variedades");
        if (variedadesBanner != null)
        {
            variedadesBanner.GetComponent<TMP_Text>().text = "Caribe h\u00famedo y Llanos";
            EditorUtility.SetDirty(variedadesBanner);
        }

        Transform variedadesTitulo = cloneTransform.Find("[Panel] Variedades/[Text] Titulo");
        if (variedadesTitulo != null)
        {
            variedadesTitulo.GetComponent<TMP_Text>().text = "Variedades recomendadas";
            EditorUtility.SetDirty(variedadesTitulo);
        }

        // Handler
        SerializedObject so = new SerializedObject(handler);
        so.FindProperty("termometroFrio").objectReferenceValue = medidor;
        so.FindProperty("termometroCaliente").objectReferenceValue = medidor;
        so.FindProperty("mapaCaribe").objectReferenceValue = caribeRect.GetComponent<Image>();
        so.FindProperty("mapaCaribeCentro").objectReferenceValue = segunda;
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
        controllerObject.FindProperty("detailBajaRadiacion").objectReferenceValue = clone;
        controllerObject.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(controller);

        Transform menu = panel.Find("[Screen] Holobox Target 2");
        Transform menuButton = menu != null ? FindDeep(menu, "[Button] Baja radiacion") : null;
        if (menuButton == null) throw new System.Exception("[Button] Baja radiacion no encontrado.");

        Button menuBtn = menuButton.GetComponent<Button>();
        for (int i = menuBtn.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(menuBtn.onClick, i);

        UnityEventTools.AddVoidPersistentListener(menuBtn.onClick, controller.AbrirBajaRadiacion);
        EditorUtility.SetDirty(menuBtn);

        clone.SetActive(false);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return "Detalle Baja radiación creado (fondo Nite, medidor bajo, Zona Caribe y Caribe + Llanos).";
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
}
