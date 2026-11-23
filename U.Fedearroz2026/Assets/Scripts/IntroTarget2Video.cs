using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>
/// Video de cierre de la intro del Target 2 (mismo estilo que los videos de Target 4).
/// Se reproduce al terminar la órbita y, al finalizar (o con VOLVER), muestra el menú.
/// </summary>
public class IntroTarget2Video : MonoBehaviour
{
    [Header("Flujo")]
    [SerializeField] private GameObject menu;

    [Header("Pantalla")]
    [SerializeField] private GameObject contenido;
    [SerializeField] private CanvasGroup grupoPantalla;
    [SerializeField] private TMP_Text titulo;
    [SerializeField] private string tituloTexto = "Bienvenido";

    [Header("Video")]
    [SerializeField] private VideoPlayer videoPlayer;

    [Header("Transición")]
    [SerializeField] private float duracionFade = 0.35f;

    [Tooltip("Si no hay clip, se muestra la pantalla este tiempo y se pasa al menú.")]
    [SerializeField] private float esperaSinVideo = 2.5f;

    private bool terminado;
    private Coroutine rutina;

    private void OnEnable()
    {
        terminado = false;

        if (titulo != null)
            titulo.text = tituloTexto;

        if (contenido != null)
            contenido.SetActive(true);

        if (grupoPantalla != null)
        {
            grupoPantalla.DOKill();
            grupoPantalla.alpha = 0f;
            grupoPantalla.DOFade(1f, duracionFade).SetUpdate(true);
        }

        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= HandleFinVideo;
            videoPlayer.loopPointReached += HandleFinVideo;
        }

        if (rutina != null)
            StopCoroutine(rutina);

        rutina = StartCoroutine(Reproducir());
    }

    private void OnDisable()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= HandleFinVideo;
            videoPlayer.Stop();
        }

        if (rutina != null)
        {
            StopCoroutine(rutina);
            rutina = null;
        }
    }

    private IEnumerator Reproducir()
    {
        if (videoPlayer == null || videoPlayer.clip == null)
        {
            yield return new WaitForSecondsRealtime(esperaSinVideo);
            MostrarMenu();
            yield break;
        }

        AspectRatioFitter aspecto = videoPlayer.GetComponent<AspectRatioFitter>();
        if (aspecto != null)
            aspecto.aspectRatio = (float)videoPlayer.clip.width / videoPlayer.clip.height;

        videoPlayer.Prepare();

        float espera = 0f;
        while (!videoPlayer.isPrepared && espera < 3f)
        {
            espera += Time.unscaledDeltaTime;
            yield return null;
        }

        videoPlayer.Play();

        float duracion = videoPlayer.clip.length > 0 ? (float)videoPlayer.clip.length + 1f : 10f;
        yield return new WaitForSecondsRealtime(duracion);

        if (!terminado)
            MostrarMenu();
    }

    private void HandleFinVideo(VideoPlayer source) => MostrarMenu();

    /// <summary>Boton VOLVER: corta el video y pasa al menú.</summary>
    public void MostrarMenu()
    {
        if (terminado)
            return;

        terminado = true;

        if (videoPlayer != null)
            videoPlayer.Stop();

        if (menu != null)
            menu.SetActive(true);

        gameObject.SetActive(false);
    }
}
