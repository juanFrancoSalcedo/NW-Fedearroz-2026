using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Monta la intro del Target 2: los 4 marcos holográficos hacen la misma órbita que
/// los contenedores del Target 1 y, al terminar, aparece el menú de opciones.
/// Idempotente.
/// </summary>
public static class BuildIntroTarget2
{
    private const string ScenePath = "Assets/Level/Scenes/Holobox.unity";
    private const string RaySprite = "Assets/Art/2D/UI/Holobox/Ray light.png";

    private static readonly string[] Marcos =
    {
        "Assets/Art/2D/UI/Holobox/Cuadrícula 2x2 de marcos holográficos Fedearroz 1.png",
        "Assets/Art/2D/UI/Holobox/Cuadrícula 2x2 de marcos holográficos Fedearroz 2.png",
        "Assets/Art/2D/UI/Holobox/Cuadrícula 2x2 de marcos holográficos Fedearroz 3.png",
        "Assets/Art/2D/UI/Holobox/Cuadrícula 2x2 de marcos holográficos Fedearroz 4.png"
    };

    public static string Run()
    {
        Scene escena = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        Transform panelTarget = null;
        foreach (var raiz in escena.GetRootGameObjects())
            foreach (var t in raiz.GetComponentsInChildren<Transform>(true))
                if (t.name == "[Panel] Target 2" && t.parent != null && t.parent.name == "Canvas (Holobox)")
                {
                    panelTarget = t;
                    break;
                }

        if (panelTarget == null) throw new System.Exception("[Panel] Target 2 no encontrado.");

        Transform pantallaMenu = null;
        foreach (Transform hijo in panelTarget)
            if (hijo.name == "[Screen] Holobox Target 2") { pantallaMenu = hijo; break; }

        if (pantallaMenu == null) throw new System.Exception("[Screen] Holobox Target 2 no encontrado.");

        Transform carpetaManagers = null;
        foreach (var raiz in escena.GetRootGameObjects())
            foreach (var t in raiz.GetComponentsInChildren<Transform>(true))
                if (t.name == "[Folder:Managers]") { carpetaManagers = t; break; }

        if (carpetaManagers == null) throw new System.Exception("[Folder:Managers] no encontrado.");

        Sprite raySprite = AssetDatabase.LoadAssetAtPath<Sprite>(RaySprite);
        if (raySprite == null) throw new System.Exception("No se pudo cargar Ray light.png");

        // Limpieza (idempotente)
        Transform viejoIntro = panelTarget.Find("[Screen] Intro Target 2");
        if (viejoIntro != null) UnityEngine.Object.DestroyImmediate(viejoIntro.gameObject);

        Transform viejoManager = carpetaManagers.Find("[Manager] Target 2");
        if (viejoManager != null) UnityEngine.Object.DestroyImmediate(viejoManager.gameObject);

        // ---------------- Pantalla de intro ----------------
        GameObject introGo = new GameObject("[Screen] Intro Target 2", typeof(RectTransform));
        introGo.layer = 5;
        introGo.transform.SetParent(panelTarget, false);
        introGo.transform.SetAsFirstSibling();

        RectTransform introRt = (RectTransform)introGo.transform;
        introRt.anchorMin = Vector2.zero;
        introRt.anchorMax = Vector2.one;
        introRt.offsetMin = Vector2.zero;
        introRt.offsetMax = Vector2.zero;
        introRt.anchoredPosition = Vector2.zero;
        introRt.localScale = Vector3.one;

        // Rayo
        GameObject rayoGo = new GameObject("[Image] Rayo Luz",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
        rayoGo.layer = 5;
        rayoGo.transform.SetParent(introGo.transform, false);

        Image rayoImg = rayoGo.GetComponent<Image>();
        rayoImg.sprite = raySprite;
        rayoImg.color = Color.white;
        rayoImg.raycastTarget = false;

        RectTransform rayoRt = (RectTransform)rayoGo.transform;
        rayoRt.anchorMin = new Vector2(0.5f, 0.5f);
        rayoRt.anchorMax = new Vector2(0.5f, 0.5f);
        rayoRt.pivot = new Vector2(0.5f, 0.5f);
        rayoRt.sizeDelta = new Vector2(980f, 1338f);
        rayoRt.anchoredPosition = Vector2.zero;
        rayoRt.localScale = Vector3.one;

        CanvasGroup rayoGrupo = rayoGo.GetComponent<CanvasGroup>();
        rayoGrupo.alpha = 0f;
        rayoGrupo.interactable = false;
        rayoGrupo.blocksRaycasts = false;

        // Marcos
        List<RectTransform> objetos = new List<RectTransform>();

        for (int i = 0; i < Marcos.Length; i++)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Marcos[i]);
            if (sprite == null) throw new System.Exception("No se pudo cargar " + Marcos[i]);

            GameObject marco = new GameObject("[Image] Marco " + (i + 1),
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
            marco.layer = 5;
            marco.transform.SetParent(introGo.transform, false);

            Image img = marco.GetComponent<Image>();
            img.sprite = sprite;
            img.color = Color.white;
            img.raycastTarget = false;

            RectTransform rt = (RectTransform)marco.transform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(240f, 238f);
            rt.anchoredPosition = Vector2.zero;
            rt.localScale = Vector3.one;

            CanvasGroup grupo = marco.GetComponent<CanvasGroup>();
            grupo.alpha = 0f;
            grupo.interactable = false;
            grupo.blocksRaycasts = false;

            objetos.Add(rt);
            EditorUtility.SetDirty(img);
        }

        introGo.SetActive(false);

        // ---------------- Manager ----------------
        GameObject managerGo = new GameObject("[Manager] Target 2", typeof(ManagerTargetTwo));
        managerGo.transform.SetParent(carpetaManagers, false);

        ManagerTargetTwo manager = managerGo.GetComponent<ManagerTargetTwo>();

        SerializedObject so = new SerializedObject(manager);
        so.FindProperty("panel").objectReferenceValue = panelTarget.gameObject;
        so.FindProperty("pantallaBase").objectReferenceValue = introGo;
        so.FindProperty("pantallaFinal").objectReferenceValue = pantallaMenu.gameObject;
        so.FindProperty("rayoLuz").objectReferenceValue = rayoGrupo;

        SerializedProperty lista = so.FindProperty("objetos");
        lista.arraySize = objetos.Count;
        for (int i = 0; i < objetos.Count; i++)
            lista.GetArrayElementAtIndex(i).objectReferenceValue = objetos[i];

        so.FindProperty("centroOrbita").vector2Value = Vector2.zero;
        so.FindProperty("zInicial").floatValue = 1200f;
        so.FindProperty("zFinal").floatValue = 0f;
        so.FindProperty("radio").floatValue = 240f;
        so.FindProperty("vueltas").floatValue = 1f;
        so.FindProperty("duracion").floatValue = 4f;
        so.FindProperty("anguloInicial").floatValue = 0f;
        so.FindProperty("horario").boolValue = true;
        so.FindProperty("ease").enumValueIndex = 19;
        so.FindProperty("inicioAcomodo").floatValue = 0.55f;
        so.FindProperty("duracionFadeIn").floatValue = 0.5f;
        so.FindProperty("duracionFadeOut").floatValue = 0.5f;
        so.FindProperty("duracionRetroceso").floatValue = 3f;
        so.FindProperty("tiempoEsperaVisualizacion").floatValue = 10f;
        so.FindProperty("indiceFadeInContenedor").intValue = 1;
        so.FindProperty("indiceFadeOutContenedor").intValue = 0;
        so.FindProperty("alphaInicialContenedor").floatValue = 1f;

        so.FindProperty("rayoFadeIn").floatValue = 0.45f;
        so.FindProperty("rayoEspera").floatValue = 0.5f;
        so.FindProperty("rayoEscalaInicial").floatValue = 0.85f;
        so.FindProperty("rayoEscalaFinal").floatValue = 1.05f;
        so.FindProperty("rayoEase").enumValueIndex = 6;

        SerializedProperty posiciones = so.FindProperty("posicionesFinales");
        posiciones.arraySize = 4;
        posiciones.GetArrayElementAtIndex(0).vector2Value = new Vector2(200f, -280f);
        posiciones.GetArrayElementAtIndex(1).vector2Value = new Vector2(300f, 0f);
        posiciones.GetArrayElementAtIndex(2).vector2Value = new Vector2(-300f, 0f);
        posiciones.GetArrayElementAtIndex(3).vector2Value = new Vector2(-200f, -280f);

        so.ApplyModifiedPropertiesWithoutUndo();

        EditorUtility.SetDirty(manager);
        EditorUtility.SetDirty(rayoImg);
        EditorUtility.SetDirty(rayoGrupo);

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        AssetDatabase.SaveAssets();

        return "Intro Target 2 creada: rayo + 4 marcos + ManagerTargetTwo (mismos tiempos que Target 1)";
    }
}
