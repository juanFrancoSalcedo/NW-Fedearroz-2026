using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Transicion del detalle de "Baja presión de enfermedades": la planta sube desde el piso
/// y despues aparece el contenedor con las variedades recomendadas.
/// </summary>
public class DetalleBajaEnfermedadesTransition : MonoBehaviour
{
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

    private Vector2 posicionInicial;
    private Vector3 escalaInicial;
    private Color colorInicial = Color.white;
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

        if (planta != null)
        {
            posicionInicial = planta.anchoredPosition;
            escalaInicial = planta.localScale;

            Graphic grafico = planta.GetComponent<Graphic>();
            if (grafico != null) colorInicial = grafico.color;
        }

        cacheado = true;
    }

    private void Preparar()
    {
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
            variedades.alpha = 0f;
            variedades.transform.localScale = Vector3.one * 0.9f;
            variedades.gameObject.SetActive(false);
        }
    }

    private IEnumerator Reproducir()
    {
        yield return null;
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
