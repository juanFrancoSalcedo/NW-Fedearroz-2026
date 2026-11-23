using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Textos oficiales de Alta presion de enfermedades y panel interno de variedades
/// (se reutiliza el diseno del panel de Baja presion).
/// </summary>
public static class BuildAltaPresionTextos
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";

    private const string Titulo = "ALTA PRESIÓN DE ENFERMEDADES:";

    private const string Descripcion =
        "El ambiente favorece al patógeno\n" +
        "Genética adaptada que se defiende.";

    private const string VariedadesTitulo = "Variedades recomendadas";

    private const string VariedadesContenido =
        "Fedearroz 70 · FL Fedearroz Itagua\n" +
        "Fedearroz 75 · Fedearroz 2000\n" +
        "FL Fedearroz Llanero";

    private const string BannerContenido = "Llanos y Caribe húmedo";

    public static string Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            throw new System.Exception($"Active scene is '{scene.path}', expected '{ScenePath}'.");

        Transform panel = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "[Panel] Target 2") { panel = t; break; }

        if (panel == null) throw new System.Exception("[Panel] Target 2 no encontrado.");

        Transform alta = panel.Find("[Screen] Detalle Alta Presión de Enfermedades");
        Transform baja = panel.Find("[Screen] Detalle Baja Presión de Enfermedades");
        if (alta == null) throw new System.Exception("Sin detalle de Alta presión.");
        if (baja == null) throw new System.Exception("Sin detalle de Baja presión (plantilla).");

        Transform contenido = alta.Find("[Panel] Contenido");
        Transform mapa = contenido != null ? contenido.Find("[Panel] Mapa") : null;
        if (contenido == null) throw new System.Exception("Sin [Panel] Contenido.");

        Transform plantilla = baja.Find("[Panel] Contenido/[Panel] Variedades Planta");
        if (plantilla == null) throw new System.Exception("Sin panel de variedades en Baja presión.");

        Transform anterior = contenido.Find("[Panel] Variedades Planta");
        if (anterior != null) Object.DestroyImmediate(anterior.gameObject);

        GameObject copia = Object.Instantiate(plantilla.gameObject, contenido, false);
        copia.name = "[Panel] Variedades Planta";
        copia.SetActive(false);

        if (mapa != null)
            copia.transform.SetSiblingIndex(mapa.GetSiblingIndex());

        CanvasGroup grupo = copia.GetComponent<CanvasGroup>();
        if (grupo != null)
        {
            grupo.alpha = 0f;
            grupo.interactable = false;
            grupo.blocksRaycasts = false;
        }

        Transform cuadro = copia.transform.Find("[Image] Cuadro Variedades");
        if (cuadro == null) throw new System.Exception("Sin [Image] Cuadro Variedades.");

        AsignarHijo(cuadro, "[Text] Titulo", VariedadesTitulo, 26f);
        AsignarHijo(cuadro, "[Text] Variedades", VariedadesContenido, 24f);

        Transform handler = alta.Find("[Handler] Transicion Enfermedades");
        if (handler == null) throw new System.Exception("Sin [Handler] Transicion Enfermedades.");

        DetalleEnfermedadesTransition transicion = handler.GetComponent<DetalleEnfermedadesTransition>();
        if (transicion == null) throw new System.Exception("Sin DetalleEnfermedadesTransition.");

        SerializedObject so = new SerializedObject(transicion);
        so.FindProperty("variedades").objectReferenceValue = grupo;
        so.FindProperty("retardoVariedades").floatValue = 0.6f;
        so.FindProperty("duracionVariedades").floatValue = 0.45f;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(transicion);

        Asignar(alta, "[Panel] Titulo/[Text] Titulo", Titulo);
        Asignar(alta, "[Panel] Titulo/[Text] Descripcion", Descripcion);
        Asignar(alta, "[Panel] Variedades/[Text] Titulo", VariedadesTitulo);
        Asignar(alta, "[Panel] Variedades/[Text] Variedades", BannerContenido);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return "Alta presión de enfermedades: textos y panel de variedades aplicados.";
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

    private static void AsignarHijo(Transform raiz, string nombre, string valor, float tamano)
    {
        Transform t = raiz.Find(nombre);
        if (t == null) throw new System.Exception("No encontrado: " + nombre);

        TMP_Text texto = t.GetComponent<TMP_Text>();
        if (texto == null) throw new System.Exception("Sin TMP_Text: " + nombre);

        texto.text = valor;
        texto.fontSize = tamano;
        EditorUtility.SetDirty(texto);
    }
}
