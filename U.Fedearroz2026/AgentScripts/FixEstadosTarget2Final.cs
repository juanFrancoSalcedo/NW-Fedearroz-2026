using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Deja el Target 2 apagado en la escena y con los paneles internos en su estado inicial.
/// </summary>
public static class FixEstadosTarget2Final
{
    public static string Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != "Assets/Level/Scenes/Holobox.unity")
            throw new System.Exception("Abre Holobox.unity antes de ejecutar.");

        Transform panel = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "[Panel] Target 2") { panel = t; break; }

        if (panel == null) throw new System.Exception("Sin Target 2.");

        foreach (Transform pantalla in panel)
        {
            if (!pantalla.name.StartsWith("[Screen]")) continue;

            pantalla.gameObject.SetActive(false);

            Transform mapa = pantalla.Find("[Panel] Contenido/[Panel] Mapa");
            if (mapa != null) mapa.gameObject.SetActive(true);

            Transform variedadesCard = pantalla.Find("[Panel] Contenido/[Panel] Variedades Planta");
            if (variedadesCard != null) variedadesCard.gameObject.SetActive(false);
        }

        panel.gameObject.SetActive(false);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return "Target 2 y detalles apagados; mapas activos; tarjetas de variedades ocultas.";
    }
}
