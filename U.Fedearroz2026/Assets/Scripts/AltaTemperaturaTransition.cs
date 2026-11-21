using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

/// <summary>
/// Reproduce la transicion de "Alta temperatura" (MockUp/Transition Alta temperatura.png):
/// el fondo se calienta, el termometro sube, la planta sana pasa al centro mientras la
/// estresada desaparece, se muestran las variedades recomendadas y al final solo queda el circulo.
/// </summary>
public class AltaTemperaturaTransition : MonoBehaviour
{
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

    private Vector2 posicionInicialPlanta;
    private Vector3 escalaInicialPlanta;
    private Color colorInicialSana = Color.white;
    private Color colorInicialEstres = Color.white;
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
            spriteInicialTermometro = termometro.sprite;

        estadoInicialCacheado = true;
    }

    private void Preparar()
    {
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
    }

    private IEnumerator Reproducir()
    {
        // Deja correr el primer frame para que el resto de la pantalla quede lista.
        yield return null;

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
}
