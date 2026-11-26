using B_Extensions;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Botón de una opción de calidad. Hereda de BaseButtonAttendant y se suscribe
/// por código al CalidadVideoController del Target para abrir su video.
/// </summary>
[RequireComponent(typeof(Button))]
public class ButtonCalidadVideo : BaseButtonAttendant
{
    [SerializeField] private CalidadVideoController controlador;
    [SerializeField] private int indice;

    private void Awake()
    {
        if (controlador == null)
            controlador = FindFirstObjectByType<CalidadVideoController>(FindObjectsInactive.Include);

        buttonComponent.onClick.AddListener(Abrir);
    }

    private void OnDestroy()
    {
        if (buttonComponent != null)
            buttonComponent.onClick.RemoveListener(Abrir);
    }

    public void Abrir()
    {
        if (controlador != null)
            controlador.Abrir(indice);
    }
}
