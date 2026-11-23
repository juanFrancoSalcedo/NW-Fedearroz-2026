using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Textos oficiales del detalle 2.1 Alta radiacion.
/// </summary>
public static class BuildDetalleAltaRadiacionTextos
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";

    private const string Titulo = "ALTA RADIACIÓN:";

    private const string Descripcion =
        "Mucha luz favorece el llenado del grano:\n" +
        "Todas las variedades aprovechan la luz";

    private const string VariedadesTitulo = "Variedades recomendadas";

    private const string VariedadesPlantaContenido = "Todas las variedades\nFedearroz.";

    private const string BannerContenido = "Caribe seco";

    public static string Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            throw new System.Exception($"Active scene is '{scene.path}', expected '{ScenePath}'.");

        Transform pantalla = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "[Screen] Detalle Alta Radiación") { pantalla = t; break; }

        if (pantalla == null) throw new System.Exception("[Screen] Detalle Alta Radiación no encontrado.");

        Asignar(pantalla, "[Panel] Titulo/[Text] Titulo", Titulo);
        Asignar(pantalla, "[Panel] Titulo/[Text] Descripcion", Descripcion);

        Asignar(pantalla,
            "[Panel] Contenido/[Panel] Variedades Planta/[Image] Cuadro Variedades/[Text] Titulo",
            VariedadesTitulo);
        Asignar(pantalla,
            "[Panel] Contenido/[Panel] Variedades Planta/[Image] Cuadro Variedades/[Text] Variedades",
            VariedadesPlantaContenido);

        Asignar(pantalla, "[Panel] Variedades/[Text] Titulo", VariedadesTitulo);
        Asignar(pantalla, "[Panel] Variedades/[Text] Variedades", BannerContenido);

        Transform mapa = pantalla.Find("[Panel] Contenido/[Panel] Mapa");
        if (mapa != null) mapa.gameObject.SetActive(true);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return "Detalle Alta radiación: textos oficiales aplicados.";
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
}
