using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Crea el detalle de "Alta radiación" a partir del detalle de Baja temperatura:
/// fondo Temp, medidor de radiación abajo a la derecha y mapa final Zona Caribe.
/// Idempotente: se puede correr varias veces.
/// </summary>
public static class BuildAltaRadiacion
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";
    private const string SourceName = "[Screen] Detalle Baja Temperatura";
    private const string ScreenName = "[Screen] Detalle Alta Radiación";

    private const string Art = "Assets/Art/2D/UI/Holobox/";

    // Medidor de radiacion, esquina inferior derecha de la tarjeta.
    private const float GaugeX = 745f;
    private const float GaugeY = 1225f;
    private const float GaugeW = 240f;
    private const float GaugeH = 131f;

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

        Sprite fondoTemp = EnsureSprite(Art + "Cuadro fondo Temp.png");
        Sprite medidor = EnsureSprite(Art + "medidor radiacion Alta.png");
        Sprite zonaCaribe = EnsureSprite(Art + "zona caribe 1.png");

        Transform anterior = panel.Find(ScreenName);
        if (anterior != null)
            Object.DestroyImmediate(anterior.gameObject);

        GameObject clone = Object.Instantiate(source.gameObject, panel, false);
        clone.name = ScreenName;
        clone.transform.SetSiblingIndex(source.GetSiblingIndex() + 1);

        Transform cloneTransform = clone.transform;

        DetalleClimaTransition handler = clone.GetComponentInChildren<DetalleClimaTransition>(true);
        if (handler == null) throw new System.Exception("El clon no tiene DetalleClimaTransition.");

        // Fondo de sol
        Transform cuadro = cloneTransform.Find("[Panel] Contenido/[Image] Cuadro Cold");
        if (cuadro != null)
        {
            cuadro.name = "[Image] Cuadro Temp";
            cuadro.GetComponent<Image>().sprite = fondoTemp;
        }

        // Medidor de radiacion en la esquina inferior derecha, en lugar del termometro.
        Transform medidorTransform = cloneTransform.Find("[Panel] Contenido/[Image] Termometro");
        if (medidorTransform != null)
        {
            medidorTransform.name = "[Image] Medidor Radiacion";

            Image image = medidorTransform.GetComponent<Image>();
            image.sprite = medidor;
            image.preserveAspect = true;

            RectTransform rect = (RectTransform)medidorTransform;
            Place(rect, GaugeX, GaugeY, GaugeW, GaugeH);

            EditorUtility.SetDirty(image);
            EditorUtility.SetDirty(rect);
        }

        // Mapa final: solo Zona Caribe (mismo lienzo que el mapa base, misma geometria)
        Transform mapa = cloneTransform.Find("[Panel] Contenido/[Panel] Mapa/[Image] Mapa Zona Llanos");
        Transform mapaBase = cloneTransform.Find("[Panel] Contenido/[Panel] Mapa/[Image] Mapa Colombia");

        Transform mapaPanel = cloneTransform.Find("[Panel] Contenido/[Panel] Mapa");
        if (mapaPanel != null)
            mapaPanel.gameObject.SetActive(true);

        if (mapa != null)
        {
            mapa.name = "[Image] Mapa Zona Caribe";
            mapa.GetComponent<Image>().sprite = zonaCaribe;

            if (mapaBase != null)
            {
                RectTransform rect = (RectTransform)mapa;
                RectTransform baseRect = (RectTransform)mapaBase;
                rect.sizeDelta = baseRect.sizeDelta;
                rect.anchoredPosition = baseRect.anchoredPosition;
                rect.localScale = baseRect.localScale;
                EditorUtility.SetDirty(rect);
            }
        }

        // Textos
        Transform titulo = cloneTransform.Find("[Panel] Titulo/[Text] Titulo");
        if (titulo != null)
        {
            titulo.GetComponent<TMP_Text>().text = "ALTA RADIACI\u00d3N:";
            EditorUtility.SetDirty(titulo);
        }

        Transform descripcion = cloneTransform.Find("[Panel] Titulo/[Text] Descripcion");
        if (descripcion != null)
        {
            descripcion.GetComponent<TMP_Text>().text =
                "Mucha luz favorece el llenado del grano:\nTodas las variedades aprovechan la luz";
            EditorUtility.SetDirty(descripcion);
        }

        Transform variedadesPlanta = cloneTransform.Find(
            "[Panel] Contenido/[Panel] Variedades Planta/[Image] Cuadro Variedades/[Text] Variedades");
        if (variedadesPlanta != null)
        {
            variedadesPlanta.GetComponent<TMP_Text>().text = "Todas las variedades\nFedearroz.";
            EditorUtility.SetDirty(variedadesPlanta);
        }

        Transform variedadesBanner = cloneTransform.Find("[Panel] Variedades/[Text] Variedades");
        if (variedadesBanner != null)
        {
            variedadesBanner.GetComponent<TMP_Text>().text = "Caribe seco";
            EditorUtility.SetDirty(variedadesBanner);
        }

        Transform variedadesTitulo = cloneTransform.Find("[Panel] Variedades/[Text] Titulo");
        if (variedadesTitulo != null)
        {
            variedadesTitulo.GetComponent<TMP_Text>().text = "Variedades recomendadas";
            EditorUtility.SetDirty(variedadesTitulo);
        }

        // El medidor no cambia de sprite: se usa el mismo antes y despues del pulso.
        SerializedObject so = new SerializedObject(handler);
        so.FindProperty("termometroFrio").objectReferenceValue = medidor;
        so.FindProperty("termometroCaliente").objectReferenceValue = medidor;
        so.FindProperty("mapaCaribe").objectReferenceValue = mapa != null ? mapa.GetComponent<Image>() : null;
        so.FindProperty("mapaCaribeCentro").objectReferenceValue = null;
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
        controllerObject.FindProperty("detailAltaRadiacion").objectReferenceValue = clone;
        controllerObject.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(controller);

        Transform menu = panel.Find("[Screen] Holobox Target 2");
        Transform menuButton = menu != null ? FindDeep(menu, "[Button] Alta radiacion") : null;
        if (menuButton == null) throw new System.Exception("[Button] Alta radiacion no encontrado.");

        Button menuBtn = menuButton.GetComponent<Button>();
        for (int i = menuBtn.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(menuBtn.onClick, i);

        UnityEventTools.AddVoidPersistentListener(menuBtn.onClick, controller.AbrirAltaRadiacion);
        EditorUtility.SetDirty(menuBtn);

        clone.SetActive(false);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return "Detalle Alta radiación creado (fondo Temp, medidor abajo a la derecha, mapa Zona Caribe) y conectado al menú.";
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
