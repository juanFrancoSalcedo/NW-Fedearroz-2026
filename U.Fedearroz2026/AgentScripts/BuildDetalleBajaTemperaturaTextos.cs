using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Textos oficiales del detalle 2.1 Baja temperatura.
/// </summary>
public static class BuildDetalleBajaTemperaturaTextos
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";

    private const string Titulo = "BAJA TEMPERATURA:";

    private const string Descripcion =
        "El frío alarga el ciclo:\n" +
        "Genética más vigorosa en crecimiento.";

    private const string VariedadesTitulo = "Variedades recomendadas";

    private const string VariedadesPlantaContenido = "Fedearroz Ibis CL ·\nFL Fedearroz Itagua";

    private const string BannerContenido = "Zona Llanos";

    public static string Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            throw new System.Exception($"Active scene is '{scene.path}', expected '{ScenePath}'.");

        Transform pantalla = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "[Screen] Detalle Baja Temperatura") { pantalla = t; break; }

        if (pantalla == null) throw new System.Exception("[Screen] Detalle Baja Temperatura no encontrado.");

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

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return "Detalle Baja temperatura: textos oficiales aplicados.";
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
