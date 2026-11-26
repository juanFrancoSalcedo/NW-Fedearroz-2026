using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>
/// Pantalla de video de los botones de calidad (Target 3 y 4).
/// Funde a negro, reproduce el clip correspondiente al botón y, al terminar (o con VOLVER),
/// vuelve al menú de calidad.
/// </summary>
public class CalidadVideoController : MonoBehaviour
{
    [Header("Pantalla")]
    [SerializeField] private GameObject contenido;
    [SerializeField] private CanvasGroup grupoPantalla;
    [SerializeField] private TMP_Text titulo;
    [SerializeField] private TMP_Text descripcion;
    [SerializeField] private GameObject aviso;

    [Tooltip("Menú que se oculta mientras el video está abierto (para no taparlo con el fondo).")]
    [SerializeField] private GameObject menuOcultar;

    [Header("Video")]
    [SerializeField] private VideoPlayer videoPlayer;

    [Tooltip("Un clip por botón, en el mismo orden que los botones del menú.")]
    [SerializeField] private VideoClip[] clips = new VideoClip[0];

    [Tooltip("Título que se muestra arriba. Si está vacío se usa el nombre del botón.")]
    [SerializeField] private string[] titulos = new string[0];

    [Tooltip("Descripción bajo el título, en el mismo orden que los botones. Si queda vacía se oculta.")]
    [SerializeField] private string[] descripciones = new string[0];

    [Header("Panel inferior")]
    [Tooltip("Panel de abajo que se muestra durante el video.")]
    [SerializeField] private GameObject panelInferior;

    [Tooltip("Texto del panel inferior.")]
    [SerializeField] private TMP_Text textoInferior;

    [Tooltip("Texto del panel inferior por botón, en el mismo orden que los botones.")]
    [SerializeField] private string[] detalles = new string[0];

    [Header("Transición")]
    [SerializeField] private float duracionFundido = 0.35f;

    [Header("Sin video")]
    [Tooltip("Si el botón todavía no tiene clip, se muestra el aviso y se vuelve solo.")]
    [SerializeField] private float esperaSinVideo = 2.5f;

    private bool abierto;
    private Coroutine rutina;
    private int indiceActual = -1;

    private void Awake()
    {
        if (contenido != null) contenido.SetActive(false);
        if (grupoPantalla != null) grupoPantalla.alpha = 0f;
        if (aviso != null) aviso.SetActive(false);
        if (panelInferior != null) panelInferior.SetActive(false);

        if (videoPlayer != null)
        {
            videoPlayer.playOnAwake = false;
            videoPlayer.isLooping = false;
            videoPlayer.Stop();
        }
    }

    private void OnEnable()
    {
        if (videoPlayer != null)
            videoPlayer.loopPointReached += HandleFinVideo;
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

        abierto = false;
        indiceActual = -1;

        if (grupoPantalla != null) grupoPantalla.DOKill();
        if (grupoPantalla != null) grupoPantalla.alpha = 0f;
        if (contenido != null) contenido.SetActive(false);

        if (menuOcultar != null)
            menuOcultar.SetActive(true);
    }

    // ---------- API de los botones ----------

    public void Abrir(int indice)
    {
        if (abierto)
            return;

        if (rutina != null)
            StopCoroutine(rutina);

        rutina = StartCoroutine(Reproducir(indice));
    }

    public void Cerrar()
    {
        if (!abierto)
            return;

        if (rutina != null)
            StopCoroutine(rutina);

        rutina = StartCoroutine(CerrarRutina());
    }

    /// <summary>Vuelve a reproducir el video actual desde el principio.</summary>
    public void Reiniciar()
    {
        if (!abierto || indiceActual < 0)
            return;

        if (rutina != null)
        {
            StopCoroutine(rutina);
            rutina = null;
        }

        rutina = StartCoroutine(Reproducir(indiceActual, true));
    }

    // ---------- Flujo ----------

    private IEnumerator Reproducir(int indice, bool reinicio = false)
    {
        abierto = true;
        indiceActual = indice;

        if (menuOcultar != null)
            menuOcultar.SetActive(false);

        VideoClip clip = ObtenerClip(indice);
        string nombre = ObtenerTitulo(indice);

        if (clip != null && videoPlayer != null)
        {
            AspectRatioFitter aspecto = videoPlayer.GetComponent<AspectRatioFitter>();
            if (aspecto != null)
                aspecto.aspectRatio = (float)clip.width / clip.height;
        }

        if (titulo != null)
            titulo.text = nombre;

        if (descripcion != null)
        {
            string detalle = ObtenerDescripcion(indice);
            descripcion.text = detalle;
            descripcion.gameObject.SetActive(!string.IsNullOrEmpty(detalle));
        }

        if (textoInferior != null)
        {
            string detalleInferior = ObtenerDetalle(indice);
            textoInferior.text = detalleInferior;

            if (panelInferior != null)
                panelInferior.SetActive(!string.IsNullOrEmpty(detalleInferior));
        }

        if (aviso != null)
            aviso.SetActive(clip == null);

        if (contenido != null)
            contenido.SetActive(true);

        if (grupoPantalla != null)
        {
            grupoPantalla.DOKill();
            if (!reinicio)
                grupoPantalla.alpha = 0f;
        }

        if (videoPlayer != null)
        {
            videoPlayer.Stop();
            videoPlayer.clip = clip;

            // Sin clip no hay que dejar el último fotograma del video anterior:
            // se oculta el RawImage para que se vea el aviso de "Contenido en preparación".
            RawImage imagen = videoPlayer.GetComponent<RawImage>();
            if (imagen != null)
                imagen.enabled = clip != null;
        }

        if (clip != null)
        {
            videoPlayer.Prepare();

            float espera = 0f;
            while (!videoPlayer.isPrepared && espera < 3f)
            {
                espera += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        if (grupoPantalla != null && !reinicio)
            yield return grupoPantalla.DOFade(1f, duracionFundido).SetUpdate(true).WaitForCompletion();

        if (clip != null)
        {
            videoPlayer.Play();
            // Si el clip no dispara loopPointReached (p. ej. error), se cierra por tiempo.
            float duracion = clip.length > 0 ? (float)clip.length + 1f : 10f;
            yield return new WaitForSecondsRealtime(duracion);

            if (abierto && indiceActual == indice)
                yield return CerrarRutina();
        }
        else
        {
            yield return new WaitForSecondsRealtime(esperaSinVideo);

            if (abierto && indiceActual == indice)
                yield return CerrarRutina();
        }
    }

    private IEnumerator CerrarRutina()
    {
        if (videoPlayer != null)
            videoPlayer.Pause();

        if (grupoPantalla != null)
            yield return grupoPantalla.DOFade(0f, duracionFundido).SetUpdate(true).WaitForCompletion();

        if (videoPlayer != null)
            videoPlayer.Stop();

        if (contenido != null)
            contenido.SetActive(false);

        if (aviso != null)
            aviso.SetActive(false);

        if (menuOcultar != null)
            menuOcultar.SetActive(true);

        abierto = false;
        indiceActual = -1;
        rutina = null;
    }

    private void HandleFinVideo(VideoPlayer source)
    {
        if (!abierto)
            return;

        // Si el video ya se reinició, ignorar el evento del clip anterior.
        if (videoPlayer != null && videoPlayer.isPlaying)
            return;

        if (rutina != null)
            StopCoroutine(rutina);

        rutina = StartCoroutine(CerrarRutina());
    }

    private VideoClip ObtenerClip(int indice)
    {
        if (clips == null || indice < 0 || indice >= clips.Length)
            return null;

        return clips[indice];
    }

    private string ObtenerTitulo(int indice)
    {
        if (titulos != null && indice >= 0 && indice < titulos.Length && !string.IsNullOrEmpty(titulos[indice]))
            return titulos[indice];

        return string.Empty;
    }

    private string ObtenerDescripcion(int indice)
    {
        if (descripciones != null && indice >= 0 && indice < descripciones.Length)
            return descripciones[indice] ?? string.Empty;

        return string.Empty;
    }

    private string ObtenerDetalle(int indice)
    {
        if (detalles != null && indice >= 0 && indice < detalles.Length)
            return detalles[indice] ?? string.Empty;

        return string.Empty;
    }
}
