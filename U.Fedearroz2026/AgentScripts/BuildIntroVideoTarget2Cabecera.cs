using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Copia el cuadro superior y el banner de la intro del Target 2 dentro de
/// [Screen] Intro Video Target 2, reemplazando el titulo "Bienvenido".
/// </summary>
public static class BuildIntroVideoTarget2Cabecera
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";

    public static string Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            throw new System.Exception($"Active scene is '{scene.path}', expected '{ScenePath}'.");

        Transform panel = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "[Panel] Target 2") { panel = t; break; }

        if (panel == null) throw new System.Exception("[Panel] Target 2 no encontrado.");

        Transform intro = panel.Find("[Screen] Intro Target 2");
        Transform video = panel.Find("[Screen] Intro Video Target 2");
        if (intro == null) throw new System.Exception("[Screen] Intro Target 2 no encontrado.");
        if (video == null) throw new System.Exception("[Screen] Intro Video Target 2 no encontrado.");

        Transform cabecera = intro.Find("[Panel] Titulo");
        Transform banner = intro.Find("[Panel] Dato");
        if (cabecera == null || banner == null)
            throw new System.Exception("Faltan [Panel] Titulo o [Panel] Dato en la intro.");

        Transform contenido = video.Find("[Panel] Contenido");
        if (contenido == null) throw new System.Exception("[Panel] Contenido no encontrado en el video.");

        // Quitar el titulo "Bienvenido" y copias previas si se vuelve a ejecutar.
        Eliminar(contenido, "[Image] Cuadro Titulo");
        Eliminar(contenido, "[Panel] Titulo");
        Eliminar(contenido, "[Panel] Dato");

        Transform copiaTitulo = Object.Instantiate(cabecera.gameObject, contenido, false).transform;
        copiaTitulo.name = "[Panel] Titulo";
        copiaTitulo.gameObject.SetActive(true);

        Transform copiaBanner = Object.Instantiate(banner.gameObject, contenido, false).transform;
        copiaBanner.name = "[Panel] Dato";
        copiaBanner.gameObject.SetActive(true);

        // El boton VOLVER queda encima de todo.
        Transform volver = contenido.Find("[Button] Volver");
        if (volver != null) volver.SetAsLastSibling();

        // El script del video mantiene el titulo del cuadro superior.
        IntroTarget2Video control = video.GetComponent<IntroTarget2Video>();
        if (control != null)
        {
            TMP_Text nuevoTitulo = copiaTitulo.Find("[Text] Titulo")?.GetComponent<TMP_Text>();
            if (nuevoTitulo == null) throw new System.Exception("[Text] Titulo no encontrado en la copia.");

            SerializedObject so = new SerializedObject(control);
            so.FindProperty("titulo").objectReferenceValue = nuevoTitulo;
            so.FindProperty("tituloTexto").stringValue = "BENEFICIO FUTURO";
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(control);
        }

        EditorUtility.SetDirty(contenido);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return "Intro Video Target 2: cuadro superior y banner copiados de la intro.";
    }

    private static void Eliminar(Transform padre, string nombre)
    {
        Transform hijo = padre.Find(nombre);
        if (hijo != null) Object.DestroyImmediate(hijo.gameObject);
    }
}
