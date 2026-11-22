using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Transicion del detalle de "Alta presión de enfermedades": las plantas gemelas suben
/// desde el piso y luego se van fundiendo entre las distintas etapas.
/// </summary>
public class DetalleEnfermedadesTransition : MonoBehaviour
{
    [Header("Etapas (plantas)")]
    [SerializeField] private List<Image> etapas = new List<Image>();

    [Header("Entrada")]
    [Tooltip("Pausa antes de que empiece a subir la primera etapa.")]
    [SerializeField] private float retardoInicio = 0.4f;

    [Tooltip("Pixeles que sube la primera etapa desde el piso.")]
    [SerializeField] private float alturaRise = 240f;

    [SerializeField] private float duracionRise = 1.1f;

    [Header("Cambios")]
    [Tooltip("Segundos que se mantiene cada etapa antes de pasar a la siguiente.")]
    [SerializeField] private float esperaEntreEtapas = 1.8f;

    [Tooltip("Duracion del fundido cruzado entre etapas.")]
    [SerializeField] private float duracionCruce = 0.7f;

    private readonly List<Vector2> posiciones = new List<Vector2>();
    private bool cacheado;
    private Coroutine rutina;

    private void Awake()
    {
        Cachear();
    }

    private void OnEnable()
    {
        Cachear();
        Preparar();
        rutina = StartCoroutine(Reproducir());
    }

    private void OnDisable()
    {
        if (rutina != null)
            StopCoroutine(rutina);

        rutina = null;
    }

    /// <summary>Vuelve a reproducir la transicion desde el inicio (boton de reinicio).</summary>
    public void ReiniciarTransicion()
    {
        if (!isActiveAndEnabled)
            return;

        if (rutina != null)
            StopCoroutine(rutina);

        Preparar();
        rutina = StartCoroutine(Reproducir());
    }

    private void Cachear()
    {
        if (cacheado)
            return;

        posiciones.Clear();

        foreach (Image etapa in etapas)
            posiciones.Add(etapa != null ? etapa.rectTransform.anchoredPosition : Vector2.zero);

        cacheado = true;
    }

    private void Preparar()
    {
        for (int i = 0; i < etapas.Count; i++)
        {
            Image etapa = etapas[i];

            if (etapa == null)
                continue;

            DOTween.Kill(etapa);

            Color color = etapa.color;
            color.a = 0f;
            etapa.color = color;

            if (i < posiciones.Count)
                etapa.rectTransform.anchoredPosition = posiciones[i];
        }

        if (etapas.Count > 0 && etapas[0] != null && posiciones.Count > 0)
            etapas[0].rectTransform.anchoredPosition = posiciones[0] - new Vector2(0f, alturaRise);
    }

    private IEnumerator Reproducir()
    {
        yield return null;
        yield return new WaitForSeconds(retardoInicio);

        if (etapas.Count == 0 || etapas[0] == null)
            yield break;

        // La primera etapa sube desde el piso mientras aparece.
        Image primera = etapas[0];
        primera.DOFade(1f, duracionRise * 0.6f).SetEase(Ease.OutQuad);
        primera.rectTransform.DOAnchorPos(posiciones[0], duracionRise).SetEase(Ease.OutCubic);

        yield return new WaitForSeconds(duracionRise);

        // Fundidos cruzados entre etapas.
        for (int i = 1; i < etapas.Count; i++)
        {
            yield return new WaitForSeconds(esperaEntreEtapas);

            Image anterior = etapas[i - 1];
            Image actual = etapas[i];

            if (anterior != null)
                anterior.DOFade(0f, duracionCruce).SetEase(Ease.InOutQuad);

            if (actual != null)
                actual.DOFade(1f, duracionCruce).SetEase(Ease.InOutQuad);

            yield return new WaitForSeconds(duracionCruce);
        }

        rutina = null;
    }
}
