using System.Collections;
using DG.Tweening;
using UnityEngine;

/// <summary>
/// Muestra las etiquetas verdes de la intro del Target 2 después de que los marcos
/// terminan su órbita, y las apaga antes de que empiece el retroceso.
/// </summary>
public class IntroTarget2Labels : MonoBehaviour
{
    [SerializeField] private CanvasGroup[] etiquetas = new CanvasGroup[0];

    [Tooltip("Menú que se oculta mientras se reproduce la intro (se vuelve a mostrar al final del video).")]
    [SerializeField] private GameObject menuOcultar;

    [Header("Tiempos")]
    [Tooltip("Segundos desde que aparece la intro hasta que sale la primera etiqueta.")]
    [SerializeField] private float retardo = 5.8f;

    [SerializeField] private float duracionFade = 0.35f;
    [SerializeField] private float separacion = 0.2f;

    [Tooltip("Segundos que quedan visibles todas las etiquetas.")]
    [SerializeField] private float tiempoVisible = 8.5f;

    private Coroutine rutina;

    private void OnEnable()
    {
        if (menuOcultar != null)
            menuOcultar.SetActive(false);

        Apagar();

        if (isActiveAndEnabled)
            rutina = StartCoroutine(Secuencia());
    }

    private void OnDisable()
    {
        if (rutina != null)
        {
            StopCoroutine(rutina);
            rutina = null;
        }

        Apagar();
    }

    private IEnumerator Secuencia()
    {
        yield return new WaitForSecondsRealtime(retardo);

        foreach (CanvasGroup etiqueta in etiquetas)
        {
            if (etiqueta == null)
                continue;

            etiqueta.DOFade(1f, duracionFade).SetUpdate(true);
            yield return new WaitForSecondsRealtime(duracionFade + separacion);
        }

        yield return new WaitForSecondsRealtime(tiempoVisible);

        foreach (CanvasGroup etiqueta in etiquetas)
        {
            if (etiqueta != null)
                etiqueta.DOFade(0f, duracionFade).SetUpdate(true);
        }

        rutina = null;
    }

    private void Apagar()
    {
        foreach (CanvasGroup etiqueta in etiquetas)
        {
            if (etiqueta == null)
                continue;

            etiqueta.DOKill();
            etiqueta.alpha = 0f;
        }
    }
}
