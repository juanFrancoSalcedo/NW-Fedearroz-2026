using B_Extensions;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Botón discreto que abre la escena de administración NFC tras varios clicks seguidos.
/// El primer click no cambia nada; a partir del segundo el botón se tiñe levemente
/// para confirmar el progreso y, al completar los clicks, hace un pulso corto y carga el admin.
/// </summary>
public class ButtonAdminNfc : BaseButtonAttendant
{
    [Header("Acceso")]
    [Tooltip("Clicks seguidos necesarios para entrar al admin.")]
    [SerializeField] private int clicksNecesarios = 3;

    [Tooltip("Si pasa este tiempo sin un click nuevo, se reinicia el contador.")]
    [SerializeField] private float ventanaSegundos = 2f;

    [Tooltip("Escena admin a abrir: se elige de las escenas habilitadas en Build Settings.")]
    [ListToEnumEditor(typeof(NfcEscenasBuild), nameof(NfcEscenasBuild.listScenes))]
    [SerializeField] private string escenaAdmin = string.Empty;

    [Tooltip("Escena a la que vuelve el admin si no se registró el origen.")]
    [ListToEnumEditor(typeof(NfcEscenasBuild), nameof(NfcEscenasBuild.listScenes))]
    [SerializeField] private string escenaOrigenPorDefecto = string.Empty;

    [Header("Feedback (colores de la paleta)")]
    [SerializeField] private Image fondo;

    [Tooltip("Reposo: casi invisible. #00FF96 con alfa bajo.")]
    [SerializeField] private Color colorReposo = new Color32(0, 255, 150, 22);

    [Tooltip("Desde el segundo click: un poco más visible.")]
    [SerializeField] private Color colorProgreso = new Color32(0, 255, 150, 110);

    [Tooltip("Pulso de confirmación antes de cargar la escena.")]
    [SerializeField] private Color colorConfirmacion = new Color32(60, 159, 190, 190);

    [Tooltip("Qué tan rápido se acerca al color objetivo.")]
    [SerializeField] private float velocidadTinte = 8f;

    [Tooltip("Duración del pulso de confirmación.")]
    [SerializeField] private float duracionConfirmacion = 0.15f;

    [Header("Entrada en VR / Android (Cardboard)")]
    [Tooltip("Cada toque del visor/pantalla cuenta como un click (Cardboard Api.IsTriggerPressed).")]
    [SerializeField] private bool usarTriggerCardboard = true;

    private int clicks;
    private float ultimoClick = -100f;
    private Color objetivo;
    private bool confirmando;
    private float inicioConfirmacion;

#if UNITY_EDITOR
    private void OnValidate() => NfcEscenasBuild.Refrescar();
#endif

    private void OnEnable()
    {
        if (fondo == null)
            fondo = GetComponent<Image>();

        clicks = 0;
        confirmando = false;
        objetivo = colorReposo;

        if (fondo != null)
            fondo.color = colorReposo;

        buttonComponent.onClick.RemoveListener(RegistrarClick);
        buttonComponent.onClick.AddListener(RegistrarClick);
    }

    private void OnDisable()
    {
        buttonComponent.onClick.RemoveListener(RegistrarClick);
        clicks = 0;
        confirmando = false;
    }

    private void Update()
    {
        if (fondo == null)
            return;

        if (usarTriggerCardboard)
            DetectarTriggerCardboard();

        if (confirmando)
        {
            if (Time.unscaledTime - inicioConfirmacion >= duracionConfirmacion)
            {
                confirmando = false;
                NfcAdminRouter.Abrir(escenaAdmin);
                return;
            }
        }
        else if (clicks > 0 && Time.unscaledTime - ultimoClick > ventanaSegundos)
        {
            clicks = 0;
            objetivo = colorReposo;
        }

        fondo.color = Color.Lerp(fondo.color, objetivo, Time.unscaledDeltaTime * velocidadTinte);
    }

    /// <summary>OnClick. También se puede invocar desde una prueba automatizada.</summary>
    public void RegistrarClick()
    {
        if (confirmando)
            return;

        float ahora = Time.unscaledTime;

        if (clicks > 0 && ahora - ultimoClick > ventanaSegundos)
            clicks = 0;

        ultimoClick = ahora;
        clicks++;

        if (clicks >= clicksNecesarios)
        {
            clicks = 0;
            confirmando = true;
            inicioConfirmacion = ahora;
            objetivo = colorConfirmacion;
            return;
        }

        objetivo = colorProgreso;
    }

    // ---------- Cardboard / VR ----------

    private static PropertyInfo propiedadTrigger;
    private static bool buscadoTrigger;

    private void DetectarTriggerCardboard()
    {
        if (!TryLeerTrigger(out bool presionado) || !presionado)
            return;

        // Cardboard ya devuelve "true" sólo en el frame en que empieza el toque,
        // así que cada pulsación cuenta como un click.
        RegistrarClick();
    }

    private static bool TryLeerTrigger(out bool presionado)
    {
        presionado = false;

        if (!buscadoTrigger)
        {
            buscadoTrigger = true;
            System.Type tipoApi = System.Type.GetType("Google.XR.Cardboard.Api, Google.XR.Cardboard");

            if (tipoApi != null)
                propiedadTrigger = tipoApi.GetProperty("IsTriggerPressed", BindingFlags.Public | BindingFlags.Static);
        }

        if (propiedadTrigger == null)
            return false;

        object valor = propiedadTrigger.GetValue(null);
        presionado = valor is bool b && b;
        return true;
    }
}
