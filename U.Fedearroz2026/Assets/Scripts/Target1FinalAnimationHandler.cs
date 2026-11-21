using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Orquesta la entrada de las plantas de la pantalla final de Target 1 (MockUp1.5).
/// Cada planta usa su <see cref="AnimationUIController"/> de Anima DG con un delay
/// escalonado y, al terminar su animacion, se revela la etiqueta correspondiente.
/// </summary>
public class Target1FinalAnimationHandler : MonoBehaviour
{
    [System.Serializable]
    public class PlantaEtiqueta
    {
        [Tooltip("AnimationUIController (Anima DG) de la planta.")]
        public AnimationUIController planta;

        [Tooltip("CanvasGroup de la etiqueta que se revela al terminar la planta.")]
        public CanvasGroup etiqueta;
    }

    [Header("Elementos (planta -> etiqueta)")]
    [SerializeField] private List<PlantaEtiqueta> elementos = new List<PlantaEtiqueta>();

    [Header("Entrada de plantas")]
    [Tooltip("Escala desde la que aparece cada planta. Anima la lleva hasta 1.")]
    [SerializeField] private float escalaInicialPlanta = 0.82f;

    [Header("Revelado de etiquetas")]
    [Tooltip("Duracion del fade/pop de la etiqueta.")]
    [SerializeField] private float duracionEtiqueta = 0.22f;

    [Tooltip("Alpha inicial de la etiqueta al revelarse.")]
    [Range(0f, 1f)]
    [SerializeField] private float alphaInicialEtiqueta = 0f;

    [Tooltip("Escala desde la que crece la etiqueta al revelarse.")]
    [SerializeField] private float escalaInicialEtiqueta = 0.88f;

    [Tooltip("Ease del pop de la etiqueta.")]
    [SerializeField] private Ease easeEtiqueta = Ease.OutBack;

    [Tooltip("Retardo extra despues de que termina la animacion de la planta.")]
    [SerializeField] private float retardoEtiqueta = 0.05f;

    private Coroutine rutina;
    private readonly List<Image> imagenesPlantas = new List<Image>();

    private void OnEnable()
    {
        CacheImagenes();
        Preparar();
        rutina = StartCoroutine(Reproducir());
    }

    private void OnDisable()
    {
        if (rutina != null)
            StopCoroutine(rutina);

        rutina = null;

        MatarTweens();
        Preparar();
    }

    private void CacheImagenes()
    {
        imagenesPlantas.Clear();

        foreach (PlantaEtiqueta elemento in elementos)
        {
            Image imagen = elemento != null && elemento.planta != null
                ? elemento.planta.GetComponent<Image>()
                : null;

            imagenesPlantas.Add(imagen);
        }
    }

    /// <summary>Deja plantas invisibles y etiquetas ocultas antes de reproducir.</summary>
    private void Preparar()
    {
        for (int i = 0; i < elementos.Count; i++)
        {
            PlantaEtiqueta elemento = elementos[i];

            if (elemento == null)
                continue;

            if (elemento.planta != null)
            {
                elemento.planta.Rewind();

                RectTransform rect = elemento.planta.transform as RectTransform;

                if (rect != null)
                    rect.localScale = Vector3.one * escalaInicialPlanta;

                Image imagen = i < imagenesPlantas.Count ? imagenesPlantas[i] : null;

                if (imagen != null)
                {
                    Color color = imagen.color;
                    color.a = 0f;
                    imagen.color = color;
                }
            }

            if (elemento.etiqueta != null)
            {
                elemento.etiqueta.DOKill();
                elemento.etiqueta.alpha = 0f;
                elemento.etiqueta.transform.localScale = Vector3.one * escalaInicialEtiqueta;
                elemento.etiqueta.gameObject.SetActive(false);
            }
        }
    }

    private IEnumerator Reproducir()
    {
        // Deja que todos los OnEnable de Anima corran antes de disparar.
        yield return null;

        // Las plantas arrancan todas juntas: el escalonado lo da el delay de Anima.
        foreach (PlantaEtiqueta elemento in elementos)
            if (elemento != null && elemento.planta != null)
                elemento.planta.RewindAndActiveAnimation();

        float transcurrido = 0f;

        for (int i = 0; i < elementos.Count; i++)
        {
            PlantaEtiqueta elemento = elementos[i];

            if (elemento == null || elemento.planta == null)
                continue;

            AnimationAssistant aux = PrimerAssistant(elemento.planta);
            float delay = aux != null ? Mathf.Max(0f, aux.delay) : 0f;
            float duracion = aux != null ? Mathf.Max(0f, aux.timeAnimation) : 0.5f;
            float objetivo = delay + duracion + retardoEtiqueta;

            if (objetivo > transcurrido)
            {
                yield return new WaitForSeconds(objetivo - transcurrido);
                transcurrido = objetivo;
            }

            RevelarEtiqueta(elemento.etiqueta);
        }

        rutina = null;
    }

    private void RevelarEtiqueta(CanvasGroup etiqueta)
    {
        if (etiqueta == null)
            return;

        etiqueta.DOKill();
        etiqueta.gameObject.SetActive(true);
        etiqueta.alpha = alphaInicialEtiqueta;
        etiqueta.transform.localScale = Vector3.one * escalaInicialEtiqueta;

        etiqueta.DOFade(1f, duracionEtiqueta).SetEase(Ease.OutQuad);
        etiqueta.transform.DOScale(Vector3.one, duracionEtiqueta).SetEase(easeEtiqueta);
    }

    private void MatarTweens()
    {
        foreach (PlantaEtiqueta elemento in elementos)
        {
            if (elemento == null)
                continue;

            if (elemento.planta != null)
                elemento.planta.Rewind();

            if (elemento.etiqueta != null)
                elemento.etiqueta.DOKill();
        }
    }

    private static AnimationAssistant PrimerAssistant(AnimationUIController planta)
    {
        List<AnimationAssistant> lista = planta.GetList();
        return lista != null && lista.Count > 0 ? lista[0] : null;
    }
}
