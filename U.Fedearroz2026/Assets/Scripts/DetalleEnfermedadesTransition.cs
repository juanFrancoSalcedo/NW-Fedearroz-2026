using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Transicion del detalle de "Alta presión de enfermedades": las plantas gemelas suben
/// desde el piso, se funden entre etapas y despues aparece el mapa por zonas.
/// </summary>
public class DetalleEnfermedadesTransition : MonoBehaviour
{
    [Header("Video")]
    [SerializeField] private DetalleVideo video;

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

    [Header("Variedades")]
    [Tooltip("Contenedor con las variedades recomendadas.")]
    [SerializeField] private CanvasGroup variedades;

    [Tooltip("Pausa tras la ultima etapa antes de mostrar el contenedor.")]
    [SerializeField] private float retardoVariedades = 0.6f;

    [Tooltip("Duracion del fade/pop del contenedor.")]
    [SerializeField] private float duracionVariedades = 0.45f;

    [Header("Mapa (fase 2)")]
    [Tooltip("Circulo blanco que se apaga para dejar ver la tarjeta limpia.")]
    [SerializeField] private Graphic halo;

    [Tooltip("Radar del detalle con sus lineas.")]
    [SerializeField] private CanvasGroup radar;

    [Tooltip("Radar de fondo del canvas, visible a traves de la tarjeta semitransparente.")]
    [SerializeField] private CanvasGroup radarFondo;

    [SerializeField] private Image mapaBase;
    [SerializeField] private Image mapaCaribe;
    [SerializeField] private Image mapaLlanos;

    [Tooltip("Segundos tras la ultima etapa antes de empezar a apagar las plantas.")]
    [SerializeField] private float esperaAntesDeMapa = 5f;

    [Tooltip("Duracion del apagado de plantas, circulo y radar.")]
    [SerializeField] private float duracionApagado = 0.8f;

    [Tooltip("Pausa antes de que aparezca el mapa base.")]
    [SerializeField] private float retardoMapa = 0.2f;

    [Tooltip("Duracion del fundido de cada mapa.")]
    [SerializeField] private float duracionMapa = 0.7f;

    [Tooltip("Segundos que se muestra el mapa con la Zona Caribe antes de agregar los Llanos.")]
    [SerializeField] private float esperaZonaCaribe = 2.5f;

    [Tooltip("Segundos que se mantiene el mapa final.")]
    [SerializeField] private float esperaZonaLlanos = 2.5f;

    private readonly List<Vector2> posiciones = new List<Vector2>();
    private Color colorInicialHalo = Color.white;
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

        // El radar de fondo es compartido por el canvas: se restaura al cerrar el detalle.
        if (radarFondo != null)
        {
            radarFondo.DOKill();
            radarFondo.alpha = 1f;
        }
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

        if (halo != null)
            colorInicialHalo = halo.color;

        cacheado = true;
    }

    private void Preparar()
    {
        if (video != null)
            video.Preparar();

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

        if (variedades != null)
        {
            variedades.DOKill();
            variedades.alpha = 0f;
            variedades.transform.localScale = Vector3.one * 0.9f;
            variedades.gameObject.SetActive(false);
        }

        if (halo != null)
            halo.color = colorInicialHalo;

        if (radar != null)
        {
            radar.DOKill();
            radar.alpha = 1f;
        }

        if (radarFondo != null)
        {
            radarFondo.DOKill();
            radarFondo.alpha = 1f;
        }

        SetMapaAlpha(mapaBase, 0f);
        SetMapaAlpha(mapaCaribe, 0f);
        SetMapaAlpha(mapaLlanos, 0f);
    }

    private IEnumerator Reproducir()
    {
        yield return null;

        if (video != null)
            video.Reproducir();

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

        // Contenedor de variedades y pausa de lectura antes del mapa.
        yield return new WaitForSeconds(retardoVariedades);
        RevelarVariedades();

        yield return new WaitForSeconds(esperaAntesDeMapa);

        ApagarPlantasYCirculo();

        yield return new WaitForSeconds(duracionApagado + retardoMapa);

        if (mapaBase != null)
            mapaBase.DOFade(1f, duracionMapa).SetEase(Ease.InOutQuad);

        yield return new WaitForSeconds(duracionMapa + esperaZonaCaribe);

        if (mapaCaribe != null)
            mapaCaribe.DOFade(1f, duracionMapa).SetEase(Ease.InOutQuad);

        yield return new WaitForSeconds(duracionMapa + esperaZonaLlanos);

        if (mapaLlanos != null)
            mapaLlanos.DOFade(1f, duracionMapa).SetEase(Ease.InOutQuad);

        rutina = null;
    }

    private void RevelarVariedades()
    {
        if (variedades == null)
            return;

        variedades.gameObject.SetActive(true);
        variedades.alpha = 0f;
        variedades.transform.localScale = Vector3.one * 0.9f;

        variedades.DOFade(1f, duracionVariedades).SetEase(Ease.OutQuad);
        variedades.transform.DOScale(Vector3.one, duracionVariedades).SetEase(Ease.OutBack);
    }

    private void ApagarPlantasYCirculo()
    {
        if (video != null)
            video.Ocultar(duracionApagado);

        foreach (Image etapa in etapas)
            if (etapa != null)
                etapa.DOFade(0f, duracionApagado).SetEase(Ease.InOutQuad);

        if (variedades != null)
            variedades.DOFade(0f, duracionApagado).SetEase(Ease.InOutQuad);

        if (halo != null)
            halo.DOFade(0f, duracionApagado).SetEase(Ease.InOutQuad);

        if (radar != null)
            radar.DOFade(0f, duracionApagado).SetEase(Ease.InOutQuad);

        if (radarFondo != null)
            radarFondo.DOFade(0f, duracionApagado).SetEase(Ease.InOutQuad);
    }

    private static void SetMapaAlpha(Image mapa, float alpha)
    {
        if (mapa == null)
            return;

        mapa.DOKill();
        Color color = mapa.color;
        color.a = alpha;
        mapa.color = color;
    }
}
