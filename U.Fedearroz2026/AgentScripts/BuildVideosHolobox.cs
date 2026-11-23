using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>
/// Asigna los videos de Assets/Art/Videos Holobox:
/// - intro y videos de calidad (Target 3/4)
/// - videos de detalle de Target 2 como fase visual central
/// </summary>
public static class BuildVideosHolobox
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";
    private const string Videos = "Assets/Art/Videos Holobox/";
    private const string RutaRT = "Assets/Contenido/DetalleVideo.renderTexture";

    public static string Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            throw new System.Exception($"Active scene is '{scene.path}', expected '{ScenePath}'.");

        Transform target2 = Buscar("[Panel] Target 2");
        Transform target3 = Buscar("[Panel] Target 3");
        Transform target4 = Buscar("[Panel] Target 4");

        if (target2 == null || target3 == null || target4 == null)
            throw new System.Exception("Faltan paneles de Target 2/3/4.");

        // ---------- Intro Target 2 ----------
        Transform intro = target2.Find("[Screen] Intro Video Target 2");
        if (intro == null) throw new System.Exception("Sin Intro Video Target 2.");

        Transform rawIntro = intro.Find("[Panel] Contenido/[Image] Cuadro Video/[RawImage] Video");
        if (rawIntro == null) throw new System.Exception("Sin RawImage de video en la intro.");

        VideoPlayer vpIntro = rawIntro.GetComponent<VideoPlayer>();
        if (vpIntro == null) throw new System.Exception("Sin VideoPlayer en la intro.");

        vpIntro.clip = Clip("1. beneficio futuro.mp4");
        vpIntro.isLooping = false;

        Transform cardIntro = rawIntro.parent;
        ConfigurarVentana(cardIntro, rawIntro, true);

        EditorUtility.SetDirty(vpIntro);

        // ---------- Calidad Target 3 / 4 ----------
        SetClips(target3.Find("[Screen] Video Calidad"),
            Clip("3.1.mp4"), Clip("3.2.mp4"), Clip("3.3.mp4"));

        SetClips(target4.Find("[Screen] Video Calidad"),
            Clip("4.1.mp4"), Clip("4.2.mp4"), Clip("4.3.mp4"), null);

        ConfigurarCalidad(target3);
        ConfigurarCalidad(target4);

        // Las RenderTexture deben tener el aspecto del video para no deformarlo.
        AjustarRT("Assets/Contenido/IntroT2.renderTexture", 720, 1280);
        AjustarRT("Assets/Contenido/CalidadT3.renderTexture", 960, 960);
        AjustarRT("Assets/Contenido/CalidadT4.renderTexture", 960, 960);

        // ---------- Videos de detalle Target 2 ----------
        RenderTexture rt = AsegurarRT();

        AddDetail(target2, "[Screen] Detalle Sistema Riego", "2. riego.mp4", rt);
        AddDetail(target2, "[Screen] Detalle Sistema Secano", "2. secano.mp4", rt);
        AddDetail(target2, "[Screen] Detalle Alta Temperatura", "2. Alta temperatura.mp4", rt);
        AddDetail(target2, "[Screen] Detalle Alta Radiación", "2. alta radiacion.mp4", rt);
        AddDetail(target2, "[Screen] Detalle Baja Radiación", "2. baja radiacion.mp4", rt);
        AddDetail(target2, "[Screen] Detalle Alta Presión de Enfermedades", "alta presion enfermedades.mp4", rt);
        AddDetail(target2, "[Screen] Detalle Baja Presión de Enfermedades", "baja presion enfermedades.mp4", rt);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return "Videos asignados: intro, Target 3/4 y 7 detalles de Target 2.";
    }

    private static void SetClips(Transform pantalla, params VideoClip[] clips)
    {
        if (pantalla == null) throw new System.Exception("Sin pantalla de video de calidad.");

        CalidadVideoController control = pantalla.GetComponent<CalidadVideoController>();
        if (control == null) throw new System.Exception("Sin CalidadVideoController.");

        SerializedObject so = new SerializedObject(control);
        SerializedProperty lista = so.FindProperty("clips");
        lista.arraySize = clips.Length;

        for (int i = 0; i < clips.Length; i++)
            lista.GetArrayElementAtIndex(i).objectReferenceValue = clips[i];

        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(control);
    }

    private static void AddDetail(Transform panel, string nombrePantalla, string archivo, RenderTexture rt)
    {
        Transform pantalla = panel.Find(nombrePantalla);
        if (pantalla == null) throw new System.Exception("Sin pantalla: " + nombrePantalla);

        Transform contenido = pantalla.Find("[Panel] Contenido");
        if (contenido == null) throw new System.Exception("Sin [Panel] Contenido en " + nombrePantalla);

        Transform anteriorContenedor = contenido.Find("[Panel] Video Detalle");
        if (anteriorContenedor != null) Object.DestroyImmediate(anteriorContenedor.gameObject);

        Transform anterior = contenido.Find("[RawImage] Video Detalle");
        if (anterior != null) Object.DestroyImmediate(anterior.gameObject);

        Transform tarjeta = contenido.Find("[Image] Cuadro");
        if (tarjeta != null)
        {
            Transform anteriorTarjeta = tarjeta.Find("[RawImage] Video Detalle");
            if (anteriorTarjeta != null) Object.DestroyImmediate(anteriorTarjeta.gameObject);
        }

        // Contenedor con el tamano de la tarjeta central: el AspectRatioFitter toma este tamano,
        // no el de [Panel] Contenido. Queda encima de las plantas y debajo de variedades/mapa.
        GameObject contenedor = new GameObject("[Panel] Video Detalle", typeof(RectTransform));
        contenedor.layer = 5;
        contenedor.transform.SetParent(contenido, false);

        RectTransform rtCont = (RectTransform)contenedor.transform;
        rtCont.anchorMin = new Vector2(0.5f, 0.5f);
        rtCont.anchorMax = new Vector2(0.5f, 0.5f);
        rtCont.pivot = new Vector2(0.5f, 0.5f);
        rtCont.sizeDelta = new Vector2(870f, 880f);
        rtCont.anchoredPosition = new Vector2(0f, 40f);

        Transform variedades = contenido.Find("[Panel] Variedades Planta");
        Transform mapa = contenido.Find("[Panel] Mapa");

        if (variedades != null)
            contenedor.transform.SetSiblingIndex(variedades.GetSiblingIndex());
        else if (mapa != null)
            contenedor.transform.SetSiblingIndex(mapa.GetSiblingIndex());

        // Marco visible encima del video (solo el borde de la tarjeta).
        Transform cuadro = contenido.Find("[Image] Cuadro");
        Image imgCuadro = cuadro != null ? cuadro.GetComponent<Image>() : null;

        if (imgCuadro != null && imgCuadro.sprite != null)
        {
            AgregarMarco(contenido, imgCuadro.sprite, imgCuadro.pixelsPerUnitMultiplier,
                new Vector2(0f, 40f), new Vector2(906f, 923f), false);

            Transform marco = contenido.Find("[Image] Marco Video");
            if (marco != null)
            {
                if (variedades != null)
                    marco.SetSiblingIndex(variedades.GetSiblingIndex());
                else if (mapa != null)
                    marco.SetSiblingIndex(mapa.GetSiblingIndex());
            }
        }

        GameObject go = new GameObject("[RawImage] Video Detalle",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage), typeof(AspectRatioFitter),
            typeof(CanvasGroup), typeof(AudioSource), typeof(VideoPlayer), typeof(DetalleVideo));
        go.layer = 5;
        go.transform.SetParent(contenedor.transform, false);

        RectTransform rtGo = (RectTransform)go.transform;
        rtGo.anchorMin = new Vector2(0.5f, 0.5f);
        rtGo.anchorMax = new Vector2(0.5f, 0.5f);
        rtGo.pivot = new Vector2(0.5f, 0.5f);
        rtGo.sizeDelta = new Vector2(870f, 880f);
        rtGo.anchoredPosition = Vector2.zero;
        rtGo.localScale = Vector3.one;

        RawImage img = go.GetComponent<RawImage>();
        img.texture = rt;
        img.color = Color.white;
        img.raycastTarget = false;

        AspectRatioFitter aspecto = go.GetComponent<AspectRatioFitter>();
        aspecto.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        aspecto.aspectRatio = 1f;

        CanvasGroup grupo = go.GetComponent<CanvasGroup>();
        grupo.alpha = 0f;
        grupo.interactable = false;
        grupo.blocksRaycasts = false;

        AudioSource audio = go.GetComponent<AudioSource>();
        audio.playOnAwake = false;

        VideoPlayer vp = go.GetComponent<VideoPlayer>();
        vp.playOnAwake = false;
        vp.isLooping = true;
        vp.waitForFirstFrame = true;
        vp.skipOnDrop = true;
        vp.renderMode = VideoRenderMode.RenderTexture;
        vp.targetTexture = rt;
        vp.clip = Clip(archivo);
        vp.audioOutputMode = VideoAudioOutputMode.AudioSource;
        vp.controlledAudioTrackCount = 1;
        vp.EnableAudioTrack(0, true);
        vp.SetTargetAudioSource(0, audio);

        // Conectar con la transicion para que lo muestre y lo apague.
        Transform handler = pantalla.Find("[Handler] Transicion Baja Enfermedades");
        if (handler == null) handler = pantalla.Find("[Handler] Transicion Enfermedades");
        if (handler == null) handler = pantalla.Find("[Handler] Transicion Alta Temperatura");
        if (handler == null) handler = pantalla.Find("[Handler] Transicion Baja Temperatura");
        if (handler == null) throw new System.Exception("Sin handler de transicion en " + nombrePantalla);

        DetalleVideo video = go.GetComponent<DetalleVideo>();
        Component transicion = (Component)handler.GetComponent<DetalleBajaEnfermedadesTransition>();
        if (transicion == null) transicion = handler.GetComponent<DetalleEnfermedadesTransition>();
        if (transicion == null) transicion = handler.GetComponent<DetalleClimaTransition>();
        if (transicion == null) throw new System.Exception("Sin transicion compatible en " + nombrePantalla);

        SerializedObject so = new SerializedObject(transicion);
        SerializedProperty campo = so.FindProperty("video");
        if (campo == null) throw new System.Exception("La transicion no tiene campo video.");
        campo.objectReferenceValue = video;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(transicion);

        EditorUtility.SetDirty(img);
        EditorUtility.SetDirty(aspecto);
        EditorUtility.SetDirty(grupo);
        EditorUtility.SetDirty(vp);
        EditorUtility.SetDirty(video);
    }

    private static void ConfigurarCalidad(Transform target)
    {
        Transform pantalla = target.Find("[Screen] Video Calidad");
        if (pantalla == null) throw new System.Exception("Sin pantalla de video de calidad.");

        Transform tarjeta = pantalla.Find("[Panel] Contenido/[Image] Cuadro Video");
        Transform raw = tarjeta != null ? tarjeta.Find("[RawImage] Video") : null;

        if (tarjeta == null || raw == null)
            throw new System.Exception("Sin tarjeta/video en la pantalla de calidad.");

        ConfigurarVentana(tarjeta, raw, false);
    }

    /// <summary>
    /// Mete el video en un contenedor interior (deja ver el borde de la tarjeta)
    /// y agrega un marco visible encima del video.
    /// </summary>
    private static void ConfigurarVentana(Transform tarjeta, Transform raw, bool envelope)
    {
        Image imgTarjeta = tarjeta.GetComponent<Image>();
        Sprite sprite = imgTarjeta != null ? imgTarjeta.sprite : null;
        float ppu = imgTarjeta != null ? imgTarjeta.pixelsPerUnitMultiplier : 1f;

        Transform cont = tarjeta.Find("[Panel] Video");
        if (cont == null)
        {
            GameObject go = new GameObject("[Panel] Video", typeof(RectTransform), typeof(RectMask2D));
            go.layer = 5;
            go.transform.SetParent(tarjeta, false);
            cont = go.transform;
        }
        else if (cont.GetComponent<RectMask2D>() == null)
        {
            cont.gameObject.AddComponent<RectMask2D>();
        }

        RectTransform rtCont = (RectTransform)cont;
        rtCont.anchorMin = Vector2.zero;
        rtCont.anchorMax = Vector2.one;
        rtCont.offsetMin = new Vector2(20f, 20f);
        rtCont.offsetMax = new Vector2(-20f, -20f);
        rtCont.localScale = Vector3.one;

        raw.SetParent(cont, false);

        RectTransform rtRaw = (RectTransform)raw;
        rtRaw.anchorMin = Vector2.zero;
        rtRaw.anchorMax = Vector2.one;
        rtRaw.offsetMin = Vector2.zero;
        rtRaw.offsetMax = Vector2.zero;
        rtRaw.localScale = Vector3.one;

        AspectRatioFitter aspecto = raw.GetComponent<AspectRatioFitter>();
        if (aspecto == null) aspecto = raw.gameObject.AddComponent<AspectRatioFitter>();
        aspecto.aspectMode = envelope
            ? AspectRatioFitter.AspectMode.EnvelopeParent
            : AspectRatioFitter.AspectMode.FitInParent;

        if (sprite != null)
            AgregarMarco(tarjeta, sprite, ppu, Vector2.zero, Vector2.zero, true);

        EditorUtility.SetDirty(rtCont);
        EditorUtility.SetDirty(rtRaw);
        EditorUtility.SetDirty(aspecto);
    }

    private static void AgregarMarco(Transform padre, Sprite sprite, float ppu,
        Vector2 posicion, Vector2 tamano, bool estirar)
    {
        Transform anterior = padre.Find("[Image] Marco Video");
        if (anterior != null) Object.DestroyImmediate(anterior.gameObject);

        GameObject go = new GameObject("[Image] Marco Video",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.layer = 5;
        go.transform.SetParent(padre, false);

        Image img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
        img.fillCenter = false;
        img.color = Color.white;
        img.raycastTarget = false;
        img.pixelsPerUnitMultiplier = ppu;

        RectTransform rt = (RectTransform)go.transform;
        if (estirar)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
        else
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = tamano;
            rt.anchoredPosition = posicion;
        }

        rt.localScale = Vector3.one;
        rt.SetAsLastSibling();
        EditorUtility.SetDirty(img);
        EditorUtility.SetDirty(rt);
    }

    private static void AjustarRT(string ruta, int ancho, int alto)
    {
        RenderTexture rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(ruta);
        if (rt == null) throw new System.Exception("No se encontro RenderTexture: " + ruta);

        if (rt.width == ancho && rt.height == alto)
            return;

        rt.Release();
        rt.width = ancho;
        rt.height = alto;
        rt.Create();
        EditorUtility.SetDirty(rt);
    }

    private static RenderTexture AsegurarRT()
    {
        RenderTexture rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(RutaRT);

        if (rt == null)
        {
            rt = new RenderTexture(960, 960, 0, RenderTextureFormat.ARGB32)
            {
                name = "DetalleVideo",
                antiAliasing = 1,
                useMipMap = false,
                wrapMode = TextureWrapMode.Clamp
            };

            AssetDatabase.CreateAsset(rt, RutaRT);
            AssetDatabase.SaveAssets();
        }

        return rt;
    }

    private static VideoClip Clip(string archivo)
    {
        VideoClip clip = AssetDatabase.LoadAssetAtPath<VideoClip>(Videos + archivo);
        if (clip == null) throw new System.Exception("No se pudo cargar el video: " + archivo);
        return clip;
    }

    private static Transform Buscar(string nombre)
    {
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == nombre) return t;
        return null;
    }
}
