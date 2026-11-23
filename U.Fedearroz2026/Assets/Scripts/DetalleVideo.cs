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

    private void Awake()
    {
        AsegurarComponentes();
    }

    private void AsegurarComponentes()
    {
        if (videoPlayer == null) videoPlayer = GetComponent<VideoPlayer>();
        if (grupo == null) grupo = GetComponent<CanvasGroup>();
        if (aspecto == null) aspecto = GetComponent<AspectRatioFitter>();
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
}
