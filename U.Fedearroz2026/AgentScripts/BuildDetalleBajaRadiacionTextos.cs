using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Textos oficiales del detalle 2.1 Baja radiacion.
/// </summary>
public static class BuildDetalleBajaRadiacionTextos
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";

    private const string Titulo = "BAJA RADIACIÓN:";

    private const string Descripcion =
        "Poca luz afecta el rendimiento:\n" +
        "Genética que mantiene el rendimiento con poca luz.";

    private const string VariedadesTitulo = "Variedades recomendadas";

    private const string VariedadesPlantaContenido =
        "Fedearroz 70 · Fedearroz 2000\n" +
        "Fedearroz Ibis CL ·\n" +
        "FL Fedearroz Itagua";

    private const string BannerContenido = "Caribe húmedo y Llanos";

    public static string Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            throw new System.Exception($"Active scene is '{scene.path}', expected '{ScenePath}'.");

        Transform pantalla = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "[Screen] Detalle Baja Radiación") { pantalla = t; break; }

        if (pantalla == null) throw new System.Exception("[Screen] Detalle Baja Radiación no encontrado.");

        Asignar(pantalla, "[Panel] Titulo/[Text] Titulo", Titulo);
        Asignar(pantalla, "[Panel] Titulo/[Text] Descripcion", Descripcion);

        Asignar(pantalla,
            "[Panel] Contenido/[Panel] Variedades Planta/[Image] Cuadro Variedades/[Text] Titulo",
            VariedadesTitulo);

        TMP_Text variedades = Asignar(pantalla,
            "[Panel] Contenido/[Panel] Variedades Planta/[Image] Cuadro Variedades/[Text] Variedades",
            VariedadesPlantaContenido);

        variedades.fontSize = 20f;
        variedades.enableAutoSizing = false;
        variedades.textWrappingMode = TextWrappingModes.NoWrap;
        variedades.overflowMode = TextOverflowModes.Overflow;
        EditorUtility.SetDirty(variedades);

        Asignar(pantalla, "[Panel] Variedades/[Text] Titulo", VariedadesTitulo);
        Asignar(pantalla, "[Panel] Variedades/[Text] Variedades", BannerContenido);

        Transform mapa = pantalla.Find("[Panel] Contenido/[Panel] Mapa");
        if (mapa != null) mapa.gameObject.SetActive(true);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return "Detalle Baja radiación: textos oficiales aplicados.";
    }

    private static TMP_Text Asignar(Transform raiz, string ruta, string valor)
    {
        Transform t = raiz.Find(ruta);
        if (t == null) throw new System.Exception("No encontrado: " + ruta);

        TMP_Text texto = t.GetComponent<TMP_Text>();
        if (texto == null) throw new System.Exception("Sin TMP_Text: " + ruta);

        texto.text = valor;
        EditorUtility.SetDirty(texto);
        return texto;
    }
}
