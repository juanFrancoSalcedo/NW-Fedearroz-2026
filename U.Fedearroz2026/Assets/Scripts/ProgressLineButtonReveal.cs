using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Escucha el final de una <see cref="ProgressLineTimer"/> y recién ahí activa
/// los botones indicados (con un pop simple). Al reiniciar, vuelve a ocultarlos.
/// </summary>
public class ProgressLineButtonReveal : MonoBehaviour
{
    [System.Serializable]
    public class BotonRevelado
    {
        [Tooltip("Objeto del botón que se muestra al completarse la línea.")]
        public GameObject boton;

        [Tooltip("CanvasGroup del botón, para el fade/pop. Opcional.")]
        public CanvasGroup grupo;

        [Tooltip("Button del botón. Si se asigna, al hacer click se oculta y la línea vuelve a empezar.")]
        public Button componente;

        [Tooltip("Si está activo, al hacer click en el botón se oculta y la línea vuelve a empezar.")]
        public bool reiniciarLineaAlClick = true;
    }

    [Header("Referencias")]
    [SerializeField] private ProgressLineTimer linea;
    [SerializeField] private List<BotonRevelado> botones = new List<BotonRevelado>();

    [Tooltip("Si está desactivado, los botones se ocultan al activarse y no se muestran al completarse la línea.")]
    [SerializeField] private bool revelarAlCompletar = true;

    [Header("Aparición")]
    [SerializeField] private float duracion = 0.25f;
    [SerializeField] private float escalaInicial = 0.88f;

    private void OnEnable()
    {
        // Los botones quedan activos siempre; la línea solo informa el progreso.
        MostrarBotones();

        if (linea != null)
        {
            linea.OnCompleted -= Mostrar;

            // Al volver a abrir la pantalla/panel, la línea arranca de cero
            // (aunque haya terminado y quedado deshabilitada).
            linea.Reiniciar();
        }

        foreach (BotonRevelado boton in botones)
        {
            if (boton.reiniciarLineaAlClick && boton.componente != null)
                boton.componente.onClick.AddListener(Reiniciar);
        }
    }

    private void MostrarBotones()
    {
        foreach (BotonRevelado boton in botones)
        {
            if (boton.boton != null)
                boton.boton.SetActive(true);

            if (boton.grupo == null)
                continue;

            boton.grupo.DOKill();
            boton.grupo.alpha = 1f;
            boton.grupo.interactable = true;
            boton.grupo.blocksRaycasts = true;
            boton.grupo.transform.localScale = Vector3.one;
        }
    }

    private void OnDisable()
    {
        if (linea != null)
            linea.OnCompleted -= Mostrar;

        foreach (BotonRevelado boton in botones)
        {
            if (boton.reiniciarLineaAlClick && boton.componente != null)
                boton.componente.onClick.RemoveListener(Reiniciar);
        }
    }

    private void Ocultar()
    {
        foreach (BotonRevelado boton in botones)
        {
            if (boton.boton != null)
                boton.boton.SetActive(false);

            if (boton.grupo == null)
                continue;

            boton.grupo.DOKill();
            boton.grupo.alpha = 0f;
            boton.grupo.interactable = false;
            boton.grupo.blocksRaycasts = false;
        }
    }

    private void Mostrar()
    {
        foreach (BotonRevelado boton in botones)
        {
            if (boton.boton == null)
                continue;

            boton.boton.SetActive(true);

            if (boton.grupo == null)
                continue;

            boton.grupo.DOKill();
            boton.grupo.alpha = 0f;
            boton.grupo.interactable = true;
            boton.grupo.blocksRaycasts = true;
            boton.grupo.transform.localScale = Vector3.one * escalaInicial;

            boton.grupo.DOFade(1f, duracion).SetEase(Ease.OutQuad);
            boton.grupo.transform.DOScale(Vector3.one, duracion).SetEase(Ease.OutBack);
        }
    }

    private void Reiniciar()
    {
        if (linea != null)
            linea.Reiniciar();
    }
}
