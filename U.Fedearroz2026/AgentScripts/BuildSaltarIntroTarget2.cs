using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Agrega a la intro del Target 2 un boton SALTAR (abajo a la derecha, mismo estilo
/// que el REINICIAR de los detalles) que corta la animacion y pasa al video.
/// </summary>
public static class BuildSaltarIntroTarget2
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";
    private const string Nombre = "[Button] Saltar";

    private static readonly Vector2 Posicion = new Vector2(245f, -877f);
    private static readonly Vector2 Tamano = new Vector2(310f, 82f);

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
        Transform detalle = panel.Find("[Screen] Detalle Alta Temperatura");
        if (intro == null) throw new System.Exception("[Screen] Intro Target 2 no encontrado.");
        if (detalle == null) throw new System.Exception("[Screen] Detalle Alta Temperatura no encontrado.");

        Transform plantilla = detalle.Find("[Button] Reiniciar");
        if (plantilla == null) throw new System.Exception("[Button] Reiniciar no encontrado (plantilla).");

        ManagerTargetTwo manager = Object.FindFirstObjectByType<ManagerTargetTwo>(FindObjectsInactive.Include);
        if (manager == null) throw new System.Exception("ManagerTargetTwo no encontrado.");

        Transform anterior = intro.Find(Nombre);
        if (anterior != null)
            Object.DestroyImmediate(anterior.gameObject);

        GameObject copia = Object.Instantiate(plantilla.gameObject, intro, false);
        copia.name = Nombre;
        copia.SetActive(true);
        copia.transform.SetAsLastSibling();

        RectTransform rt = copia.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = Tamano;
        rt.anchoredPosition = Posicion;
        rt.localScale = Vector3.one;
        rt.localEulerAngles = Vector3.zero;

        Button boton = copia.GetComponent<Button>();
        boton.transition = Selectable.Transition.None;
        boton.interactable = true;
        boton.targetGraphic = copia.GetComponent<Image>();

        for (int i = boton.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(boton.onClick, i);

        UnityEventTools.AddVoidPersistentListener(boton.onClick, manager.SaltarSecuencia);

        Transform label = copia.transform.Find("[Text] Label");
        if (label == null) throw new System.Exception("[Text] Label no encontrado.");

        TMP_Text texto = label.GetComponent<TMP_Text>();
        if (texto == null) throw new System.Exception("TMP_Text no encontrado en el label.");

        texto.text = "SALTAR";
        texto.alignment = TextAlignmentOptions.Center;
        texto.raycastTarget = false;

        CanvasGroup grupo = copia.GetComponent<CanvasGroup>();
        if (grupo != null)
        {
            grupo.alpha = 1f;
            grupo.interactable = true;
            grupo.blocksRaycasts = true;
        }

        EditorUtility.SetDirty(boton);
        EditorUtility.SetDirty(texto);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return "Intro Target 2: boton SALTAR agregado abajo a la derecha.";
    }
}
