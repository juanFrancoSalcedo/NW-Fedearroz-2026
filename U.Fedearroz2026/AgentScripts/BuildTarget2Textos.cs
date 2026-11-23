using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Coloca los textos oficiales de la primera animacion del Target 2:
/// cuadro superior "BENEFICIO FUTURO" + descripcion y banner inferior.
/// </summary>
public static class BuildTarget2Textos
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";

    private const string Titulo = "BENEFICIO FUTURO";

    private const string Descripcion =
        "Lo que mañana hará posible la diversidad:\n" +
        "conservamos hoy el alimento del mañana.";

    private const string Banner = "Más de 7.000 tipos de arroz conservados";

    public static string Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            throw new System.Exception($"Active scene is '{scene.path}', expected '{ScenePath}'.");

        Transform panel = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "[Panel] Target 2") { panel = t; break; }

        if (panel == null) throw new System.Exception("[Panel] Target 2 no encontrado.");

        Transform menu = panel.Find("[Screen] Holobox Target 2");
        if (menu == null) throw new System.Exception("[Screen] Holobox Target 2 no encontrado.");

        Transform menuTitulo = menu.Find("[Panel] Beneficio Presente");
        Transform menuDato = menu.Find("[Panel] Dato");
        if (menuTitulo == null) throw new System.Exception("[Panel] Beneficio Presente no encontrado.");
        if (menuDato == null) throw new System.Exception("[Panel] Dato no encontrado.");

        AplicarTextos(menuTitulo, menuDato, "menu");

        Transform intro = panel.Find("[Screen] Intro Target 2");
        if (intro == null) throw new System.Exception("[Screen] Intro Target 2 no encontrado.");

        Transform introTitulo = intro.Find("[Panel] Titulo");
        Transform introDato = intro.Find("[Panel] Dato");

        if (introTitulo == null)
        {
            GameObject copia = Object.Instantiate(menuTitulo.gameObject, intro, false);
            copia.name = "[Panel] Titulo";
            copia.SetActive(true);
            copia.transform.SetAsLastSibling();
            introTitulo = copia.transform;
        }

        if (introDato == null)
        {
            GameObject copia = Object.Instantiate(menuDato.gameObject, intro, false);
            copia.name = "[Panel] Dato";
            copia.SetActive(true);
            copia.transform.SetAsLastSibling();
            introDato = copia.transform;
        }

        AplicarTextos(introTitulo, introDato, "intro");

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return "Target 2: cabecera 'BENEFICIO FUTURO' aplicada a la intro y al menu.";
    }

    private static void AplicarTextos(Transform titulo, Transform dato, string etiqueta)
    {
        TMP_Text textoTitulo = titulo.Find("[Text] Titulo")?.GetComponent<TMP_Text>();
        TMP_Text textoDescripcion = titulo.Find("[Text] Descripcion")?.GetComponent<TMP_Text>();
        TMP_Text textoBanner = dato.Find("[Text] Tipos de arroz")?.GetComponent<TMP_Text>();

        if (textoTitulo == null || textoDescripcion == null || textoBanner == null)
            throw new System.Exception("Faltan textos en la cabecera del " + etiqueta + ".");

        textoTitulo.text = Titulo;
        textoDescripcion.text = Descripcion;
        textoBanner.text = Banner;

        EditorUtility.SetDirty(textoTitulo);
        EditorUtility.SetDirty(textoDescripcion);
        EditorUtility.SetDirty(textoBanner);
    }
}
