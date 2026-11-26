using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

/// <summary>
/// Reproduce la transicion de los detalles de clima (Alta / Baja temperatura):
/// el fondo cambia, el termometro sube o baja, la planta sana pasa al centro mientras la
/// estresada desaparece, se muestran las variedades recomendadas y al final el mapa por zonas.
/// </summary>
public class DetalleClimaTransition : MonoBehaviour
{
    [Header("Video")]
    [SerializeField] private DetalleVideo video;

    [Header("Fondo")]
    [SerializeField] private Image cuadroWarm;

    [Tooltip("Duracion del fundido del fondo frio al calido.")]
    [SerializeField] private float duracionFondo = 0.9f;

    [Header("Termometro")]
    [SerializeField] private Image termometro;
    [SerializeField] private Sprite termometroFrio;
    [SerializeField] private Sprite termometroCaliente;
    [SerializeField] private float pulsoTermometro = 0.12f;

    [Header("Plantas")]
    [SerializeField] private RectTransform plantaSana;
    [SerializeField] private Graphic plantaEstres;

    [Tooltip("Posicion final de la planta sana dentro del contenido.")]
    [SerializeField] private Vector2 posicionPlantaCentro = new Vector2(0f, -60f);

    [Tooltip("Escala final de la planta sana al centrarse.")]
    [SerializeField] private float escalaPlantaCentro = 1.18f;

    [SerializeField] private float duracionPlanta = 1.2f;

    [Header("Video como elemento")]
    [Tooltip("Si esta activo, espera a que el video termine, lo achica y recien ahi muestra las variedades.")]
    [SerializeField] private bool videoComoElemento = false;

    [Tooltip("Escala final del video al terminar (0.85 = 15% menos).")]
    [Range(0.5f, 1f)]
    [SerializeField] private float escalaFinalVideo = 0.85f;

    [Tooltip("Duracion de la animacion de escala al terminar el video.")]
    [SerializeField] private float duracionEscalaVideo = 0.35f;

    [Tooltip("Cuanto sube el video al terminar (en unidades del canvas).")]
    [SerializeField] private float desplazamientoVideoY = 40f;

    [Header("Variedades recomendadas")]
    [SerializeField] private CanvasGroup variedades;

    [Tooltip("Retardo tras acomodarse la planta antes de mostrar el recuadro.")]
    [SerializeField] private float retardoVariedades = 0.15f;

    [SerializeField] private float duracionVariedades = 0.3f;

    [Header("Cierre")]
    [Tooltip("Tiempo de lectura: segundos que el recuadro de variedades permanece visible antes de desaparecer con la planta.")]
    [FormerlySerializedAs("esperaFinal")]
    [SerializeField] private float tiempoLectura = 7f;

    [SerializeField] private float duracionSalida = 0.85f;

    [Header("Mapa (fase 2)")]
    [Tooltip("Circulo blanco que se apaga para dejar ver la tarjeta verde.")]
    [SerializeField] private Graphic halo;

    [Tooltip("Radar con sus lineas; se apaga junto con el circulo.")]
    [SerializeField] private CanvasGroup radar;

    [Tooltip("Radar de fondo del canvas, visible a traves de la tarjeta semitransparente.")]
    [SerializeField] private CanvasGroup radarFondo;

    [SerializeField] private Image mapaBase;
    [SerializeField] private Image mapaCaribe;
    [SerializeField] private Image mapaCaribeCentro;

    [Tooltip("Duracion del apagado del circulo, radar, termometro y fondo calido.")]
    [SerializeField] private float duracionApagadoCirculo = 0.8f;

    [Tooltip("Pausa antes de que aparezca el mapa.")]
    [SerializeField] private float retardoMapa = 0.2f;

    [Tooltip("Duracion del fundido de cada mapa.")]
    [SerializeField] private float duracionMapa = 0.7f;

    [Tooltip("Segundos que se muestra el mapa con la Zona Caribe antes de agregar la Zona Centro.")]
    [SerializeField] private float esperaZonaCaribe = 2.5f;

    [Tooltip("Segundos que se mantiene el mapa final (Zona Caribe + Zona Centro).")]
    [SerializeField] private float esperaZonaCentro = 2.5f;

    private Vector2 posicionInicialPlanta;
    private Vector3 escalaInicialPlanta;
    private Color colorInicialSana = Color.white;
    private Color colorInicialEstres = Color.white;
    private Color colorInicialHalo = Color.white;
    private Color colorInicialTermometro = Color.white;
    private Sprite spriteInicialTermometro;
    private bool estadoInicialCacheado;
    private Coroutine rutina;

    private void Awake()
    {
        CachearEstadoInicial();
    }

    private void OnEnable()
    {
        CachearEstadoInicial();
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

    private void CachearEstadoInicial()
    {
        if (estadoInicialCacheado)
            return;

        if (plantaSana != null)
        {
            posicionInicialPlanta = plantaSana.anchoredPosition;
            escalaInicialPlanta = plantaSana.localScale;
        }

        if (plantaSana != null)
        {
            Graphic grafico = plantaSana.GetComponent<Graphic>();
            if (grafico != null) colorInicialSana = grafico.color;
        }

        if (plantaEstres != null)
            colorInicialEstres = plantaEstres.color;

        if (termometro != null)
        {
            spriteInicialTermometro = termometro.sprite;
            colorInicialTermometro = termometro.color;
        }

        if (halo != null)
            colorInicialHalo = halo.color;

        estadoInicialCacheado = true;
    }

    private void Preparar()
    {
        if (video != null)
        {
            video.Preparar();
            video.ResetEscala();
        }

        DOTween.Kill(plantaSana);
        DOTween.Kill(plantaEstres);
        DOTween.Kill(variedades);
        DOTween.Kill(termometro);
        DOTween.Kill(cuadroWarm);

        if (cuadroWarm != null)
        {
            Color color = cuadroWarm.color;
            color.a = 0f;
            cuadroWarm.color = color;
            cuadroWarm.gameObject.SetActive(true);
        }

        if (plantaSana != null)
        {
            plantaSana.anchoredPosition = posicionInicialPlanta;
            plantaSana.localScale = escalaInicialPlanta;

            Graphic grafico = plantaSana.GetComponent<Graphic>();
            if (grafico != null) grafico.color = colorInicialSana;
        }

        if (plantaEstres != null)
            plantaEstres.color = colorInicialEstres;

        if (termometro != null)
            termometro.sprite = spriteInicialTermometro != null ? spriteInicialTermometro : termometroFrio;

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

        if (termometro != null)
            termometro.color = colorInicialTermometro;

        SetMapaAlpha(mapaBase, 0f);
        SetMapaAlpha(mapaCaribe, 0f);
        SetMapaAlpha(mapaCaribeCentro, 0f);
    }

    private IEnumerator Reproducir()
    {
        // Deja correr el primer frame para que el resto de la pantalla quede lista.
        yield return null;

        if (video != null)
            video.Reproducir();

        if (cuadroWarm != null)
            cuadroWarm.DOFade(1f, duracionFondo).SetEase(Ease.InOutQuad);

        yield return new WaitForSeconds(duracionFondo * 0.5f);

        // El termometro sube de temperatura con un pequeno pulso.
        if (termometro != null)
        {
            if (termometroCaliente != null)
                termometro.sprite = termometroCaliente;

            termometro.transform.DOPunchScale(Vector3.one * pulsoTermometro, 0.35f, 6, 0.5f);
        }

        if (videoComoElemento)
        {
            yield return EsperarFinVideo();

            if (video != null)
            {
                video.AnimarCierre(escalaFinalVideo, desplazamientoVideoY, duracionEscalaVideo);
                yield return new WaitForSeconds(duracionEscalaVideo);
            }
        }
        else
        {
            // La planta sana se centra y crece; la estresada se apaga.
            if (plantaSana != null)
            {
                plantaSana.DOAnchorPos(posicionPlantaCentro, duracionPlanta).SetEase(Ease.InOutCubic);
                plantaSana.DOScale(escalaInicialPlanta * escalaPlantaCentro, duracionPlanta).SetEase(Ease.InOutCubic);
            }

            if (plantaEstres != null)
            {
                plantaEstres.DOFade(0f, duracionPlanta * 0.75f).SetEase(Ease.InOutQuad);
            }

            yield return new WaitForSeconds(duracionPlanta + retardoVariedades);
        }

        RevelarVariedades();

        yield return new WaitForSeconds(tiempoLectura);

        // Al final desaparece la planta y queda el circulo.
        if (plantaSana != null)
        {
            Graphic grafico = plantaSana.GetComponent<Graphic>();
            if (grafico != null)
                grafico.DOFade(0f, duracionSalida).SetEase(Ease.InOutQuad);
        }

        if (variedades != null)
            variedades.DOFade(0f, duracionSalida).SetEase(Ease.InOutQuad);

        yield return new WaitForSeconds(duracionSalida);

        // Fase 2: se apaga el circulo y el fondo calido, y aparece el mapa por zonas.
        ApagarCirculo();

        yield return new WaitForSeconds(duracionApagadoCirculo + retardoMapa);

        if (mapaBase != null)
            mapaBase.DOFade(1f, duracionMapa).SetEase(Ease.InOutQuad);

        yield return new WaitForSeconds(duracionMapa + esperaZonaCaribe);

        if (mapaCaribe != null)
            mapaCaribe.DOFade(1f, duracionMapa).SetEase(Ease.InOutQuad);

        // Segunda zona (opcional): el detalle de baja temperatura solo muestra una.
        if (mapaCaribeCentro != null)
        {
            yield return new WaitForSeconds(duracionMapa + esperaZonaCentro);
            mapaCaribeCentro.DOFade(1f, duracionMapa).SetEase(Ease.InOutQuad);
        }

        rutina = null;
    }

    /// <summary>Espera a que el video arranque (prepare) y despues a que termine.</summary>
    private IEnumerator EsperarFinVideo()
    {
        float espera = 0f;
        while (video != null && !video.EstaReproduciendo && espera < 3f)
        {
            espera += Time.unscaledDeltaTime;
            yield return null;
        }

        while (video != null && video.EstaReproduciendo)
            yield return null;
    }

    private void ApagarCirculo()
    {
        if (video != null)
            video.Ocultar(duracionApagadoCirculo);

        if (cuadroWarm != null)
            cuadroWarm.DOFade(0f, duracionApagadoCirculo).SetEase(Ease.InOutQuad);

        if (halo != null)
            halo.DOFade(0f, duracionApagadoCirculo).SetEase(Ease.InOutQuad);

        if (radar != null)
            radar.DOFade(0f, duracionApagadoCirculo).SetEase(Ease.InOutQuad);

        if (radarFondo != null)
            radarFondo.DOFade(0f, duracionApagadoCirculo).SetEase(Ease.InOutQuad);

        if (termometro != null)
            termometro.DOFade(0f, duracionApagadoCirculo).SetEase(Ease.InOutQuad);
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
}
