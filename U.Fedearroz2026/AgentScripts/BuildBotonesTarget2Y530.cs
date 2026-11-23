using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Sube los botones REINICIAR / VOLVER de los detalles del Target 2 a y = -530,
/// centrados verticalmente en la composicion (igual que la intro y el video).
/// </summary>
public static class BuildBotonesTarget2Y530
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";
    private const float Y = -530f;

    public static string Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            throw new System.Exception($"Active scene is '{scene.path}', expected '{ScenePath}'.");

        Transform panel = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "[Panel] Target 2") { panel = t; break; }

        if (panel == null) throw new System.Exception("[Panel] Target 2 no encontrado.");

        int movidos = 0;

        foreach (Transform pantalla in panel)
        {
            if (!pantalla.name.StartsWith("[Screen] Detalle") &&
                pantalla.name != "[Screen] Beneficio Presente") continue;

            foreach (string nombre in new[] { "[Button] Reiniciar", "[Button] Volver" })
            {
                Transform boton = pantalla.Find(nombre);
                if (boton == null) continue;

                RectTransform rt = (RectTransform)boton;
                Vector2 pos = rt.anchoredPosition;
                pos.y = Y;
                rt.anchoredPosition = pos;
                rt.localScale = Vector3.one;
                rt.localEulerAngles = Vector3.zero;

                EditorUtility.SetDirty(rt);
                movidos++;
            }
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return $"Botones Target 2 movidos a y={Y}: {movidos}.";
    }
}
