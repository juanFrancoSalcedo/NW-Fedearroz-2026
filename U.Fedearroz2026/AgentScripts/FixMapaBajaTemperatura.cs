using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// El panel del mapa de Baja temperatura habia quedado inactivo, por eso el mapa
/// final de la animacion nunca se veia. Lo vuelve a dejar activo.
/// </summary>
public static class FixMapaBajaTemperatura
{
    public static string Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != "Assets/Level/Scenes/Holobox.unity")
            throw new System.Exception("Abre Holobox.unity antes de ejecutar.");

        Transform pantalla = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "[Screen] Detalle Baja Temperatura") { pantalla = t; break; }

        if (pantalla == null) throw new System.Exception("Sin pantalla Baja temperatura.");

        Transform mapa = pantalla.Find("[Panel] Contenido/[Panel] Mapa");
        if (mapa == null) throw new System.Exception("Sin [Panel] Mapa.");

        mapa.gameObject.SetActive(true);
        pantalla.gameObject.SetActive(false);

        // Estado limpio: el Target 2 se activa desde el juego, no en la escena.
        Transform target = pantalla.parent;
        if (target != null) target.gameObject.SetActive(false);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return "Mapa de Baja temperatura activado.";
    }
}
