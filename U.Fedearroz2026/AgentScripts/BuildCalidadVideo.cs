using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>
/// Crea la pantalla de video de Target 3 y Target 4 y enlaza sus botones de calidad:
/// transición a negro → reproduce el clip del botón → vuelve al menú (o con VOLVER).
/// Idempotente.
/// </summary>
public static class BuildCalidadVideo
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";
    private const string Generated = "Assets/Art/2D/UI/Holobox/Generated";
    private const string Fonts = "Assets/ExternalAssets/TextMesh Pro/Resources/Fonts & Materials/";
    private const string Contenido = "Assets/Contenido";
    private const string VideoPlaceholder = "Assets/Art/espigas.mp4";

    private static readonly Color TextoPrincipal = new Color32(240, 248, 244, 255);
    private static readonly Color TextoSecundario = new Color32(186, 227, 212, 200);
    private static readonly Color TinteBoton = new Color(0.235f, 0.624f, 0.745f, 0.24f);

    private sealed class Config
    {
        public int Target;
        public string Pantalla;
        public string[] Titulos;
        public string RenderTexture;
    }

    public static string Run()
    {
        Scene escena = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        Sprite botonSprite = CargarSprite(Generated + "/Boton Beneficio.png");
        Sprite spriteCuadro = CargarSprite(Generated + "/Cuadro fondo Opaque.png");
        TMP_FontAsset bold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Fonts + "Roboto-Bold SDF.asset");
        TMP_FontAsset regular = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Fonts + "Roboto-Medium SDF.asset");
        VideoClip placeholder = AssetDatabase.LoadAssetAtPath<VideoClip>(VideoPlaceholder);

        if (bold == null) throw new Exception("Roboto-Bold SDF no encontrado.");
        if (regular == null) regular = bold;

        var configs = new List<Config>
        {
            new Config
            {
                Target = 3,
                Pantalla = "Assets/Level/Scenes/Holobox.unity",
                Titulos = new[] { "Calidad industrial", "Calidad de cocción", "Nutrición" },
                RenderTexture = Contenido + "/CalidadT3.renderTexture"
            },
            new Config
            {
                Target = 4,
                Pantalla = "Assets/Level/Scenes/Holobox.unity",
                Titulos = new[] { "Calidad genética", "Calidad sanitaria", "Calidad fisiológica", "Calidad física" },
                RenderTexture = Contenido + "/CalidadT4.renderTexture"
            }
        };

        string log = string.Empty;

        foreach (Config config in configs)
        {
            string rutaTarget = "[Panel] Target " + config.Target;
            Transform panelTarget = Buscar(escena, rutaTarget);

            if (panelTarget == null)
            {
                log += rutaTarget + ": no existe\n";
                continue;
            }

            Transform pantalla = Buscar(panelTarget, "[Screen] Holobox Target " + config.Target);
            if (pantalla == null)
            {
                log += rutaTarget + ": sin [Screen]\n";
                continue;
            }

            Transform opciones = Buscar(pantalla, "[Panel] Opciones");
            if (opciones == null)
            {
                log += rutaTarget + ": sin [Panel] Opciones\n";
                continue;
            }

            // Recrear el video (idempotente)
            Transform viejo = Buscar(pantalla, "[Screen] Video Calidad");
            if (viejo != null)
                UnityEngine.Object.DestroyImmediate(viejo.gameObject);

            List<Button> botones = new List<Button>();

            for (int i = 0; i < opciones.childCount; i++)
            {
                Button boton = opciones.GetChild(i).GetComponent<Button>();
                if (boton != null)
                    botones.Add(boton);
            }

            if (botones.Count == 0)
            {
                log += rutaTarget + ": sin botones de calidad\n";
                continue;
            }

            RenderTexture rt = AsegurarRenderTexture(config.RenderTexture, config.Target);

            GameObject screenGo = CrearUI("[Screen] Video Calidad", pantalla);
            Stretch((RectTransform)screenGo.transform, 0f);

            CalidadVideoController controlador = screenGo.AddComponent<CalidadVideoController>();

            // ---------- Contenido (lo que se muestra/oculta) ----------
            GameObject contenidoGo = CrearUI("[Panel] Contenido", screenGo.transform);
            Stretch((RectTransform)contenidoGo.transform, 0f);

            CanvasGroup grupo = contenidoGo.AddComponent<CanvasGroup>();
            grupo.alpha = 0f;
            grupo.interactable = true;
            grupo.blocksRaycasts = true;

            Image fondo = contenidoGo.AddComponent<Image>();
            fondo.color = new Color(0.02f, 0.07f, 0.045f, 1f);
            fondo.raycastTarget = true;

            // ---------- Tarjeta del título ----------
            GameObject cuadroTituloGo = CrearUI("[Image] Cuadro Titulo", contenidoGo.transform);
            Image cuadroTitulo = cuadroTituloGo.AddComponent<Image>();
            cuadroTitulo.sprite = spriteCuadro;
            cuadroTitulo.type = Image.Type.Sliced;
            cuadroTitulo.color = Color.white;
            cuadroTitulo.raycastTarget = false;
            Place((RectTransform)cuadroTituloGo.transform, 118f, 204f, 844f, 228f);

            TextMeshProUGUI titulo = CrearTexto(cuadroTituloGo.transform, "[Text] Titulo", "",
                48f, bold, TextoPrincipal, TextAlignmentOptions.Center);
            Place(titulo.rectTransform, 22f, 72f, 800f, 90f);

            // ---------- Tarjeta del video ----------
            GameObject cuadroVideoGo = CrearUI("[Image] Cuadro Video", contenidoGo.transform);
            Image cuadroVideo = cuadroVideoGo.AddComponent<Image>();
            cuadroVideo.sprite = spriteCuadro;
            cuadroVideo.type = Image.Type.Sliced;
            cuadroVideo.color = Color.white;
            cuadroVideo.raycastTarget = false;
            Place((RectTransform)cuadroVideoGo.transform, 92f, 470f, 895f, 935f);

            GameObject videoGo = CrearUI("[RawImage] Video", cuadroVideoGo.transform);
            Place((RectTransform)videoGo.transform, 35f, 236f, 825f, 464f);

            RawImage raw = videoGo.AddComponent<RawImage>();
            raw.texture = rt;
            raw.color = Color.white;
            raw.raycastTarget = false;

            AspectRatioFitter aspecto = videoGo.AddComponent<AspectRatioFitter>();
            aspecto.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            aspecto.aspectRatio = 16f / 9f;

            AudioSource audio = videoGo.AddComponent<AudioSource>();
            audio.playOnAwake = false;

            VideoPlayer video = videoGo.AddComponent<VideoPlayer>();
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

            // ---------- Aviso (sin clip) ----------
            TextMeshProUGUI aviso = CrearTexto(cuadroVideoGo.transform, "[Text] Aviso",
                "Contenido en preparación", 36f, regular, TextoSecundario, TextAlignmentOptions.Center);
            Place(aviso.rectTransform, 35f, 236f, 825f, 464f);
            aviso.gameObject.SetActive(false);

            // ---------- Volver ----------
            Button volver = CrearBoton(contenidoGo.transform, "[Button] Volver", "VOLVER", botonSprite, bold, 30f);
            Place((RectTransform)volver.transform, 130f, 1796f, 310f, 82f);
            UnityEventTools.AddVoidPersistentListener(volver.onClick, controlador.Cerrar);

            // ---------- Enlazar el controlador ----------
            string[] titulos = new string[botones.Count];
            for (int i = 0; i < botones.Count; i++)
                titulos[i] = i < config.Titulos.Length ? config.Titulos[i] : botones[i].name;

            SerializedObject so = new SerializedObject(controlador);
            so.FindProperty("contenido").objectReferenceValue = contenidoGo;
            so.FindProperty("grupoPantalla").objectReferenceValue = grupo;
            so.FindProperty("titulo").objectReferenceValue = titulo;
            so.FindProperty("aviso").objectReferenceValue = aviso.gameObject;
            so.FindProperty("videoPlayer").objectReferenceValue = video;

            SerializedProperty clips = so.FindProperty("clips");
            clips.arraySize = botones.Count;
            for (int i = 0; i < botones.Count; i++)
                clips.GetArrayElementAtIndex(i).objectReferenceValue = placeholder;

            SerializedProperty titulosProp = so.FindProperty("titulos");
            titulosProp.arraySize = titulos.Length;
            for (int i = 0; i < titulos.Length; i++)
                titulosProp.GetArrayElementAtIndex(i).stringValue = titulos[i];

            so.ApplyModifiedPropertiesWithoutUndo();

            // ---------- Enlazar los botones del menu ----------
            for (int i = 0; i < botones.Count; i++)
            {
                for (int j = botones[i].onClick.GetPersistentEventCount() - 1; j >= 0; j--)
                    UnityEventTools.RemovePersistentListener(botones[i].onClick, j);

                UnityEventTools.AddIntPersistentListener(botones[i].onClick, controlador.Abrir, i);
                EditorUtility.SetDirty(botones[i]);
            }

            contenidoGo.SetActive(false);
            screenGo.transform.SetAsLastSibling();

            EditorUtility.SetDirty(grupo);
            EditorUtility.SetDirty(fondo);
            EditorUtility.SetDirty(raw);
            EditorUtility.SetDirty(video);
            EditorUtility.SetDirty(controlador);

            log += "Target " + config.Target + ": " + botones.Count + " botones enlazados al video\n";
        }

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        AssetDatabase.SaveAssets();

        return log;
    }

    // =====================================================================
    // Helpers
    // =====================================================================

    private static RenderTexture AsegurarRenderTexture(string ruta, int target)
    {
        RenderTexture rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(ruta);

        if (rt != null)
            return rt;

        rt = new RenderTexture(1920, 1080, 0, RenderTextureFormat.ARGB32)
        {
            name = "CalidadT" + target,
            antiAliasing = 1,
            useMipMap = false,
            wrapMode = TextureWrapMode.Clamp
        };

        AssetDatabase.CreateAsset(rt, ruta);
        AssetDatabase.SaveAssets();
        return rt;
    }

    private static Sprite CargarSprite(string ruta)
    {
        AssetDatabase.ImportAsset(ruta, ImportAssetOptions.ForceUpdate);
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ruta);
        if (sprite == null) throw new Exception("No se pudo cargar el sprite: " + ruta);
        return sprite;
    }

    private static GameObject CrearUI(string nombre, Transform padre)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.layer = 5;
        go.transform.SetParent(padre, false);
        return go;
    }

    private static TextMeshProUGUI CrearTexto(
        Transform padre, string nombre, string valor, float tamano,
        TMP_FontAsset fuente, Color color, TextAlignmentOptions alineacion)
    {
        GameObject go = new GameObject(nombre,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.layer = 5;
        go.transform.SetParent(padre, false);

        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.font = fuente;
        tmp.fontSize = tamano;
        tmp.text = valor;
        tmp.color = color;
        tmp.alignment = alineacion;
        tmp.raycastTarget = false;
        tmp.overflowMode = TextOverflowModes.Overflow;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        return tmp;
    }

    private static Button CrearBoton(
        Transform padre, string nombre, string etiqueta, Sprite sprite,
        TMP_FontAsset fuente, float tamanoFuente)
    {
        GameObject go = new GameObject(nombre,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.layer = 5;
        go.transform.SetParent(padre, false);

        Image img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
        img.color = TinteBoton;
        img.raycastTarget = true;

        Button boton = go.GetComponent<Button>();
        boton.transition = Selectable.Transition.None;
        boton.targetGraphic = img;

        TextMeshProUGUI label = CrearTexto(
            go.transform, "[Text] Label", etiqueta, tamanoFuente,
            fuente, new Color32(186, 227, 212, 255), TextAlignmentOptions.Center);
        Stretch(label.rectTransform, 10f);

        return boton;
    }

    private static void Stretch(RectTransform rt, float padding)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(padding, padding);
        rt.offsetMax = new Vector2(-padding, -padding);
        rt.anchoredPosition = Vector2.zero;
        rt.localScale = Vector3.one;
    }

    private static void Place(RectTransform rt, float x, float y, float ancho, float alto)
    {
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.sizeDelta = new Vector2(ancho, alto);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.localScale = Vector3.one;
        rt.localEulerAngles = Vector3.zero;
    }

    private static Transform Buscar(Scene escena, string nombre)
    {
        foreach (GameObject raiz in escena.GetRootGameObjects())
            foreach (Transform t in raiz.GetComponentsInChildren<Transform>(true))
                if (t.name == nombre)
                    return t;

        return null;
    }

    private static Transform Buscar(Transform padre, string nombre)
    {
        foreach (Transform t in padre.GetComponentsInChildren<Transform>(true))
            if (t.name == nombre)
                return t;

        return null;
    }
}
