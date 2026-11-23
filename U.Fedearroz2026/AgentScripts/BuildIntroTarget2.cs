using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>
/// Monta la intro del Target 2: los 4 marcos holográficos hacen la misma órbita que
/// los contenedores del Target 1 y, al terminar, aparece el menú de opciones.
/// Idempotente.
/// </summary>
public static class BuildIntroTarget2
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";
    private const string RaySprite = "Assets/Art/2D/UI/Holobox/Ray light.png";

    private static readonly string[] Marcos =
    {
        "Assets/Art/2D/UI/Holobox/Cuadrícula 2x2 de marcos holográficos Fedearroz 1.png",
        "Assets/Art/2D/UI/Holobox/Cuadrícula 2x2 de marcos holográficos Fedearroz 2.png",
        "Assets/Art/2D/UI/Holobox/Cuadrícula 2x2 de marcos holográficos Fedearroz 3.png",
        "Assets/Art/2D/UI/Holobox/Cuadrícula 2x2 de marcos holográficos Fedearroz 4.png"
    };

    public static string Run()
    {
        Scene escena = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        Transform panelTarget = null;
        foreach (var raiz in escena.GetRootGameObjects())
            foreach (var t in raiz.GetComponentsInChildren<Transform>(true))
                if (t.name == "[Panel] Target 2" && t.parent != null && t.parent.name == "Canvas (Holobox)")
                {
                    panelTarget = t;
                    break;
                }

        if (panelTarget == null) throw new System.Exception("[Panel] Target 2 no encontrado.");

        Transform pantallaMenu = null;
        foreach (Transform hijo in panelTarget)
            if (hijo.name == "[Screen] Holobox Target 2") { pantallaMenu = hijo; break; }

        if (pantallaMenu == null) throw new System.Exception("[Screen] Holobox Target 2 no encontrado.");

        Transform carpetaManagers = null;
        foreach (var raiz in escena.GetRootGameObjects())
            foreach (var t in raiz.GetComponentsInChildren<Transform>(true))
                if (t.name == "[Folder:Managers]") { carpetaManagers = t; break; }

        if (carpetaManagers == null) throw new System.Exception("[Folder:Managers] no encontrado.");

        Sprite raySprite = AssetDatabase.LoadAssetAtPath<Sprite>(RaySprite);
        if (raySprite == null) throw new System.Exception("No se pudo cargar Ray light.png");

        Sprite cuadroSprite = AssetDatabase.LoadAssetAtPath<Sprite>(
            "Assets/Art/2D/UI/Holobox/Generated/Cuadro fondo Opaque.png");
        Sprite haloSprite = AssetDatabase.LoadAssetAtPath<Sprite>(
            "Assets/Art/2D/UI/Holobox/Generated/Halo Beneficio.png");
        Sprite etiquetaSprite = AssetDatabase.LoadAssetAtPath<Sprite>(
            "Assets/Art/2D/UI/Holobox/Generated/Etiqueta Beneficio.png");
        TMP_FontAsset fuente = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
            "Assets/ExternalAssets/TextMesh Pro/Resources/Fonts & Materials/Roboto-Bold SDF.asset");

        if (cuadroSprite == null || haloSprite == null || etiquetaSprite == null)
            throw new System.Exception("Faltan sprites de cuadro/halo/etiqueta.");
        if (fuente == null)
            throw new System.Exception("Falta la fuente Roboto-Bold.");

        // Limpieza (idempotente)
        Transform viejoIntro = panelTarget.Find("[Screen] Intro Target 2");
        if (viejoIntro != null) UnityEngine.Object.DestroyImmediate(viejoIntro.gameObject);

        Transform viejoManager = carpetaManagers.Find("[Manager] Target 2");
        if (viejoManager != null) UnityEngine.Object.DestroyImmediate(viejoManager.gameObject);

        // ---------------- Pantalla de intro ----------------
        GameObject introGo = new GameObject("[Screen] Intro Target 2", typeof(RectTransform));
        introGo.layer = 5;
        introGo.transform.SetParent(panelTarget, false);
        introGo.transform.SetAsFirstSibling();

        RectTransform introRt = (RectTransform)introGo.transform;
        introRt.anchorMin = Vector2.zero;
        introRt.anchorMax = Vector2.one;
        introRt.offsetMin = Vector2.zero;
        introRt.offsetMax = Vector2.zero;
        introRt.anchoredPosition = Vector2.zero;
        introRt.localScale = Vector3.one;

        // Cuadro de fondo
        GameObject cuadroGo = new GameObject("[Image] Cuadro Fondo",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        cuadroGo.layer = 5;
        cuadroGo.transform.SetParent(introGo.transform, false);

        Image cuadroImg = cuadroGo.GetComponent<Image>();
        cuadroImg.sprite = cuadroSprite;
        cuadroImg.type = Image.Type.Sliced;
        cuadroImg.color = Color.white;
        cuadroImg.raycastTarget = false;

        RectTransform cuadroRt = (RectTransform)cuadroGo.transform;
        cuadroRt.anchorMin = new Vector2(0.5f, 0.5f);
        cuadroRt.anchorMax = new Vector2(0.5f, 0.5f);
        cuadroRt.pivot = new Vector2(0.5f, 0.5f);
        cuadroRt.sizeDelta = new Vector2(895f, 1040f);
        cuadroRt.anchoredPosition = new Vector2(0f, -20f);
        cuadroRt.localScale = Vector3.one;

        // Rayo
        GameObject rayoGo = new GameObject("[Image] Rayo Luz",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
        rayoGo.layer = 5;
        rayoGo.transform.SetParent(introGo.transform, false);

        Image rayoImg = rayoGo.GetComponent<Image>();
        rayoImg.sprite = raySprite;
        rayoImg.color = Color.white;
        rayoImg.raycastTarget = false;

        RectTransform rayoRt = (RectTransform)rayoGo.transform;
        rayoRt.anchorMin = new Vector2(0.5f, 0.5f);
        rayoRt.anchorMax = new Vector2(0.5f, 0.5f);
        rayoRt.pivot = new Vector2(0.5f, 0.5f);
        rayoRt.sizeDelta = new Vector2(980f, 1338f);
        rayoRt.anchoredPosition = Vector2.zero;
        rayoRt.localScale = Vector3.one;

        CanvasGroup rayoGrupo = rayoGo.GetComponent<CanvasGroup>();
        rayoGrupo.alpha = 0f;
        rayoGrupo.interactable = false;
        rayoGrupo.blocksRaycasts = false;

        // Halo (círculo blanco)
        GameObject haloGo = new GameObject("[Image] Halo",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        haloGo.layer = 5;
        haloGo.transform.SetParent(introGo.transform, false);

        Image haloImg = haloGo.GetComponent<Image>();
        haloImg.sprite = haloSprite;
        haloImg.color = Color.white;
        haloImg.raycastTarget = false;

        RectTransform haloRt = (RectTransform)haloGo.transform;
        haloRt.anchorMin = new Vector2(0.5f, 0.5f);
        haloRt.anchorMax = new Vector2(0.5f, 0.5f);
        haloRt.pivot = new Vector2(0.5f, 0.5f);
        haloRt.sizeDelta = new Vector2(840f, 840f);
        haloRt.anchoredPosition = new Vector2(0f, 20f);
        haloRt.localScale = Vector3.one;

        // Marcos
        List<RectTransform> objetos = new List<RectTransform>();

        for (int i = 0; i < Marcos.Length; i++)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Marcos[i]);
            if (sprite == null) throw new System.Exception("No se pudo cargar " + Marcos[i]);

            GameObject marco = new GameObject("[Image] Marco " + (i + 1),
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
            marco.layer = 5;
            marco.transform.SetParent(introGo.transform, false);

            Image img = marco.GetComponent<Image>();
            img.sprite = sprite;
            img.color = Color.white;
            img.raycastTarget = false;

            RectTransform rt = (RectTransform)marco.transform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(240f, 238f);
            rt.anchoredPosition = Vector2.zero;
            rt.localScale = Vector3.one;

            CanvasGroup grupo = marco.GetComponent<CanvasGroup>();
            grupo.alpha = 0f;
            grupo.interactable = false;
            grupo.blocksRaycasts = false;

            objetos.Add(rt);
            EditorUtility.SetDirty(img);
        }

        // Etiquetas verdes (aparecen después de la órbita)
        string[] textosEtiquetas =
        {
            "Reserva de diversidad",
            "Nuevas plagas y enfermedades",
            "Más personas que alimentar",
            "Clima cambiante"
        };

        Vector2[] posicionesEtiquetas =
        {
            new Vector2(200f, -440f),
            new Vector2(300f, -160f),
            new Vector2(-300f, -160f),
            new Vector2(-200f, -440f)
        };

        List<CanvasGroup> gruposEtiquetas = new List<CanvasGroup>();

        for (int i = 0; i < textosEtiquetas.Length; i++)
        {
            GameObject etiquetaGo = new GameObject("[Image] Etiqueta " + (i + 1),
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
            etiquetaGo.layer = 5;
            etiquetaGo.transform.SetParent(introGo.transform, false);

            Image etiquetaImg = etiquetaGo.GetComponent<Image>();
            etiquetaImg.sprite = etiquetaSprite;
            etiquetaImg.type = Image.Type.Simple;
            etiquetaImg.color = Color.white;
            etiquetaImg.raycastTarget = false;

            RectTransform etiquetaRt = (RectTransform)etiquetaGo.transform;
            etiquetaRt.anchorMin = new Vector2(0.5f, 0.5f);
            etiquetaRt.anchorMax = new Vector2(0.5f, 0.5f);
            etiquetaRt.pivot = new Vector2(0.5f, 0.5f);
            etiquetaRt.sizeDelta = new Vector2(360f, 62f);
            etiquetaRt.anchoredPosition = posicionesEtiquetas[i];
            etiquetaRt.localScale = Vector3.one;

            GameObject textoGo = new GameObject("[Text] Label",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            textoGo.layer = 5;
            textoGo.transform.SetParent(etiquetaGo.transform, false);

            TextMeshProUGUI texto = textoGo.GetComponent<TextMeshProUGUI>();
            texto.font = fuente;
            texto.fontSize = 22f;
            texto.enableAutoSizing = true;
            texto.fontSizeMin = 14f;
            texto.fontSizeMax = 22f;
            texto.color = new Color(0.031f, 0.078f, 0.031f, 1f);
            texto.alignment = TextAlignmentOptions.Center;
            texto.text = textosEtiquetas[i];
            texto.raycastTarget = false;
            texto.overflowMode = TextOverflowModes.Overflow;
            texto.textWrappingMode = TextWrappingModes.NoWrap;

            RectTransform textoRt = texto.rectTransform;
            textoRt.anchorMin = Vector2.zero;
            textoRt.anchorMax = Vector2.one;
            textoRt.offsetMin = new Vector2(16f, 0f);
            textoRt.offsetMax = new Vector2(-16f, 0f);
            textoRt.anchoredPosition = Vector2.zero;

            CanvasGroup grupoEtiqueta = etiquetaGo.GetComponent<CanvasGroup>();
            grupoEtiqueta.alpha = 0f;
            grupoEtiqueta.interactable = false;
            grupoEtiqueta.blocksRaycasts = false;

            gruposEtiquetas.Add(grupoEtiqueta);
            EditorUtility.SetDirty(etiquetaImg);
            EditorUtility.SetDirty(texto);
        }

        IntroTarget2Labels animadorEtiquetas = introGo.AddComponent<IntroTarget2Labels>();
        SerializedObject soEtiquetas = new SerializedObject(animadorEtiquetas);
        SerializedProperty listaEtiquetas = soEtiquetas.FindProperty("etiquetas");
        listaEtiquetas.arraySize = gruposEtiquetas.Count;
        for (int i = 0; i < gruposEtiquetas.Count; i++)
            listaEtiquetas.GetArrayElementAtIndex(i).objectReferenceValue = gruposEtiquetas[i];

        soEtiquetas.FindProperty("retardo").floatValue = 5.8f;
        soEtiquetas.FindProperty("duracionFade").floatValue = 0.35f;
        soEtiquetas.FindProperty("separacion").floatValue = 0.2f;
        soEtiquetas.FindProperty("tiempoVisible").floatValue = 8.5f;
        soEtiquetas.FindProperty("menuOcultar").objectReferenceValue = pantallaMenu.gameObject;
        soEtiquetas.ApplyModifiedPropertiesWithoutUndo();

        EditorUtility.SetDirty(animadorEtiquetas);

        introGo.SetActive(false);

        // ---------------- Pantalla de video (al terminar la intro) ----------------
        Transform viejoVideo = panelTarget.Find("[Screen] Intro Video Target 2");
        if (viejoVideo != null) UnityEngine.Object.DestroyImmediate(viejoVideo.gameObject);

        GameObject videoPantalla = CrearPantallaVideo(panelTarget, pantallaMenu, cuadroSprite,
            AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/2D/UI/Holobox/Generated/Boton Beneficio.png"), fuente);

        // ---------------- Manager ----------------
        GameObject managerGo = new GameObject("[Manager] Target 2", typeof(ManagerTargetTwo));
        managerGo.transform.SetParent(carpetaManagers, false);

        ManagerTargetTwo manager = managerGo.GetComponent<ManagerTargetTwo>();

        SerializedObject so = new SerializedObject(manager);
        so.FindProperty("panel").objectReferenceValue = panelTarget.gameObject;
        so.FindProperty("pantallaBase").objectReferenceValue = introGo;
        so.FindProperty("pantallaFinal").objectReferenceValue = videoPantalla;
        so.FindProperty("rayoLuz").objectReferenceValue = rayoGrupo;

        SerializedProperty lista = so.FindProperty("objetos");
        lista.arraySize = objetos.Count;
        for (int i = 0; i < objetos.Count; i++)
            lista.GetArrayElementAtIndex(i).objectReferenceValue = objetos[i];

        so.FindProperty("centroOrbita").vector2Value = Vector2.zero;
        so.FindProperty("zInicial").floatValue = 1200f;
        so.FindProperty("zFinal").floatValue = 0f;
        so.FindProperty("radio").floatValue = 240f;
        so.FindProperty("vueltas").floatValue = 1f;
        so.FindProperty("duracion").floatValue = 4f;
        so.FindProperty("anguloInicial").floatValue = 0f;
        so.FindProperty("horario").boolValue = true;
        so.FindProperty("ease").enumValueIndex = 19;
        so.FindProperty("inicioAcomodo").floatValue = 0.55f;
        so.FindProperty("duracionFadeIn").floatValue = 0.5f;
        so.FindProperty("duracionFadeOut").floatValue = 0.5f;
        so.FindProperty("duracionRetroceso").floatValue = 3f;
        so.FindProperty("tiempoEsperaVisualizacion").floatValue = 10f;
        so.FindProperty("indiceFadeInContenedor").intValue = 1;
        so.FindProperty("indiceFadeOutContenedor").intValue = 0;
        so.FindProperty("alphaInicialContenedor").floatValue = 1f;

        so.FindProperty("rayoFadeIn").floatValue = 0.45f;
        so.FindProperty("rayoEspera").floatValue = 0.5f;
        so.FindProperty("rayoEscalaInicial").floatValue = 0.85f;
        so.FindProperty("rayoEscalaFinal").floatValue = 1.05f;
        so.FindProperty("rayoEase").enumValueIndex = 6;

        SerializedProperty posiciones = so.FindProperty("posicionesFinales");
        posiciones.arraySize = 4;
        posiciones.GetArrayElementAtIndex(0).vector2Value = new Vector2(200f, -280f);
        posiciones.GetArrayElementAtIndex(1).vector2Value = new Vector2(300f, 0f);
        posiciones.GetArrayElementAtIndex(2).vector2Value = new Vector2(-300f, 0f);
        posiciones.GetArrayElementAtIndex(3).vector2Value = new Vector2(-200f, -280f);

        so.ApplyModifiedPropertiesWithoutUndo();

        EditorUtility.SetDirty(manager);
        EditorUtility.SetDirty(rayoImg);
        EditorUtility.SetDirty(rayoGrupo);

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        AssetDatabase.SaveAssets();

        return "Intro Target 2 creada: rayo + 4 marcos + ManagerTargetTwo (mismos tiempos que Target 1)";
    }

    // =====================================================================
    // Pantalla de video de salida (misma que los videos de Target 4)
    // =====================================================================

    private static GameObject CrearPantallaVideo(
        Transform panelTarget, Transform menu, Sprite cuadroSprite, Sprite botonSprite, TMP_FontAsset fuente)
    {
        string rutaRt = "Assets/Contenido/IntroT2.renderTexture";
        RenderTexture rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(rutaRt);

        if (rt == null)
        {
            rt = new RenderTexture(1920, 1080, 0, RenderTextureFormat.ARGB32)
            {
                name = "IntroT2",
                antiAliasing = 1,
                useMipMap = false,
                wrapMode = TextureWrapMode.Clamp
            };

            AssetDatabase.CreateAsset(rt, rutaRt);
            AssetDatabase.SaveAssets();
        }

        GameObject screen = new GameObject("[Screen] Intro Video Target 2",
            typeof(RectTransform), typeof(IntroTarget2Video));
        screen.layer = 5;
        screen.transform.SetParent(panelTarget, false);
        Stretch((RectTransform)screen.transform);

        GameObject contenido = new GameObject("[Panel] Contenido",
            typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
        contenido.layer = 5;
        contenido.transform.SetParent(screen.transform, false);
        Stretch((RectTransform)contenido.transform);

        CanvasGroup grupo = contenido.GetComponent<CanvasGroup>();
        grupo.alpha = 0f;
        grupo.interactable = true;
        grupo.blocksRaycasts = true;

        Image fondo = contenido.GetComponent<Image>();
        fondo.color = new Color(0.02f, 0.07f, 0.045f, 1f);
        fondo.raycastTarget = true;

        // Tarjeta del título
        GameObject cuadroTituloGo = new GameObject("[Image] Cuadro Titulo",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        cuadroTituloGo.layer = 5;
        cuadroTituloGo.transform.SetParent(contenido.transform, false);

        Image cuadroTitulo = cuadroTituloGo.GetComponent<Image>();
        cuadroTitulo.sprite = cuadroSprite;
        cuadroTitulo.type = Image.Type.Sliced;
        cuadroTitulo.color = Color.white;
        cuadroTitulo.raycastTarget = false;
        PlaceCentrada((RectTransform)cuadroTituloGo.transform, 1f, 642f, 844f, 228f);

        GameObject tituloGo = new GameObject("[Text] Titulo",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        tituloGo.layer = 5;
        tituloGo.transform.SetParent(cuadroTituloGo.transform, false);

        TextMeshProUGUI titulo = tituloGo.GetComponent<TextMeshProUGUI>();
        titulo.font = fuente;
        titulo.fontSize = 48f;
        titulo.color = new Color32(240, 248, 244, 255);
        titulo.alignment = TextAlignmentOptions.Center;
        titulo.text = "Bienvenido";
        titulo.raycastTarget = false;
        titulo.textWrappingMode = TextWrappingModes.NoWrap;
        PlaceCentrada(titulo.rectTransform, -9f, 55f, 800f, 70f);

        // Tarjeta del video
        GameObject cuadroVideoGo = new GameObject("[Image] Cuadro Video",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        cuadroVideoGo.layer = 5;
        cuadroVideoGo.transform.SetParent(contenido.transform, false);

        Image cuadroVideo = cuadroVideoGo.GetComponent<Image>();
        cuadroVideo.sprite = cuadroSprite;
        cuadroVideo.type = Image.Type.Sliced;
        cuadroVideo.color = Color.white;
        cuadroVideo.raycastTarget = false;
        PlaceCentrada((RectTransform)cuadroVideoGo.transform, 1f, 23f, 895f, 935f);

        GameObject videoGo = new GameObject("[RawImage] Video",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage), typeof(AspectRatioFitter),
            typeof(AudioSource), typeof(VideoPlayer));
        videoGo.layer = 5;
        videoGo.transform.SetParent(cuadroVideoGo.transform, false);
        PlaceCentrada((RectTransform)videoGo.transform, 0f, 0f, 825f, 464f);

        RawImage raw = videoGo.GetComponent<RawImage>();
        raw.texture = rt;
        raw.color = Color.white;
        raw.raycastTarget = false;

        AspectRatioFitter aspecto = videoGo.GetComponent<AspectRatioFitter>();
        aspecto.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        aspecto.aspectRatio = 16f / 9f;

        AudioSource audio = videoGo.GetComponent<AudioSource>();
        audio.playOnAwake = false;

        VideoPlayer video = videoGo.GetComponent<VideoPlayer>();
        video.playOnAwake = false;
        video.isLooping = false;
        video.waitForFirstFrame = true;
        video.skipOnDrop = true;
        video.renderMode = VideoRenderMode.RenderTexture;
        video.targetTexture = rt;
        video.audioOutputMode = VideoAudioOutputMode.AudioSource;
        video.controlledAudioTrackCount = 1;
        video.EnableAudioTrack(0, true);
        video.SetTargetAudioSource(0, audio);
        video.clip = AssetDatabase.LoadAssetAtPath<VideoClip>("Assets/Art/espigas.mp4");

        // Volver
        GameObject volverGo = new GameObject("[Button] Volver",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        volverGo.layer = 5;
        volverGo.transform.SetParent(contenido.transform, false);
        PlaceCentrada((RectTransform)volverGo.transform, 245f, -877f, 310f, 82f);

        Image volverImg = volverGo.GetComponent<Image>();
        volverImg.sprite = botonSprite;
        volverImg.type = Image.Type.Sliced;
        volverImg.color = new Color(0.235f, 0.624f, 0.745f, 0.24f);
        volverImg.raycastTarget = true;

        Button volver = volverGo.GetComponent<Button>();
        volver.transition = Selectable.Transition.None;
        volver.targetGraphic = volverImg;

        GameObject labelGo = new GameObject("[Text] Label",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        labelGo.layer = 5;
        labelGo.transform.SetParent(volverGo.transform, false);

        TextMeshProUGUI label = labelGo.GetComponent<TextMeshProUGUI>();
        label.font = fuente;
        label.fontSize = 30f;
        label.color = new Color32(186, 227, 212, 255);
        label.alignment = TextAlignmentOptions.Center;
        label.text = "VOLVER";
        label.raycastTarget = false;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        Stretch(label.rectTransform);

        IntroTarget2Video control = screen.GetComponent<IntroTarget2Video>();

        SerializedObject so = new SerializedObject(control);
        so.FindProperty("menu").objectReferenceValue = menu.gameObject;
        so.FindProperty("contenido").objectReferenceValue = contenido;
        so.FindProperty("grupoPantalla").objectReferenceValue = grupo;
        so.FindProperty("titulo").objectReferenceValue = titulo;
        so.FindProperty("tituloTexto").stringValue = "Bienvenido";
        so.FindProperty("videoPlayer").objectReferenceValue = video;
        so.ApplyModifiedPropertiesWithoutUndo();

        UnityEditor.Events.UnityEventTools.AddVoidPersistentListener(volver.onClick, control.MostrarMenu);

        screen.transform.SetAsLastSibling();
        screen.SetActive(false);

        EditorUtility.SetDirty(fondo);
        EditorUtility.SetDirty(cuadroTitulo);
        EditorUtility.SetDirty(titulo);
        EditorUtility.SetDirty(cuadroVideo);
        EditorUtility.SetDirty(raw);
        EditorUtility.SetDirty(video);
        EditorUtility.SetDirty(volver);
        EditorUtility.SetDirty(control);

        return screen;
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.localScale = Vector3.one;
    }

    private static void PlaceCentrada(RectTransform rt, float x, float y, float ancho, float alto)
    {
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(ancho, alto);
        rt.anchoredPosition = new Vector2(x, y);
        rt.localScale = Vector3.one;
    }
}
