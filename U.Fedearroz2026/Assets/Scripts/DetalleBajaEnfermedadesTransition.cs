using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Transicion del detalle de "Baja presión de enfermedades": la planta sube desde el piso,
/// aparece el contenedor con las variedades recomendadas y despues el mapa por zonas.
/// </summary>
public class DetalleBajaEnfermedadesTransition : MonoBehaviour
{
    [Header("Video")]
    [SerializeField] private DetalleVideo video;

    [Header("Planta")]
    [SerializeField] private RectTransform planta;

    [Tooltip("Pausa antes de que empiece a subir la planta.")]
    [SerializeField] private float retardoInicio = 0.4f;

    [Tooltip("Pixeles que sube la planta desde el piso.")]
    [SerializeField] private float alturaRise = 240f;

    [SerializeField] private float duracionRise = 1.1f;

    [Header("Variedades")]
    [SerializeField] private CanvasGroup variedades;

    [Tooltip("Pausa tras la subida antes de mostrar el contenedor.")]
    [SerializeField] private float retardoVariedades = 0.6f;

    [SerializeField] private float duracionVariedades = 0.45f;

    [Header("Mapa (fase 2)")]
    [SerializeField] private Graphic halo;
    [SerializeField] private CanvasGroup radar;
    [SerializeField] private CanvasGroup radarFondo;

    [SerializeField] private Image mapaBase;
    [SerializeField] private Image mapaCaribe;
    [SerializeField] private Image mapaLlanos;

    [Tooltip("Segundos que se mantiene la planta con el recuadro antes de pasar al mapa.")]
    [SerializeField] private float esperaAntesDeMapa = 5f;

    [Tooltip("Duracion del apagado de plantas, recuadro, circulo y radar.")]
    [SerializeField] private float duracionApagado = 0.8f;

    [Tooltip("Pausa antes de que aparezca el mapa base.")]
    [SerializeField] private float retardoMapa = 0.2f;

    [Tooltip("Duracion del fundido de cada mapa.")]
    [SerializeField] private float duracionMapa = 0.7f;

    [Tooltip("Segundos que se muestra el mapa con la Zona Caribe antes de agregar los Llanos.")]
    [SerializeField] private float esperaZonaCaribe = 2.5f;

    [Tooltip("Segundos que se mantiene el mapa final.")]
    [SerializeField] private float esperaZonaLlanos = 2.5f;

    private Vector2 posicionInicial;
    private Vector3 escalaInicial;
    private Color colorInicial = Color.white;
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

        if (planta != null)
        {
            posicionInicial = planta.anchoredPosition;
            escalaInicial = planta.localScale;

            Graphic grafico = planta.GetComponent<Graphic>();
            if (grafico != null) colorInicial = grafico.color;
        }

        if (halo != null)
            colorInicialHalo = halo.color;

        cacheado = true;
    }

    private void Preparar()
    {
        if (video != null)
            video.Preparar();

        DOTween.Kill(planta);
        DOTween.Kill(variedades);

        if (planta != null)
        {
            planta.anchoredPosition = posicionInicial - new Vector2(0f, alturaRise);
            planta.localScale = escalaInicial;

            Graphic grafico = planta.GetComponent<Graphic>();
            if (grafico != null)
            {
                Color color = colorInicial;
                color.a = 0f;
                grafico.color = color;
            }
        }

        if (variedades != null)
        {
            variedades.DOKill();
            variedades.alpha = 0f;
            variedades.transform.localScale = Vector3.one * 0.9f;
            variedades.gameObject.SetActive(false);
        }

        if (halo != null)
        {
            halo.DOKill();
            halo.color = colorInicialHalo;
        }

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

        if (planta != null)
        {
            Graphic grafico = planta.GetComponent<Graphic>();

            if (grafico != null)
                grafico.DOFade(colorInicial.a, duracionRise * 0.6f).SetEase(Ease.OutQuad);

            planta.DOAnchorPos(posicionInicial, duracionRise).SetEase(Ease.OutCubic);
        }

        yield return new WaitForSeconds(duracionRise + retardoVariedades);

        RevelarVariedades();

        yield return new WaitForSeconds(esperaAntesDeMapa);

        ApagarPlantaYCirculo();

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

    private void ApagarPlantaYCirculo()
    {
        if (video != null)
            video.Ocultar(duracionApagado);

        if (planta != null)
        {
            Graphic grafico = planta.GetComponent<Graphic>();
            if (grafico != null)
                grafico.DOFade(0f, duracionApagado).SetEase(Ease.InOutQuad);
        }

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
