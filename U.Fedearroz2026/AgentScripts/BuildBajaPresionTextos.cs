using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Textos oficiales de Baja presion de enfermedades y banner inferior de zonas.
/// </summary>
public static class BuildBajaPresionTextos
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";

    private const string Titulo = "BAJA PRESIÓN DE ENFERMEDADES:";

    private const string Descripcion =
        "Un ambiente limpio\n" +
        "Un cultivo sano y productivo";

    private const string VariedadesTitulo = "Variedades recomendadas";

    private const string VariedadesContenido = "Todas las variedades Fedearroz";

    private const string BannerContenido = "País";

    public static string Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            throw new System.Exception($"Active scene is '{scene.path}', expected '{ScenePath}'.");

        Transform panel = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "[Panel] Target 2") { panel = t; break; }

        if (panel == null) throw new System.Exception("[Panel] Target 2 no encontrado.");

        Transform baja = panel.Find("[Screen] Detalle Baja Presión de Enfermedades");
        Transform alta = panel.Find("[Screen] Detalle Alta Presión de Enfermedades");
        if (baja == null) throw new System.Exception("Sin detalle de Baja presión.");
        if (alta == null) throw new System.Exception("Sin detalle de Alta presión (plantilla del banner).");

        Asignar(baja, "[Panel] Titulo/[Text] Titulo", Titulo);
        Asignar(baja, "[Panel] Titulo/[Text] Descripcion", Descripcion);

        Transform cuadro = baja.Find("[Panel] Contenido/[Panel] Variedades Planta/[Image] Cuadro Variedades");
        if (cuadro == null) throw new System.Exception("Sin panel de variedades.");

        Asignar(cuadro, "[Text] Titulo", VariedadesTitulo);
        Asignar(cuadro, "[Text] Variedades", VariedadesContenido);

        Transform contenido = baja.Find("[Panel] Contenido");
        Transform banner = baja.Find("[Panel] Variedades");

        if (banner == null)
        {
            Transform plantilla = alta.Find("[Panel] Variedades");
            if (plantilla == null) throw new System.Exception("Sin banner de plantilla en Alta presión.");

            GameObject copia = Object.Instantiate(plantilla.gameObject, baja, false);
            copia.name = "[Panel] Variedades";
            copia.SetActive(true);
            banner = copia.transform;

            if (contenido != null)
                banner.SetSiblingIndex(contenido.GetSiblingIndex() + 1);
        }

        Asignar(banner, "[Text] Titulo", VariedadesTitulo);
        Asignar(banner, "[Text] Variedades", BannerContenido);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return "Baja presión de enfermedades: textos y banner aplicados.";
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
