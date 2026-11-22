using TMPro;
using UnityEngine;

public enum TipoEstadoNfc
{
    Neutro,
    Esperando,
    Ok,
    Error
}

/// <summary>
/// Texto de estado del Admin NFC con color según el resultado de la operación.
/// </summary>
public class TextNfcEstado : MonoBehaviour
{
    [SerializeField] private TMP_Text texto;

    [Header("Colores (paleta)")]
    [SerializeField] private Color colorNeutro = new Color(0.73f, 0.89f, 0.83f, 1f);
    [SerializeField] private Color colorEsperando = new Color(0.235f, 0.624f, 0.745f, 1f);
    [SerializeField] private Color colorOk = new Color(0f, 1f, 0.588f, 1f);
    [SerializeField] private Color colorError = new Color(0.722f, 0.184f, 0.184f, 1f);

    public void Mostrar(string mensaje, TipoEstadoNfc tipo)
    {
        if (texto == null)
            return;

        texto.text = mensaje ?? string.Empty;

        switch (tipo)
        {
            case TipoEstadoNfc.Esperando: texto.color = colorEsperando; break;
            case TipoEstadoNfc.Ok: texto.color = colorOk; break;
            case TipoEstadoNfc.Error: texto.color = colorError; break;
            default: texto.color = colorNeutro; break;
        }
    }
}
