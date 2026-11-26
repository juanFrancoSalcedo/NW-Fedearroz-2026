using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Línea de progreso simple basada en tiempo.
/// Rellena una Image (Filled / Horizontal) durante "duracion" segundos,
/// después de un "retardo" opcional. No depende de la animación real.
/// </summary>
public class ProgressLineTimer : MonoBehaviour
{
    /// <summary>Se dispara cuando la línea llega al final (o en cada ciclo si loop está activo).</summary>
    public event System.Action OnCompleted;

    [Tooltip("Image que se rellena (Type=Filled, FillMethod=Horizontal).")]
    [SerializeField] private Image relleno;

    [Tooltip("Segundos de espera antes de empezar a llenar.")]
    [SerializeField] private float retardo = 0f;

    [Tooltip("Segundos que tarda la línea en llenarse.")]
    [SerializeField] private float duracion = 3.5f;

    [Tooltip("Si está activo, vuelve a empezar al terminar.")]
    [SerializeField] private bool loop = false;

    [Tooltip("Arranca sola al activarse el objeto.")]
    [SerializeField] private bool iniciarAlActivar = true;

    private float tiempo;
    private bool activo;

    private void Awake()
    {
        if (relleno == null)
            relleno = GetComponent<Image>();
    }

    private void OnEnable()
    {
        if (iniciarAlActivar)
            Reiniciar();
    }

    public void Reiniciar()
    {
        tiempo = 0f;
        activo = true;
        enabled = true;

        if (relleno != null)
            relleno.fillAmount = 0f;
    }

    private void Update()
    {
        if (!activo || relleno == null || duracion <= 0f)
            return;

        tiempo += Time.unscaledDeltaTime;

        if (tiempo < retardo)
            return;

        float t = Mathf.Clamp01((tiempo - retardo) / duracion);
        relleno.fillAmount = t;

        if (t < 1f)
            return;

        OnCompleted?.Invoke();

        if (loop)
        {
            tiempo = retardo;
            relleno.fillAmount = 0f;
        }
        else
        {
            activo = false;
            enabled = false;
        }
    }
}
