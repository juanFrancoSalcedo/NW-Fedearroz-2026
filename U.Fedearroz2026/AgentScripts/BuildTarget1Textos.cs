using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Coloca los textos oficiales del Target 1 en el cuadro de arriba (título + variedades)
/// y en el cuadro de abajo (diversidad conservada).
/// </summary>
public static class BuildTarget1Textos
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";

    private const string Titulo = "BENEFICIO PRESENTE";

    private const string Descripcion =
        "Lo que hoy aporta la diversidad\n" +
        "Variedades Fedearroz que hoy llegan al agricultor y a su mesa.";

    private const string Banner = "Diversidad útil del arroz conservada.";

    public static string Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            throw new System.Exception($"Active scene is '{scene.path}', expected '{ScenePath}'.");

        Transform panel = Buscar("[Panel] Target 1");
        if (panel == null) throw new System.Exception("[Panel] Target 1 no encontrado.");

        int titulos = 0;
        int descripciones = 0;
        int banners = 0;

        // Cuadro de arriba: [Panel] Titulo / [Panel] Beneficio Presente
        foreach (Transform t in panel.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == "[Text] Titulo")
            {
                TMP_Text texto = t.GetComponent<TMP_Text>();
                if (texto == null) continue;

                texto.text = Titulo;
                EditorUtility.SetDirty(texto);
                titulos++;
            }
            else if (t.name == "[Text] Descripcion")
            {
                TMP_Text texto = t.GetComponent<TMP_Text>();
                if (texto == null) continue;

                texto.text = Descripcion;
                EditorUtility.SetDirty(texto);
                descripciones++;
            }
            else if (t.name == "[Text] Tipos de arroz")
            {
                TMP_Text texto = t.GetComponent<TMP_Text>();
                if (texto == null) continue;

                texto.text = Banner;
                EditorUtility.SetDirty(texto);
                banners++;
            }
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return $"Target 1 textos oficiales: titulos={titulos}, descripciones={descripciones}, banners={banners}";
    }

    private static Transform Buscar(string nombre)
    {
        foreach (GameObject raiz in SceneManager.GetActiveScene().GetRootGameObjects())
            foreach (Transform t in raiz.GetComponentsInChildren<Transform>(true))
                if (t.name == nombre) return t;

        return null;
    }
}
