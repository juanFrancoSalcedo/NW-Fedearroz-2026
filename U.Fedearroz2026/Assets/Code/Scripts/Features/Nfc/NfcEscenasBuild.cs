using System.Collections.Generic;
using System.IO;
using UnityEngine.SceneManagement;

/// <summary>
/// Escenas habilitadas en Build Settings, para el selector de los botones que cambian de escena.
/// Se usa igual que en B_Extension (atributo ListToEnumEditor), pero sin depender de SceneLoader.
/// </summary>
public static class NfcEscenasBuild
{
    public static readonly List<string> listScenes = new List<string>();

    public static void Refrescar()
    {
        listScenes.Clear();

#if UNITY_EDITOR
        foreach (UnityEditor.EditorBuildSettingsScene escena in UnityEditor.EditorBuildSettings.scenes)
        {
            if (!escena.enabled)
                continue;

            string nombre = Path.GetFileNameWithoutExtension(escena.path);
            if (!string.IsNullOrEmpty(nombre) && !listScenes.Contains(nombre))
                listScenes.Add(nombre);
        }
#else
        int total = SceneManager.sceneCountInBuildSettings;
        for (int i = 0; i < total; i++)
        {
            string nombre = Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i));
            if (!string.IsNullOrEmpty(nombre) && !listScenes.Contains(nombre))
                listScenes.Add(nombre);
        }
#endif
    }
}
