using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 1) Agrega el boton de reinicio al detalle de Alta temperatura.
/// 2) Clona ese detalle como "Baja temperatura" cambiando fondo, termometro y mapa.
/// Idempotente: se puede correr varias veces.
/// </summary>
public static class BuildBajaTemperatura
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";
    private const string AltaName = "[Screen] Detalle Alta Temperatura";
    private const string BajaName = "[Screen] Detalle Baja Temperatura";
    private const string RestartName = "[Button] Reiniciar";

    private const string Art = "Assets/Art/2D/UI/Holobox/";
    private const string Generated = "Assets/Art/2D/UI/Holobox/Generated";
    private const string Fonts = "Assets/ExternalAssets/TextMesh Pro/Resources/Fonts & Materials/";

    private const float BtnX = 630f;
    private const float BtnY = 1796f;
    private const float BtnW = 310f;
    private const float BtnH = 82f;

    private static readonly Color BtnTextColor = new Color32(186, 227, 212, 255);

    public static string Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            throw new System.Exception($"Active scene is '{scene.path}', expected '{ScenePath}'.");

        Transform panel = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "[Panel] Target 2" && t.parent != null && t.parent.name == "Canvas (Holobox)") { panel = t; break; }

        if (panel == null) throw new System.Exception("[Panel] Target 2 no encontrado.");

        Transform alta = panel.Find(AltaName);
        if (alta == null) throw new System.Exception(AltaName + " no encontrado.");

        Transform handlerTransform = alta.Find("[Handler] Transicion Alta Temperatura");
        if (handlerTransform == null) throw new System.Exception("Handler de alta temperatura no encontrado.");

        DetalleClimaTransition altaHandler = handlerTransform.GetComponent<DetalleClimaTransition>();
        if (altaHandler == null) throw new System.Exception("DetalleClimaTransition no encontrado en el detalle de alta.");

        Sprite btnSprite = EnsureSprite(Generated + "/Button1 Opaque.png");
        Sprite cold = EnsureSprite(Art + "Cuadro fondo Cold.png");
        Sprite termoCold = EnsureSprite(Art + "termometroRecurso 2 1 cold.png");
        Sprite zonaLlanos = EnsureSprite(Art + "zona llanos.png");

        TMP_FontAsset bold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Fonts + "Roboto-Bold SDF.asset");
        if (bold == null) throw new System.Exception("Roboto-Bold no encontrado.");

        // --- Boton de reinicio en Alta temperatura ---
        Transform restartAnterior = alta.Find(RestartName);
        if (restartAnterior != null)
            Object.DestroyImmediate(restartAnterior.gameObject);

        EnableRestartButton(alta, altaHandler, btnSprite, bold);

        // --- Clon del detalle ---
        Transform bajaAnterior = panel.Find(BajaName);
        if (bajaAnterior != null)
            Object.DestroyImmediate(bajaAnterior.gameObject);

        GameObject clone = Object.Instantiate(alta.gameObject, panel, false);
        clone.name = BajaName;
        clone.transform.SetSiblingIndex(alta.GetSiblingIndex() + 1);

        Transform cloneTransform = clone.transform;

        Transform cloneHandlerTransform = cloneTransform.Find("[Handler] Transicion Alta Temperatura");
        if (cloneHandlerTransform != null)
            cloneHandlerTransform.name = "[Handler] Transicion Baja Temperatura";

        DetalleClimaTransition cloneHandler = clone.GetComponentInChildren<DetalleClimaTransition>(true);
        if (cloneHandler == null) throw new System.Exception("El clon no tiene DetalleClimaTransition.");

        // Fondo frio
        Transform cuadroCold = cloneTransform.Find("[Panel] Contenido/[Image] Cuadro Warm");
        if (cuadroCold != null)
        {
            cuadroCold.name = "[Image] Cuadro Cold";
            cuadroCold.GetComponent<Image>().sprite = cold;
        }

        // Mapa: base + llanos (sin segunda zona)
        Transform mapaPanel = cloneTransform.Find("[Panel] Contenido/[Panel] Mapa");
        if (mapaPanel != null)
            mapaPanel.gameObject.SetActive(true);

        Transform mapaCaribe = cloneTransform.Find("[Panel] Contenido/[Panel] Mapa/[Image] Mapa Zona Caribe");
        Transform mapaBase = cloneTransform.Find("[Panel] Contenido/[Panel] Mapa/[Image] Mapa Colombia");

        if (mapaCaribe != null)
        {
            mapaCaribe.name = "[Image] Mapa Zona Llanos";
            mapaCaribe.GetComponent<Image>().sprite = zonaLlanos;

            // El mapa de llanos tiene el mismo dibujo pero con lienzo mas ancho (etiqueta),
            // se mantiene la escala del mapa base y se alinea arriba-izquierda.
            if (mapaBase != null)
            {
                RectTransform baseRect = (RectTransform)mapaBase;
                RectTransform llanosRect = (RectTransform)mapaCaribe;

                float baseWidth = baseRect.sizeDelta.x;
                float baseHeight = baseRect.sizeDelta.y;
                float baseSpriteWidth = baseRect.GetComponent<Image>().sprite.rect.width;
                float baseSpriteHeight = baseRect.GetComponent<Image>().sprite.rect.height;

                float escala = Mathf.Min(baseWidth / baseSpriteWidth, baseHeight / baseSpriteHeight);
                Vector2 nuevo = new Vector2(zonaLlanos.rect.width * escala, zonaLlanos.rect.height * escala);

                Vector2 topLeft = new Vector2(
                    baseRect.anchoredPosition.x - baseWidth * 0.5f,
                    baseRect.anchoredPosition.y + baseHeight * 0.5f);

                llanosRect.sizeDelta = nuevo;
                llanosRect.anchoredPosition = new Vector2(
                    topLeft.x + nuevo.x * 0.5f,
                    topLeft.y - nuevo.y * 0.5f);

                EditorUtility.SetDirty(llanosRect);
            }
        }

        Transform mapaCentro = cloneTransform.Find("[Panel] Contenido/[Panel] Mapa/[Image] Mapa Zona Caribe y Centro");
        if (mapaCentro != null)
            Object.DestroyImmediate(mapaCentro.gameObject);

        // Textos
        Transform titulo = cloneTransform.Find("[Panel] Titulo/[Text] Titulo");
        if (titulo != null)
        {
            titulo.GetComponent<TMP_Text>().text = "BAJA TEMPERATURA:";
            EditorUtility.SetDirty(titulo);
        }

        Transform descripcion = cloneTransform.Find("[Panel] Titulo/[Text] Descripcion");
        if (descripcion != null)
        {
            descripcion.GetComponent<TMP_Text>().text =
                "El fr\u00edo alarga el ciclo:\nGen\u00e9tica m\u00e1s vigorosa en crecimiento.";
            EditorUtility.SetDirty(descripcion);
        }

        Transform variedadesPlanta = cloneTransform.Find(
            "[Panel] Contenido/[Panel] Variedades Planta/[Image] Cuadro Variedades/[Text] Variedades");
        if (variedadesPlanta != null)
        {
            variedadesPlanta.GetComponent<TMP_Text>().text = "Fedearroz Ibis CL \u00b7\nFL Fedearroz Itagua";
            EditorUtility.SetDirty(variedadesPlanta);
        }

        Transform variedadesBanner = cloneTransform.Find("[Panel] Variedades/[Text] Variedades");
        if (variedadesBanner != null)
        {
            variedadesBanner.GetComponent<TMP_Text>().text = "Zona Llanos";
            EditorUtility.SetDirty(variedadesBanner);
        }

        Transform variedadesTitulo = cloneTransform.Find("[Panel] Variedades/[Text] Titulo");
        if (variedadesTitulo != null)
        {
            variedadesTitulo.GetComponent<TMP_Text>().text = "Variedades recomendadas";
            EditorUtility.SetDirty(variedadesTitulo);
        }

        // Handler del clon
        SerializedObject so = new SerializedObject(cloneHandler);
        so.FindProperty("termometroCaliente").objectReferenceValue = termoCold;
        so.FindProperty("mapaCaribe").objectReferenceValue = mapaCaribe != null ? mapaCaribe.GetComponent<Image>() : null;
        so.FindProperty("mapaCaribeCentro").objectReferenceValue = null;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(cloneHandler);

        // Boton de reinicio del clon apuntando a su propio handler
        Transform restartClone = cloneTransform.Find(RestartName);
        if (restartClone == null) throw new System.Exception("El clon no tiene boton de reinicio.");

        Button restartButton = restartClone.GetComponent<Button>();
        for (int i = restartButton.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(restartButton.onClick, i);

        UnityEventTools.AddVoidPersistentListener(restartButton.onClick, cloneHandler.ReiniciarTransicion);
        EditorUtility.SetDirty(restartButton);

        // --- Controller y boton del menu ---
        Target2DetailController controller = Object.FindFirstObjectByType<Target2DetailController>(FindObjectsInactive.Include);
        if (controller == null) throw new System.Exception("Target2DetailController no encontrado.");

        SerializedObject controllerObject = new SerializedObject(controller);
        controllerObject.FindProperty("detailBajaTemperatura").objectReferenceValue = clone;
        controllerObject.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(controller);

        Transform menu = panel.Find("[Screen] Holobox Target 2");
        Transform menuButton = menu != null ? FindDeep(menu, "[Button] Baja temperatura") : null;
        if (menuButton == null) throw new System.Exception("[Button] Baja temperatura no encontrado.");

        Button button = menuButton.GetComponent<Button>();
        for (int i = button.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(button.onClick, i);

        UnityEventTools.AddVoidPersistentListener(button.onClick, controller.AbrirBajaTemperatura);
        EditorUtility.SetDirty(button);

        clone.SetActive(false);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return "Detalle Baja temperatura creado, conectado al menu y boton de reinicio en ambos detalles.";
    }

    private static void EnableRestartButton(Transform screen, DetalleClimaTransition handler, Sprite sprite, TMP_FontAsset font)
    {
        GameObject go = new GameObject(RestartName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(CanvasGroup));
        go.layer = 5;
        go.transform.SetParent(screen, false);
        go.transform.SetAsLastSibling();

        RectTransform rect = go.GetComponent<RectTransform>();
        Place(rect, BtnX, BtnY, BtnW, BtnH);

        Image image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.type = Image.Type.Simple;
        image.color = Color.white;
        image.raycastTarget = true;

        Button button = go.GetComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.targetGraphic = image;
        button.interactable = true;

        for (int i = button.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(button.onClick, i);

        UnityEventTools.AddVoidPersistentListener(button.onClick, handler.ReiniciarTransicion);

        CanvasGroup group = go.GetComponent<CanvasGroup>();
        group.alpha = 1f;
        group.interactable = true;
        group.blocksRaycasts = true;

        GameObject labelObject = new GameObject("[Text] Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        labelObject.layer = 5;
        labelObject.transform.SetParent(go.transform, false);

        TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
        label.font = font;
        label.fontSize = 30f;
        label.color = BtnTextColor;
        label.alignment = TextAlignmentOptions.Center;
        label.text = "REINICIAR";
        label.raycastTarget = false;
        label.overflowMode = TextOverflowModes.Overflow;
        label.textWrappingMode = TextWrappingModes.NoWrap;

        RectTransform labelRect = label.rectTransform;
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.pivot = new Vector2(0.5f, 0.5f);
        labelRect.offsetMin = new Vector2(12f, 0f);
        labelRect.offsetMax = new Vector2(-12f, 0f);
        labelRect.anchoredPosition = Vector2.zero;
        labelRect.localScale = Vector3.one;

        EditorUtility.SetDirty(button);
        EditorUtility.SetDirty(image);
        EditorUtility.SetDirty(label);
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
