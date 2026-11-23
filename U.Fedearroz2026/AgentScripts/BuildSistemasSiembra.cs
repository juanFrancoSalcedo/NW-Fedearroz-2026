using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Crea los detalles de "Sistema de siembra: Riego" y "Secano" copiando
/// Baja presion de enfermedades, cambia los textos y los conecta al menu.
/// </summary>
public static class BuildSistemasSiembra
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";
    private const string TemplateName = "[Screen] Detalle Baja Presión de Enfermedades";

    private const string RiegoName = "[Screen] Detalle Sistema Riego";
    private const string SecanoName = "[Screen] Detalle Sistema Secano";

    private const string Art = "Assets/Art/2D/UI/Holobox/";

    public static string Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            throw new System.Exception($"Active scene is '{scene.path}', expected '{ScenePath}'.");

        Transform panel = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "[Panel] Target 2") { panel = t; break; }

        if (panel == null) throw new System.Exception("[Panel] Target 2 no encontrado.");

        Transform plantilla = panel.Find(TemplateName);
        if (plantilla == null) throw new System.Exception("Sin pantalla plantilla: " + TemplateName);

        Target2DetailController controller = panel.GetComponent<Target2DetailController>();
        if (controller == null) throw new System.Exception("Sin Target2DetailController en el panel.");

        Sprite mapaCentralCaribe = LoadSprite("zona caribe y centro 1.png");
        Sprite mapaLlanosCaribe = LoadSprite("zona caribe y zona llanos.png");

        Transform riego = Crear(panel, plantilla, RiegoName,
            "RIEGO:",
            "Agua disponible durante todo el ciclo\nCrecimiento uniforme y constante.",
            "Zona central y Caribe seco",
            mapaCentralCaribe,
            "[Image] Mapa Zona Central y Caribe",
            new Vector2(646f, 870f),
            new Vector2(0f, 35f));

        Transform secano = Crear(panel, plantilla, SecanoName,
            "SECANO:",
            "El cultivo depende de la lluvia\nGenética que aprovecha el agua cuando llega",
            "Llanos y Caribe húmedo",
            mapaLlanosCaribe,
            "[Image] Mapa Llanos y Caribe",
            new Vector2(737f, 870f),
            new Vector2(45f, 35f));

        SerializedObject so = new SerializedObject(controller);
        so.FindProperty("detailRiego").objectReferenceValue = riego.gameObject;
        so.FindProperty("detailSecano").objectReferenceValue = secano.gameObject;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(controller);

        ConectarBoton(panel, "Riego", controller.AbrirRiego);
        ConectarBoton(panel, "Secano", controller.AbrirSecano);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return "Pantallas Riego y Secano creadas y conectadas al menu.";
    }

    private static Transform Crear(Transform panel, Transform plantilla, string nombre,
        string titulo, string descripcion, string zona, Sprite mapaFinal, string nombreMapaFinal,
        Vector2 tamanoMapa, Vector2 posMapa)
    {
        Transform anterior = panel.Find(nombre);
        if (anterior != null) Object.DestroyImmediate(anterior.gameObject);

        GameObject copia = Object.Instantiate(plantilla.gameObject, panel, false);
        copia.name = nombre;
        copia.SetActive(false);
        copia.transform.SetAsLastSibling();

        Asignar(copia.transform, "[Panel] Titulo/[Text] Titulo", titulo);
        Asignar(copia.transform, "[Panel] Titulo/[Text] Descripcion", descripcion);

        Asignar(copia.transform, "[Panel] Variedades/[Text] Titulo", "Variedades recomendadas");
        Asignar(copia.transform, "[Panel] Variedades/[Text] Variedades", zona);

        Asignar(copia.transform,
            "[Panel] Contenido/[Panel] Variedades Planta/[Image] Cuadro Variedades/[Text] Titulo",
            "Variedades recomendadas");
        Asignar(copia.transform,
            "[Panel] Contenido/[Panel] Variedades Planta/[Image] Cuadro Variedades/[Text] Variedades",
            "Todas las variedades Fedearroz");

        Transform mapa = copia.transform.Find("[Panel] Contenido/[Panel] Mapa/[Image] Mapa Zonas");
        if (mapa == null) throw new System.Exception("Sin mapa final en la copia.");

        mapa.name = nombreMapaFinal;
        Image imagen = mapa.GetComponent<Image>();
        imagen.sprite = mapaFinal;

        RectTransform rt = (RectTransform)mapa;
        rt.sizeDelta = tamanoMapa;
        rt.anchoredPosition = posMapa;
        EditorUtility.SetDirty(imagen);
        EditorUtility.SetDirty(rt);

        Transform handler = copia.transform.Find("[Handler] Transicion Baja Enfermedades");
        if (handler == null) throw new System.Exception("Sin handler de transicion en la copia.");

        DetalleBajaEnfermedadesTransition transicion =
            handler.GetComponent<DetalleBajaEnfermedadesTransition>();
        if (transicion == null) throw new System.Exception("Sin DetalleBajaEnfermedadesTransition.");

        Transform reiniciar = copia.transform.Find("[Button] Reiniciar");
        if (reiniciar == null) throw new System.Exception("Sin boton Reiniciar en la copia.");

        Button boton = reiniciar.GetComponent<Button>();
        for (int i = boton.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(boton.onClick, i);

        UnityEventTools.AddVoidPersistentListener(boton.onClick, transicion.ReiniciarTransicion);
        EditorUtility.SetDirty(boton);

        return copia.transform;
    }

    private static void ConectarBoton(Transform panel, string sistema, UnityEngine.Events.UnityAction accion)
    {
        Transform menu = panel.Find("[Screen] Holobox Target 2");
        Transform opciones = menu != null ? menu.Find("[Panel] Radar/[Panel] Opciones") : null;
        if (opciones == null) throw new System.Exception("Sin opciones del menu Target 2.");

        Transform boton = opciones.Find("[Button] Sistema de siembra " + sistema);
        if (boton == null) throw new System.Exception("Sin boton de " + sistema + ".");

        Button b = boton.GetComponent<Button>();
        for (int i = b.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(b.onClick, i);

        UnityEventTools.AddVoidPersistentListener(b.onClick, accion);
        EditorUtility.SetDirty(b);
    }

    private static void Asignar(Transform raiz, string ruta, string valor)
    {
        Transform t = raiz.Find(ruta);
        if (t == null) throw new System.Exception("No encontrado: " + ruta);

        TMP_Text texto = t.GetComponent<TMP_Text>();
        if (texto == null) throw new System.Exception("Sin TMP_Text: " + ruta);

        texto.text = valor;
        EditorUtility.SetDirty(texto);
    }

    private static Sprite LoadSprite(string archivo)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Art + archivo);
        if (sprite == null) throw new System.Exception("No se pudo cargar " + archivo);
        return sprite;
    }
}
