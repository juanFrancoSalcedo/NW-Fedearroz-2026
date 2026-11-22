using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum EstadoSlot
{
    Libre,
    Esperando,
    Asignado
}

/// <summary>
/// Fila del Admin NFC: muestra el destino (Target / ítem) y la tarjeta asignada.
/// Sólo pinta; la lógica vive en <see cref="NfcAdminPanel"/>.
/// </summary>
public class CardNfcSlot : MonoBehaviour
{
    [SerializeField] private string clave = string.Empty;
    [SerializeField] private TMP_Text destino;
    [SerializeField] private TMP_Text valor;
    [SerializeField] private Image fondo;

    [Header("Colores de estado (paleta)")]
    [SerializeField] private Color colorLibre = new Color(1f, 1f, 1f, 0.05f);
    [SerializeField] private Color colorEsperando = new Color(0.235f, 0.624f, 0.745f, 0.28f);
    [SerializeField] private Color colorAsignado = new Color(0f, 1f, 0.588f, 0.18f);

    public string Clave => clave;

    public void Configurar(string claveSlot, string etiqueta)
    {
        clave = claveSlot;

        if (destino != null)
            destino.text = etiqueta;
    }

    public void Mostrar(string valorActual, EstadoSlot estado, bool porDefecto = false)
    {
        if (valor != null)
        {
            valor.text = string.IsNullOrEmpty(valorActual)
                ? "— sin asignar —"
                : "Tarjeta: " + valorActual + (porDefecto ? "  (por defecto)" : string.Empty);

            valor.color = string.IsNullOrEmpty(valorActual)
                ? new Color(1f, 1f, 1f, 0.45f)
                : new Color(0.73f, 0.89f, 0.83f, 1f);
        }

        if (fondo == null)
            return;

        switch (estado)
        {
            case EstadoSlot.Esperando: fondo.color = colorEsperando; break;
            case EstadoSlot.Asignado: fondo.color = colorAsignado; break;
            default: fondo.color = colorLibre; break;
        }
    }
}
