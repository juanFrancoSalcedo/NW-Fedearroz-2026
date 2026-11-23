using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Deja la fila REINICIAR + SALTAR en la intro del Target 2 y en su video.
/// En la intro: REINICIAR reinicia la animacion y SALTAR pasa al video.
/// En el video: REINICIAR vuelve a la animacion y SALTAR pasa al menu.
/// </summary>
public static class BuildBotonesIntroTarget2
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";

    private static readonly Vector2 PosReiniciar = new Vector2(-255f, -877f);
    private static readonly Vector2 PosSaltar = new Vector2(245f, -877f);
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
        Transform video = panel.Find("[Screen] Intro Video Target 2");
        Transform detalle = panel.Find("[Screen] Detalle Alta Temperatura");
        if (intro == null) throw new System.Exception("[Screen] Intro Target 2 no encontrado.");
        if (video == null) throw new System.Exception("[Screen] Intro Video Target 2 no encontrado.");
        if (detalle == null) throw new System.Exception("[Screen] Detalle Alta Temperatura no encontrado.");

        Transform plantilla = detalle.Find("[Button] Reiniciar");
        if (plantilla == null) throw new System.Exception("[Button] Reiniciar no encontrado (plantilla).");

        ManagerTargetTwo manager = Object.FindFirstObjectByType<ManagerTargetTwo>(FindObjectsInactive.Include);
        if (manager == null) throw new System.Exception("ManagerTargetTwo no encontrado.");

        IntroTarget2Video controlVideo = video.GetComponent<IntroTarget2Video>();
        if (controlVideo == null) throw new System.Exception("IntroTarget2Video no encontrado.");

        // Intro: REINICIAR + SALTAR
        Crear(intro, plantilla, "[Button] Reiniciar", "REINICIAR", PosReiniciar, manager.ReiniciarSecuencia);
        Crear(intro, plantilla, "[Button] Saltar", "SALTAR", PosSaltar, manager.SaltarSecuencia);

        // Video: reemplaza VOLVER por la misma fila de dos botones.
        Transform contenido = video.Find("[Panel] Contenido");
        if (contenido == null) throw new System.Exception("[Panel] Contenido no encontrado en el video.");

        Transform volver = contenido.Find("[Button] Volver");
        if (volver != null) Object.DestroyImmediate(volver.gameObject);

        Crear(contenido, plantilla, "[Button] Reiniciar", "REINICIAR", PosReiniciar, manager.ReiniciarSecuencia);
        Crear(contenido, plantilla, "[Button] Saltar", "SALTAR", PosSaltar, controlVideo.MostrarMenu);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        return "Intro y video Target 2: REINICIAR + SALTAR configurados.";
    }

    private static void Crear(Transform padre, Transform plantilla, string nombre, string etiqueta,
        Vector2 posicion, UnityAction accion)
    {
        Transform anterior = padre.Find(nombre);
        if (anterior != null)
            Object.DestroyImmediate(anterior.gameObject);

        GameObject copia = Object.Instantiate(plantilla.gameObject, padre, false);
        copia.name = nombre;
        copia.SetActive(true);
        copia.transform.SetAsLastSibling();

        RectTransform rt = copia.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = Tamano;
        rt.anchoredPosition = posicion;
        rt.localScale = Vector3.one;
        rt.localEulerAngles = Vector3.zero;

        Button boton = copia.GetComponent<Button>();
        boton.transition = Selectable.Transition.None;
        boton.interactable = true;
        boton.targetGraphic = copia.GetComponent<Image>();

        for (int i = boton.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(boton.onClick, i);

        UnityEventTools.AddVoidPersistentListener(boton.onClick, accion);

        Transform label = copia.transform.Find("[Text] Label");
        if (label == null) throw new System.Exception("[Text] Label no encontrado en " + nombre + ".");

        TMP_Text texto = label.GetComponent<TMP_Text>();
        if (texto == null) throw new System.Exception("TMP_Text no encontrado en " + nombre + ".");

        texto.text = etiqueta;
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
    }
}
