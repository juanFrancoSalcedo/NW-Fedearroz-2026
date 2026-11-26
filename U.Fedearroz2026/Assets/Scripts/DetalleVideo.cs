using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>
/// Video central de una pantalla de detalle. Lo controla la transicion de la pantalla:
/// se reproduce al inicio, queda detras del panel de variedades y se apaga antes del mapa.
/// </summary>
public class DetalleVideo : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private CanvasGroup grupo;
    [SerializeField] private AspectRatioFitter aspecto;

    [Tooltip("Mantiene el video en loop mientras dure la fase de plantas.")]
    [SerializeField] private bool loop = true;

    private RectTransform contenedor;
    private Vector3 posicionInicialContenedor;

    private void Awake()
    {
        AsegurarComponentes();
    }

    private void AsegurarComponentes()
    {
        if (videoPlayer == null) videoPlayer = GetComponent<VideoPlayer>();
        if (grupo == null) grupo = GetComponent<CanvasGroup>();
        if (aspecto == null) aspecto = GetComponent<AspectRatioFitter>();

        if (contenedor == null)
        {
            contenedor = transform.parent as RectTransform;
            if (contenedor != null)
                posicionInicialContenedor = contenedor.localPosition;
        }
    }

    private void OnDisable()
    {
        if (videoPlayer != null)
            videoPlayer.Stop();
    }

    public void Preparar()
    {
        AsegurarComponentes();

        if (videoPlayer != null)
        {
            videoPlayer.Stop();
            videoPlayer.playOnAwake = false;
        }

        if (grupo != null)
        {
            grupo.DOKill();
            grupo.alpha = 0f;
        }
    }

    public void Reproducir()
    {
        AsegurarComponentes();

        if (videoPlayer == null || videoPlayer.clip == null)
            return;

        if (aspecto != null)
            aspecto.aspectRatio = (float)videoPlayer.clip.width / videoPlayer.clip.height;

        videoPlayer.isLooping = loop;
        videoPlayer.Play();

        if (grupo != null)
        {
            grupo.DOKill();
            grupo.alpha = 0f;
            grupo.DOFade(1f, 0.4f).SetUpdate(true);
        }
    }

    public void Ocultar(float duracion)
    {
        AsegurarComponentes();

        if (grupo != null)
        {
            grupo.DOKill();
            grupo.DOFade(0f, duracion).SetUpdate(true)
                .OnComplete(() => { if (videoPlayer != null) videoPlayer.Stop(); });
        }
        else if (videoPlayer != null)
        {
            videoPlayer.Stop();
        }
    }

    /// <summary>True mientras el VideoPlayer esta reproduciendo.</summary>
    public bool EstaReproduciendo
    {
        get
        {
            AsegurarComponentes();
            return videoPlayer != null && videoPlayer.isPlaying;
        }
    }

    /// <summary>Anima el cierre del video: lo achica y lo sube (por ejemplo al terminar).</summary>
    public void AnimarCierre(float escalaFinal, float desplazamientoY, float duracion)
    {
        AsegurarComponentes();
        transform.DOKill();

        transform.DOScale(Vector3.one * escalaFinal, duracion).SetEase(Ease.OutQuad);

        if (contenedor != null)
        {
            Vector3 destino = posicionInicialContenedor + new Vector3(0f, desplazamientoY, 0f);
            contenedor.DOKill();
            contenedor.DOLocalMove(destino, duracion).SetEase(Ease.OutQuad);
        }
    }

    /// <summary>Vuelve la escala y la posicion del video a su estado original.</summary>
    public void ResetEscala()
    {
        AsegurarComponentes();
        transform.DOKill();
        transform.localScale = Vector3.one;

        if (contenedor != null)
        {
            contenedor.DOKill();
            contenedor.localPosition = posicionInicialContenedor;
        }
    }
}
