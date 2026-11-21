using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Agrega la entrada escalonada (Anima DG) de las 7 plantas de la pantalla final
/// de Target 1 y el handler que revela cada etiqueta al terminar su planta.
/// Idempotente: se puede correr varias veces.
/// </summary>
public static class BuildTarget1PlantAnimations
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";
    private const string ScreenPath = "[Screen] Beneficio Presente Final";
    private const string ContentPath = "[Screen] Beneficio Presente Final/[Panel] Contenido";
    private const string HandlerName = "[Handler] Animacion Beneficio Final";

    private const int Plantas = 7;
    private const float RetardoInicial = 0.3f;
    private const float PasoRetardo = 0.26f;
    private const float DuracionPlanta = 0.55f;

    public static string Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            throw new System.Exception($"Active scene is '{scene.path}', expected '{ScenePath}'.");

        GameObject panelObject = FindPanel("[Panel] Target 1");
        if (panelObject == null) throw new System.Exception("[Panel] Target 1 no encontrado.");

        Transform panel = panelObject.transform;

        Transform screen = panel.Find(ScreenPath);
        if (screen == null) throw new System.Exception(ScreenPath + " no encontrado.");

        Transform content = panel.Find(ContentPath);
        if (content == null) throw new System.Exception(ContentPath + " no encontrado.");

        Transform anterior = screen.Find(HandlerName);
        if (anterior != null)
            Object.DestroyImmediate(anterior.gameObject);

        List<AnimationUIController> plantas = new List<AnimationUIController>();
        List<CanvasGroup> etiquetas = new List<CanvasGroup>();

        for (int i = 1; i <= Plantas; i++)
        {
            Transform planta = content.Find("[Image] Planta " + i);
            Transform etiqueta = content.Find("[Image] Etiqueta " + i);

            if (planta == null) throw new System.Exception("[Image] Planta " + i + " no encontrada.");
            if (etiqueta == null) throw new System.Exception("[Image] Etiqueta " + i + " no encontrada.");

            AnimationUIController controller = planta.GetComponent<AnimationUIController>();
            if (controller == null)
                controller = planta.gameObject.AddComponent<AnimationUIController>();

            ConfigurarAnima(controller, i - 1);

            CanvasGroup group = etiqueta.GetComponent<CanvasGroup>();
            if (group == null)
                group = etiqueta.gameObject.AddComponent<CanvasGroup>();

            group.alpha = 1f;
            group.interactable = false;
            group.blocksRaycasts = false;

            EditorUtility.SetDirty(controller);
            EditorUtility.SetDirty(group);

            plantas.Add(controller);
            etiquetas.Add(group);
        }

        GameObject handlerObject = new GameObject(HandlerName, typeof(RectTransform));
        handlerObject.layer = 5;
        handlerObject.transform.SetParent(screen, false);
        handlerObject.transform.SetSiblingIndex(0);

        RectTransform handlerRect = handlerObject.GetComponent<RectTransform>();
        handlerRect.anchorMin = Vector2.zero;
        handlerRect.anchorMax = Vector2.one;
        handlerRect.pivot = new Vector2(0.5f, 0.5f);
        handlerRect.offsetMin = Vector2.zero;
        handlerRect.offsetMax = Vector2.zero;
        handlerRect.anchoredPosition = Vector2.zero;
        handlerRect.localScale = Vector3.one;

        Target1FinalAnimationHandler handler = handlerObject.AddComponent<Target1FinalAnimationHandler>();

        SerializedObject serializedHandler = new SerializedObject(handler);
        SerializedProperty lista = serializedHandler.FindProperty("elementos");
        lista.arraySize = plantas.Count;

        for (int i = 0; i < plantas.Count; i++)
        {
            SerializedProperty elemento = lista.GetArrayElementAtIndex(i);
            elemento.FindPropertyRelative("planta").objectReferenceValue = plantas[i];
            elemento.FindPropertyRelative("etiqueta").objectReferenceValue = etiquetas[i];
        }

        serializedHandler.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(handler);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return $"Animacion escalonada lista: {plantas.Count} plantas + {etiquetas.Count} etiquetas + handler.";
    }

    private static void ConfigurarAnima(AnimationUIController controller, int indice)
    {
        SerializedObject serialized = new SerializedObject(controller);
        SerializedProperty lista = serialized.FindProperty("listAux");

        if (lista == null) throw new System.Exception("No se encontro listAux en AnimationUIController.");

        lista.arraySize = 1;

        SerializedProperty aux = lista.GetArrayElementAtIndex(0);
        aux.FindPropertyRelative("displayScale").boolValue = true;
        aux.FindPropertyRelative("targetScale").vector3Value = Vector3.one;
        aux.FindPropertyRelative("displayFade").boolValue = true;
        aux.FindPropertyRelative("applyOnCanvasGroup").boolValue = false;
        aux.FindPropertyRelative("fadeTarget").floatValue = 1f;
        aux.FindPropertyRelative("timeAnimation").floatValue = DuracionPlanta;
        aux.FindPropertyRelative("delay").floatValue = RetardoInicial + indice * PasoRetardo;
        aux.FindPropertyRelative("animationCurve").enumValueIndex = (int)DG.Tweening.Ease.OutBack;
        aux.FindPropertyRelative("loops").intValue = 0;
        aux.FindPropertyRelative("playOnAwake").boolValue = false;
        aux.FindPropertyRelative("display").boolValue = true;

        serialized.FindProperty("useTimeScale").boolValue = true;
        serialized.FindProperty("rewindOnDisable").boolValue = true;

        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static GameObject FindPanel(string name)
    {
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == name && t.parent != null && t.parent.name == "Canvas (Holobox)")
                return t.gameObject;
        return null;
    }
}
