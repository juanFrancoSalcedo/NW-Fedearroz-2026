using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Quita los botones "Beneficio presente" / "Beneficio futuro" de las pantallas
/// del Target 1 y centra el boton REINICIAR en esa fila.
/// </summary>
public static class BuildTarget1SinSelector
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";

    private static readonly Vector2 PosicionReiniciar = new Vector2(0f, -530f);

    public static string Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            throw new System.Exception($"Active scene is '{scene.path}', expected '{ScenePath}'.");

        Transform panel = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "[Panel] Target 1") { panel = t; break; }

        if (panel == null) throw new System.Exception("[Panel] Target 1 no encontrado.");

        int selectores = 0;

        foreach (string nombrePantalla in new[] { "[Screen] Holobox Target 1", "[Screen] Beneficio Presente Final" })
        {
            Transform pantalla = panel.Find(nombrePantalla);
            if (pantalla == null) continue;

            Transform selector = pantalla.Find("[Panel] Selector");
            if (selector == null) continue;

            Object.DestroyImmediate(selector.gameObject);
            selectores++;
        }

        Transform final = panel.Find("[Screen] Beneficio Presente Final");
        if (final == null) throw new System.Exception("[Screen] Beneficio Presente Final no encontrado.");

        Transform reiniciar = final.Find("[Button] Reiniciar");
        if (reiniciar == null) throw new System.Exception("[Button] Reiniciar no encontrado.");

        RectTransform rect = (RectTransform)reiniciar;
        rect.anchoredPosition = PosicionReiniciar;
        rect.localScale = Vector3.one;
        rect.localEulerAngles = Vector3.zero;

        EditorUtility.SetDirty(rect);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return $"Target 1 sin selector: {selectores} panel(es) quitados, REINICIAR centrado en {PosicionReiniciar}.";
    }
}
