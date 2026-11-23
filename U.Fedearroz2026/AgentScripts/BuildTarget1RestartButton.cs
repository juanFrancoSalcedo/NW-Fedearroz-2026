using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Agrega el boton de reinicio a la pantalla final de Target 1.
/// Se muestra al terminar la animacion de plantas/etiquetas y vuelve a reproducir la secuencia.
/// Idempotente: se puede correr varias veces.
/// </summary>
public static class BuildTarget1RestartButton
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";
    private const string RestartName = "[Button] Reiniciar";

    // Fila que ocupaban los botones del selector, centrada.
    private const float X = 385f;
    private const float Y = 1449f;
    private const float W = 310f;
    private const float H = 82f;

    public static string Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            throw new System.Exception($"Active scene is '{scene.path}', expected '{ScenePath}'.");

        Transform panel = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "[Panel] Target 1" && t.parent != null && t.parent.name == "Canvas (Holobox)") { panel = t; break; }

        if (panel == null) throw new System.Exception("[Panel] Target 1 no encontrado.");

        Transform final = panel.Find("[Screen] Beneficio Presente Final");
        if (final == null) throw new System.Exception("[Screen] Beneficio Presente Final no encontrado.");

        // Plantilla: el boton existente o, si ya se quito el selector, el boton de beneficio.
        Transform anterior = final.Find(RestartName);
        Transform selector = final.Find("[Panel] Selector");
        Transform source = anterior != null
            ? anterior
            : selector != null ? selector.Find("[Button] Beneficio presente") : null;

        if (source == null) throw new System.Exception("No se encontro plantilla para el boton de reinicio.");

        ManagerTargetOne manager = Object.FindFirstObjectByType<ManagerTargetOne>(FindObjectsInactive.Include);
        if (manager == null) throw new System.Exception("ManagerTargetOne no encontrado.");

        GameObject copy = Object.Instantiate(source.gameObject, final, false);

        if (anterior != null)
            Object.DestroyImmediate(anterior.gameObject);
        copy.name = RestartName;
        copy.SetActive(true);
        copy.transform.SetAsLastSibling();

        // El attendant base no hace nada aqui.
        B_Extensions.BaseButtonAttendant attendant = copy.GetComponent<B_Extensions.BaseButtonAttendant>();
        if (attendant != null)
            Object.DestroyImmediate(attendant);

        RectTransform rect = copy.GetComponent<RectTransform>();
        Place(rect, X, Y, W, H);

        Button button = copy.GetComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.interactable = true;
        button.targetGraphic = copy.GetComponent<Image>();

        for (int i = button.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(button.onClick, i);

        UnityEventTools.AddVoidPersistentListener(button.onClick, manager.ReiniciarSecuencia);

        // Etiqueta
        Transform label = copy.transform.Find("[Text] Label");
        if (label != null)
        {
            TMPro.TextMeshProUGUI text = label.GetComponent<TMPro.TextMeshProUGUI>();
            if (text != null)
            {
                text.text = "REINICIAR";
                text.alignment = TMPro.TextAlignmentOptions.Center;
                text.raycastTarget = false;
                EdgeInsets(text.rectTransform);
            }
        }

        CanvasGroup group = copy.GetComponent<CanvasGroup>();
        if (group == null)
            group = copy.AddComponent<CanvasGroup>();

        group.alpha = 1f;
        group.interactable = true;
        group.blocksRaycasts = true;

        Target1FinalAnimationHandler handler = final
            .Find("[Handler] Animacion Beneficio Final")?
            .GetComponent<Target1FinalAnimationHandler>();

        if (handler == null) throw new System.Exception("Target1FinalAnimationHandler no encontrado.");

        SerializedObject serializedHandler = new SerializedObject(handler);
        serializedHandler.FindProperty("botonReiniciar").objectReferenceValue = group;
        serializedHandler.ApplyModifiedPropertiesWithoutUndo();

        EditorUtility.SetDirty(button);
        EditorUtility.SetDirty(group);
        EditorUtility.SetDirty(handler);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return "Boton de reinicio creado y conectado a ManagerTargetOne.ReiniciarSecuencia.";
    }

    private static void EdgeInsets(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = new Vector2(12f, 0f);
        rect.offsetMax = new Vector2(-12f, 0f);
        rect.anchoredPosition = Vector2.zero;
        rect.localScale = Vector3.one;
    }

    private static void Place(RectTransform rt, float x, float y, float width, float height)
    {
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(width, height);
        rt.anchoredPosition = new Vector2(x + width * 0.5f - 540f, 960f - y - height * 0.5f);
        rt.localScale = Vector3.one;
        rt.localEulerAngles = Vector3.zero;
    }
}
