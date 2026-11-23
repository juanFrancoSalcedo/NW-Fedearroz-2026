using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Monta las escenas Admin NFC y los botones secretos (3 clicks) de Holobox y Ruleta.
/// Idempotente: se puede correr varias veces (actualiza lo existente).
/// Debe correrse en Edit Mode.
/// </summary>
public static class BuildAdminNfc
{
    private const string HoloboxPath = "Assets/Level/Scenes/Holobox.unity";
    private const string RuletaPath = "Assets/Level/Scenes/Ruleta.unity";
    private const string AdminHoloboxPath = "Assets/Level/Scenes/AdminHolobox.unity";
    private const string AdminRuletaPath = "Assets/Level/Scenes/AdminRuleta.unity";

    private const string Generated = "Assets/Art/2D/UI/Holobox/Generated";
    private const string Fonts = "Assets/ExternalAssets/TextMesh Pro/Resources/Fonts & Materials/";

    private static readonly Color FondoEscena = new Color(0.031f, 0.165f, 0.094f, 1f);
    private static readonly Color TextoPrincipal = new Color32(240, 248, 244, 255);
    private static readonly Color TextoSecundario = new Color32(186, 227, 212, 200);
    private static readonly Color TinteAsignar = new Color(0f, 1f, 0.588f, 0.28f);
    private static readonly Color TinteVerificar = new Color(0.235f, 0.624f, 0.745f, 0.24f);
    private static readonly Color TinteLimpiar = new Color(1f, 1f, 1f, 0.10f);

    private static Sprite _spriteBoton;
    private static Sprite _spriteCuadro;
    private static Sprite _spriteContenedor;
    private static Sprite _spriteLogo;
    private static TMP_FontAsset _bold;
    private static TMP_FontAsset _regular;

    public static string Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new Exception("BuildAdminNfc debe correr en Edit Mode.");

        _spriteBoton = CargarSprite(Generated + "/Boton Beneficio.png");
        _spriteCuadro = CargarSprite(Generated + "/Cuadro fondo Opaque.png");
        _spriteContenedor = CargarSprite("Assets/Art/2D/UI/Holobox/Title Container.png");
        _spriteLogo = CargarSprite("Assets/Art/2D/UI/Holobox/Fedearroz_-_Logo_-_Largo.png");
        _bold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Fonts + "Roboto-Bold SDF.asset");
        _regular = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Fonts + "Roboto-Regular SDF.asset");
        if (_bold == null) throw new Exception("Roboto-Bold SDF no encontrado.");
        if (_regular == null) _regular = _bold;

        string log = string.Empty;

        // ---------- Holobox: botón secreto + datos de ControlNFC ----------
        Scene holobox = EditorSceneManager.OpenScene(HoloboxPath, OpenSceneMode.Single);
        log += ModificarHolobox() + "\n";
        SlotDatos[] slotsHolobox = LeerSlotsHolobox();
        EditorSceneManager.SaveScene(holobox);

        // ---------- Ruleta: botón secreto ----------
        Scene ruleta = EditorSceneManager.OpenScene(RuletaPath, OpenSceneMode.Single);
        log += ModificarRuleta() + "\n";
        EditorSceneManager.SaveScene(ruleta);

        // ---------- AdminHolobox ----------
        Scene adminHolobox = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        EditorSceneManager.SetActiveScene(adminHolobox);
        Component plantillaEventSystem = BuscarEventSystem(ruleta);
        ConstruirAdmin(
            holobox: true,
            titulo: "ADMIN NFC · HOLOBOX",
            ayuda: "Elija un destino, pulse ASIGNAR y acerque la tarjeta NFC.",
            proyecto: "holobox",
            escenaOrigen: "Holobox",
            etiquetaVolver: "VOLVER A HOLOBOX",
            botones: slotsHolobox,
            plantillaEventSystem: plantillaEventSystem);
        EditorSceneManager.SaveScene(adminHolobox, AdminHoloboxPath);
        log += "AdminHolobox.unity listo";

        // ---------- AdminRuleta ----------
        Scene adminRuleta = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        EditorSceneManager.SetActiveScene(adminRuleta);
        ConstruirAdmin(
            holobox: false,
            titulo: "ADMIN NFC · RULETA",
            ayuda: "ASIGNAR vincula una tarjeta · GRABAR escribe el NDEF en una tarjeta nueva.",
            proyecto: "ruleta",
            escenaOrigen: "Ruleta",
            etiquetaVolver: "VOLVER A RULETA",
            botones: new[]
            {
                new SlotDatos("1", "1 · Arrocero"),
                new SlotDatos("2", "2 · Bobeda"),
                new SlotDatos("3", "3 · Abeja")
            },
            plantillaEventSystem: plantillaEventSystem);
        EditorSceneManager.SaveScene(adminRuleta, AdminRuletaPath);
        log += "\nAdminRuleta.unity listo";

        // Volver a dejar Holobox abierto (cierra Ruleta y las escenas aditivas, ya guardadas).
        EditorSceneManager.OpenScene(HoloboxPath, OpenSceneMode.Single);

        // Escenas admin en la lista de build (Build Configure las ordena por perfil)
        AsegurarEscenaBuild(AdminHoloboxPath);
        AsegurarEscenaBuild(AdminRuletaPath);

        AssetDatabase.SaveAssets();
        return log;
    }

    // =====================================================================
    // Holobox
    // =====================================================================

    private static string ModificarHolobox()
    {
        Scene escena = SceneManager.GetActiveScene();
        Transform canvas = BuscarEnEscena(escena, "Canvas (Holobox)");
        if (canvas == null) throw new Exception("Canvas (Holobox) no encontrado.");

        ControlNFC control = BuscarComponenteEnEscena<ControlNFC>(escena);

        if (control != null)
        {
            SerializedObject so = new SerializedObject(control);
            so.FindProperty("proyecto").stringValue = "holobox";
            so.FindProperty("permitirIndice").boolValue = false;

            SerializedProperty tarjetas = so.FindProperty("tarjetas");
            for (int i = 0; i < tarjetas.arraySize; i++)
            {
                SerializedProperty nombre = tarjetas.GetArrayElementAtIndex(i).FindPropertyRelative("nombre");
                nombre.stringValue = "Target " + (i + 1);
            }

            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(control);
        }

        GameObject boton = ConvertirEncabezadoEnBoton(canvas);

        return "Holobox: Title Container del encabezado como [Button] Admin "
               + (boton != null ? "OK" : "FALLO") + " · tarjetas renombradas Target 1-4";
    }

    /// <summary>
    /// El encabezado que ya existe (Title Container + logo Fedearroz) pasa a ser el botón
    /// secreto: se ve como la marca para todo el público y sólo abre el admin con 3 clicks.
    /// </summary>
    private static GameObject ConvertirEncabezadoEnBoton(Transform canvas)
    {
        // Quitar el botón viejo (la pill creada en la versión anterior)
        Transform viejo = canvas.Find("[Button] Admin");
        if (viejo != null)
            UnityEngine.Object.DestroyImmediate(viejo.gameObject);

        Transform contenedor = canvas.Find("[Panel] Encabezado/[Image] Title Container");
        if (contenedor == null)
            throw new Exception("[Image] Title Container no encontrado dentro de [Panel] Encabezado.");

        Image imagen = contenedor.GetComponent<Image>();
        if (imagen == null)
            throw new Exception("[Image] Title Container no tiene componente Image.");

        imagen.sprite = _spriteContenedor;
        imagen.type = Image.Type.Simple;
        imagen.preserveAspect = true;
        imagen.color = Color.white;
        imagen.raycastTarget = true;

        Transform logo = canvas.Find("[Panel] Encabezado/[Image] Logo Fedearroz");
        if (logo != null)
        {
            Image imagenLogo = logo.GetComponent<Image>();
            if (imagenLogo != null)
            {
                imagenLogo.sprite = _spriteLogo;
                imagenLogo.type = Image.Type.Simple;
                imagenLogo.preserveAspect = true;
                imagenLogo.color = Color.white;
                imagenLogo.raycastTarget = false;
                EditorUtility.SetDirty(imagenLogo);
            }
        }

        ConfigurarBotonAdmin(contenedor.gameObject, imagen, "AdminHolobox", "Holobox");

        EditorUtility.SetDirty(imagen);
        return contenedor.gameObject;
    }

    // =====================================================================
    // Ruleta
    // =====================================================================

    private static string ModificarRuleta()
    {
        Scene escena = SceneManager.GetActiveScene();
        Transform canvas = BuscarEnEscena(escena, "Canvas (NFC)");
        if (canvas == null) throw new Exception("Canvas (NFC) no encontrado.");

        UnificarFondoRuleta(escena);

        GameObject boton = CrearBotonAdmin(canvas, "AdminRuleta", "Ruleta", 5);

        return "Ruleta: [Button] Admin " + (boton != null ? "OK" : "FALLO") + " · fondo negro · 5 clicks";
    }

    private static void UnificarFondoRuleta(Scene escena)
    {
        foreach (GameObject raiz in escena.GetRootGameObjects())
        {
            foreach (Camera camara in raiz.GetComponentsInChildren<Camera>(true))
            {
                if (camara.name != "Camera L" && camara.name != "Camera R")
                    continue;

                camara.clearFlags = CameraClearFlags.SolidColor;
                camara.backgroundColor = Color.black;
                EditorUtility.SetDirty(camara);
            }
        }
    }

    /// <summary>
    /// Botón con el mismo aspecto de marca: contenedor Title Container + logo Fedearroz.
    /// </summary>
    private static GameObject CrearBotonAdmin(Transform canvas, string escenaAdmin, string escenaOrigen, int clicks = 3)
    {
        Transform existente = canvas.Find("[Button] Admin");
        GameObject go;

        if (existente != null)
        {
            go = existente.gameObject;
        }
        else
        {
            go = new GameObject("[Button] Admin",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.layer = 5;
            go.transform.SetParent(canvas, false);
        }

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(392f, 100f);
        rt.anchoredPosition = new Vector2(0f, -260f);
        rt.localScale = Vector3.one;
        rt.localEulerAngles = Vector3.zero;

        Image imagen = go.GetComponent<Image>();
        if (imagen == null) imagen = go.AddComponent<Image>();
        imagen.sprite = _spriteContenedor;
        imagen.type = Image.Type.Simple;
        imagen.preserveAspect = true;
        imagen.color = Color.white;
        imagen.raycastTarget = true;

        // El label anterior era texto: se quita cualquier TMP que haya quedado dentro
        for (int i = go.transform.childCount - 1; i >= 0; i--)
        {
            Transform hijo = go.transform.GetChild(i);
            if (hijo.GetComponent<TMPro.TMP_Text>() != null)
                UnityEngine.Object.DestroyImmediate(hijo.gameObject);
        }

        Transform etiqueta = go.transform.Find("[Image] Logo Fedearroz");
        if (etiqueta == null)
        {
            GameObject etiquetaGo = new GameObject("[Image] Logo Fedearroz",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            etiquetaGo.layer = 5;
            etiquetaGo.transform.SetParent(go.transform, false);
            etiqueta = etiquetaGo.transform;
        }

        Image logo = etiqueta.GetComponent<Image>();
        if (logo == null) logo = etiqueta.gameObject.AddComponent<Image>();
        logo.sprite = _spriteLogo;
        logo.type = Image.Type.Simple;
        logo.preserveAspect = true;
        logo.color = Color.white;
        logo.raycastTarget = false;

        RectTransform rtLogo = (RectTransform)etiqueta;
        rtLogo.anchorMin = new Vector2(0.5f, 0.5f);
        rtLogo.anchorMax = new Vector2(0.5f, 0.5f);
        rtLogo.pivot = new Vector2(0.5f, 0.5f);
        rtLogo.sizeDelta = new Vector2(235f, 72f);
        rtLogo.anchoredPosition = Vector2.zero;
        rtLogo.localScale = Vector3.one;

        ConfigurarBotonAdmin(go, imagen, escenaAdmin, escenaOrigen, clicks);
        go.transform.SetAsLastSibling();

        EditorUtility.SetDirty(logo);
        return go;
    }

    private static void ConfigurarBotonAdmin(GameObject go, Image fondo, string escenaAdmin, string escenaOrigen, int clicks = 3)
    {
        Button boton = go.GetComponent<Button>();
        if (boton == null) boton = go.AddComponent<Button>();
        boton.transition = Selectable.Transition.None;
        boton.targetGraphic = fondo;

        ButtonAdminNfc attendant = go.GetComponent<ButtonAdminNfc>();
        if (attendant == null) attendant = go.AddComponent<ButtonAdminNfc>();

        SerializedObject so = new SerializedObject(attendant);
        so.FindProperty("clicksNecesarios").intValue = clicks;
        so.FindProperty("ventanaSegundos").floatValue = 2f;
        so.FindProperty("escenaAdmin").stringValue = escenaAdmin;
        so.FindProperty("escenaOrigenPorDefecto").stringValue = escenaOrigen;
        so.FindProperty("fondo").objectReferenceValue = fondo;
        so.FindProperty("colorReposo").colorValue = Color.white;
        so.FindProperty("colorProgreso").colorValue = new Color(0.80f, 1f, 0.93f, 1f);
        so.FindProperty("colorConfirmacion").colorValue = new Color(0.72f, 0.92f, 1f, 1f);
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorUtility.SetDirty(boton);
        EditorUtility.SetDirty(attendant);
    }

    // =====================================================================
    // Construcción de las escenas Admin
    // =====================================================================

    private sealed class SlotDatos
    {
        public readonly string Clave;
        public readonly string Etiqueta;
        public readonly string UidPorDefecto;

        public SlotDatos(string clave, string etiqueta, string uidPorDefecto = "")
        {
            Clave = clave;
            Etiqueta = etiqueta;
            UidPorDefecto = uidPorDefecto ?? string.Empty;
        }
    }

    private static SlotDatos[] LeerSlotsHolobox()
    {
        ControlNFC control = BuscarComponenteEnEscena<ControlNFC>(SceneManager.GetActiveScene());
        if (control == null)
            return new SlotDatos[0];

        List<SlotDatos> slots = new List<SlotDatos>();

        for (int i = 0; i < control.tarjetas.Count; i++)
        {
            ControlNFC.TarjetaNFC tarjeta = control.tarjetas[i];
            if (tarjeta == null)
                continue;

            string nombre = string.IsNullOrEmpty(tarjeta.nombre) ? "Target " + (i + 1) : tarjeta.nombre;
            string etiqueta = nombre + " · " + (tarjeta.contenido != null ? tarjeta.contenido.name : "sin objeto");

            slots.Add(new SlotDatos(nombre, etiqueta, tarjeta.uid));
        }

        return slots.ToArray();
    }

    private static void ConstruirAdmin(
        bool holobox,
        string titulo,
        string ayuda,
        string proyecto,
        string escenaOrigen,
        string etiquetaVolver,
        SlotDatos[] botones,
        Component plantillaEventSystem)
    {
        float ancho = holobox ? 1080f : 1920f;
        float alto = holobox ? 1920f : 1080f;

        // ---------- Cámara + EventSystem ----------
        GameObject camGo = new GameObject("Camera", typeof(Camera), typeof(AudioListener));
        camGo.tag = "MainCamera";
        Camera cam = camGo.GetComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = FondoEscena;
        cam.orthographic = true;
        camGo.transform.position = new Vector3(0f, 0f, -10f);

        if (plantillaEventSystem != null)
        {
            GameObject copia = UnityEngine.Object.Instantiate(plantillaEventSystem.gameObject);
            copia.name = "EventSystem";
        }
        else
        {
            GameObject eventSystem = new GameObject("EventSystem",
                typeof(EventSystem), typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));
            eventSystem.layer = 0;
        }

        // ---------- Canvas ----------
        GameObject canvasGo = new GameObject("Canvas (Admin Nfc)",
            typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.layer = 5;

        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = cam;
        canvas.planeDistance = 5f;

        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(ancho, alto);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        // ---------- [Screen] Admin ----------
        GameObject screen = CrearUI("[Screen] Admin Nfc", canvasGo.transform);
        Stretch((RectTransform)screen.transform, 0f, 0f);

        Image fondo = CrearImagen(screen.transform, "[Image] Fondo", new Color(0.031f, 0.165f, 0.094f, 1f), false);
        Stretch((RectTransform)fondo.transform, 0f, 0f);

        NfcAdminPanel panel = screen.AddComponent<NfcAdminPanel>();
        TextNfcEstado estado = null;
        NfcCapture captura;

        // ---------- Handler de captura ----------
        GameObject captureGo = new GameObject("[Handler] NfcCapture", typeof(NfcCapture));
        captura = captureGo.GetComponent<NfcCapture>();

        GameObject readerGo = new GameObject("[Handler] NfcReader", typeof(NFCReaderAndroid));
        NFCReaderAndroid lector = readerGo.GetComponent<NFCReaderAndroid>();
        lector.control = null;

        GameObject pantallaGo = new GameObject("[Handler] Admin Pantalla", typeof(AdminModoPantalla));
        SerializedObject soPantalla = new SerializedObject(pantallaGo.GetComponent<AdminModoPantalla>());
        soPantalla.FindProperty("vertical").boolValue = holobox;
        soPantalla.ApplyModifiedPropertiesWithoutUndo();

        // ---------- Título ----------
        float margen = holobox ? 60f : 60f;
        float contenidoAncho = ancho - margen * 2f;

        GameObject tituloPanel = CrearUI("[Panel] Titulo", screen.transform);
        Place((RectTransform)tituloPanel.transform, margen, holobox ? 60f : 36f, contenidoAncho, holobox ? 180f : 150f);

        TextMeshProUGUI textoTitulo = CrearTexto(
            tituloPanel.transform, "[Text] Proyecto", titulo,
            holobox ? 54f : 48f, _bold, TextoPrincipal, TextAlignmentOptions.Center);
        Place(textoTitulo.rectTransform, 0f, 0f, contenidoAncho, holobox ? 88f : 72f);

        TextMeshProUGUI textoAyuda = CrearTexto(
            tituloPanel.transform, "[Text] Ayuda", ayuda,
            holobox ? 28f : 26f, _regular, TextoSecundario, TextAlignmentOptions.Center);
        Place(textoAyuda.rectTransform, 0f, holobox ? 104f : 84f, contenidoAncho, holobox ? 60f : 46f);

        // ---------- Slots ----------
        float slotsY = holobox ? 280f : 210f;
        float slotsAncho = holobox ? contenidoAncho : ancho - 740f;
        float tarjetaAlto = holobox ? 200f : 180f;
        float separacion = 12f;

        GameObject slots = CrearUI("[Panel] Slots", screen.transform);
        Place((RectTransform)slots.transform, margen, slotsY, slotsAncho,
            botones.Length * tarjetaAlto + (botones.Length - 1) * separacion);

        List<CardNfcSlot> filas = new List<CardNfcSlot>();

        for (int i = 0; i < botones.Length; i++)
        {
            GameObject card = CrearUI("[Card] Slot", slots.transform);
            Place((RectTransform)card.transform, 0f, i * (tarjetaAlto + separacion), slotsAncho, tarjetaAlto);

            Image fondoCard = card.AddComponent<Image>();
            fondoCard.sprite = _spriteCuadro;
            fondoCard.type = Image.Type.Sliced;
            fondoCard.color = new Color(1f, 1f, 1f, 0.05f);
            fondoCard.raycastTarget = false;

            CardNfcSlot fila = card.AddComponent<CardNfcSlot>();

            TextMeshProUGUI destino = CrearTexto(
                card.transform, "[Text] Slot Destino", botones[i].Etiqueta,
                holobox ? 36f : 34f, _bold, TextoPrincipal, TextAlignmentOptions.Left);
            Place(destino.rectTransform, 30f, holobox ? 18f : 14f, slotsAncho - 60f, holobox ? 50f : 46f);

            TextMeshProUGUI valor = CrearTexto(
                card.transform, "[Text] Slot Valor", "— sin asignar —",
                holobox ? 27f : 26f, _regular, TextoSecundario, TextAlignmentOptions.Left);
            Place(valor.rectTransform, 30f, holobox ? 72f : 62f, slotsAncho - 60f, holobox ? 44f : 40f);

            float botonesY = holobox ? 126f : 112f;
            float botonesAlto = holobox ? 58f : 56f;

            Button asignar = CrearBoton(card.transform, "[Button] Slot Asignar", "ASIGNAR",
                TinteAsignar, holobox ? 26f : 24f);
            Place((RectTransform)asignar.transform, 30f, botonesY, 300f, botonesAlto);

            Button verificar = CrearBoton(card.transform, "[Button] Slot Verificar", "VERIFICAR",
                TinteVerificar, holobox ? 24f : 22f);
            Place((RectTransform)verificar.transform, 350f, botonesY, 230f, botonesAlto);

            Button limpiar = CrearBoton(card.transform, "[Button] Slot Limpiar", "BORRAR",
                TinteLimpiar, holobox ? 24f : 22f);
            Place((RectTransform)limpiar.transform, 600f, botonesY, 180f, botonesAlto);

            UnityEventTools.AddStringPersistentListener(asignar.onClick, panel.Asignar, botones[i].Clave);
            UnityEventTools.AddStringPersistentListener(verificar.onClick, panel.Verificar, botones[i].Clave);
            UnityEventTools.AddStringPersistentListener(limpiar.onClick, panel.Limpiar, botones[i].Clave);

            if (!holobox)
            {
                Button grabar = CrearBoton(card.transform, "[Button] Slot Grabar",
                    "GRABAR \"" + botones[i].Clave + "\"", TinteAsignar, 22f);
                Place((RectTransform)grabar.transform, 800f, botonesY, 260f, botonesAlto);
                UnityEventTools.AddStringPersistentListener(grabar.onClick, panel.Grabar, botones[i].Clave);
            }

            SerializedObject soCard = new SerializedObject(fila);
            soCard.FindProperty("clave").stringValue = botones[i].Clave;
            soCard.FindProperty("destino").objectReferenceValue = destino;
            soCard.FindProperty("valor").objectReferenceValue = valor;
            soCard.FindProperty("fondo").objectReferenceValue = fondoCard;
            soCard.ApplyModifiedPropertiesWithoutUndo();

            filas.Add(fila);
        }

        // ---------- Estado ----------
        float estadoY = holobox ? 1180f : 210f;
        float estadoAlto = holobox ? 320f : 560f;
        float estadoAncho = holobox ? contenidoAncho : 590f;
        float estadoX = holobox ? margen : ancho - 650f;

        GameObject estadoPanel = CrearUI("[Panel] Estado", screen.transform);
        Place((RectTransform)estadoPanel.transform, estadoX, estadoY, estadoAncho, estadoAlto);

        Image fondoEstado = estadoPanel.AddComponent<Image>();
        fondoEstado.sprite = _spriteCuadro;
        fondoEstado.type = Image.Type.Sliced;
        fondoEstado.color = new Color(1f, 1f, 1f, 0.05f);
        fondoEstado.raycastTarget = false;

        TextMeshProUGUI textoEstado = CrearTexto(
            estadoPanel.transform, "[Text] Estado", ayuda,
            holobox ? 30f : 28f, _regular, TextoSecundario, TextAlignmentOptions.TopLeft);
        Stretch(textoEstado.rectTransform, 26f, 26f);

        estado = textoEstado.gameObject.AddComponent<TextNfcEstado>();
        SerializedObject soEstado = new SerializedObject(estado);
        soEstado.FindProperty("texto").objectReferenceValue = textoEstado;
        soEstado.ApplyModifiedPropertiesWithoutUndo();

        // ---------- Botones inferiores ----------
        float botonesInferioresY = holobox ? 1580f : 900f;
        float botonesInferioresAlto = holobox ? 86f : 80f;

        Button volver = CrearBoton(screen.transform, "[Button] Volver", etiquetaVolver,
            TinteVerificar, holobox ? 26f : 24f);
        Place((RectTransform)volver.transform, margen, botonesInferioresY, 400f, botonesInferioresAlto);
        UnityEventTools.AddVoidPersistentListener(volver.onClick, panel.Volver);

        Button restaurar = CrearBoton(screen.transform, "[Button] Restaurar", "RESTAURAR POR DEFECTO",
            TinteLimpiar, holobox ? 24f : 22f);
        Place((RectTransform)restaurar.transform, margen + 420f, botonesInferioresY, 460f, botonesInferioresAlto);
        UnityEventTools.AddVoidPersistentListener(restaurar.onClick, panel.Restaurar);

        TextMeshProUGUI pie = CrearTexto(
            screen.transform, "[Text] Pie",
            "La configuración se guarda en este equipo · varios clicks en el botón NFC para volver a entrar",
            holobox ? 22f : 20f, _regular, new Color(0.729f, 0.890f, 0.831f, 0.55f),
            TextAlignmentOptions.Center);
        Place(pie.rectTransform, margen, botonesInferioresY + botonesInferioresAlto + 18f, contenidoAncho, 44f);

        // ---------- Panel ----------
        SerializedObject soPanel = new SerializedObject(panel);
        soPanel.FindProperty("proyecto").stringValue = proyecto;
        soPanel.FindProperty("titulo").stringValue = titulo;
        soPanel.FindProperty("ayuda").stringValue = ayuda;
        soPanel.FindProperty("escenaOrigenPorDefecto").stringValue = escenaOrigen;
        soPanel.FindProperty("etiquetaVolver").stringValue = etiquetaVolver;
        soPanel.FindProperty("textoTitulo").objectReferenceValue = textoTitulo;
        soPanel.FindProperty("textoAyuda").objectReferenceValue = textoAyuda;
        soPanel.FindProperty("textoVolver").objectReferenceValue = null;
        soPanel.FindProperty("estado").objectReferenceValue = estado;
        soPanel.FindProperty("captura").objectReferenceValue = captura;
        soPanel.FindProperty("permitirGrabar").boolValue = !holobox;
        soPanel.FindProperty("lector").objectReferenceValue = lector;

        SerializedProperty listaFilas = soPanel.FindProperty("filas");
        listaFilas.arraySize = filas.Count;
        for (int i = 0; i < filas.Count; i++)
            listaFilas.GetArrayElementAtIndex(i).objectReferenceValue = filas[i];

        SerializedProperty listaDefecto = soPanel.FindProperty("porDefecto");
        listaDefecto.arraySize = botones.Length;
        for (int i = 0; i < botones.Length; i++)
        {
            SerializedProperty elemento = listaDefecto.GetArrayElementAtIndex(i);
            elemento.FindPropertyRelative("clave").stringValue = botones[i].Clave;
            elemento.FindPropertyRelative("uid").stringValue = botones[i].UidPorDefecto ?? string.Empty;
        }

        soPanel.ApplyModifiedPropertiesWithoutUndo();

        EditorUtility.SetDirty(panel);
        EditorUtility.SetDirty(estado);
        EditorUtility.SetDirty(captura);
    }

    // =====================================================================
    // Helpers
    // =====================================================================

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

    private static Image CrearImagen(Transform padre, string nombre, Color color, bool raycast)
    {
        GameObject go = CrearUI(nombre, padre);
        Image img = go.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = raycast;
        return img;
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

    private static Button CrearBoton(Transform padre, string nombre, string etiqueta, Color tinte, float tamanoFuente)
    {
        GameObject go = new GameObject(nombre,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.layer = 5;
        go.transform.SetParent(padre, false);

        Image img = go.GetComponent<Image>();
        img.sprite = _spriteBoton;
        img.type = Image.Type.Sliced;
        img.color = tinte;
        img.raycastTarget = true;

        Button button = go.GetComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.targetGraphic = img;

        TextMeshProUGUI label = CrearTexto(
            go.transform, "[Text] Label", etiqueta, tamanoFuente,
            _bold, new Color32(186, 227, 212, 255), TextAlignmentOptions.Center);
        Stretch(label.rectTransform, 10f, 0f);

        return button;
    }

    private static void Stretch(RectTransform rt, float paddingX, float paddingY)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(paddingX, paddingY);
        rt.offsetMax = new Vector2(-paddingX, -paddingY);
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

    private static Transform BuscarEnEscena(Scene escena, string nombre)
    {
        foreach (GameObject raiz in escena.GetRootGameObjects())
            foreach (Transform t in raiz.GetComponentsInChildren<Transform>(true))
                if (t.name == nombre)
                    return t;

        return null;
    }

    private static T BuscarComponenteEnEscena<T>(Scene escena) where T : Component
    {
        foreach (GameObject raiz in escena.GetRootGameObjects())
        {
            T componente = raiz.GetComponentInChildren<T>(true);
            if (componente != null)
                return componente;
        }

        return null;
    }

    private static Component BuscarEventSystem(Scene escena)
    {
        foreach (GameObject raiz in escena.GetRootGameObjects())
        {
            EventSystem sistema = raiz.GetComponentInChildren<EventSystem>(true);
            if (sistema != null)
                return sistema;
        }

        return null;
    }

    private static void AsegurarEscenaBuild(string ruta)
    {
        List<EditorBuildSettingsScene> escenas = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);

        foreach (EditorBuildSettingsScene escena in escenas)
            if (escena.path == ruta)
                return;

        escenas.Add(new EditorBuildSettingsScene(ruta, true));
        EditorBuildSettings.scenes = escenas.ToArray();
    }
}
