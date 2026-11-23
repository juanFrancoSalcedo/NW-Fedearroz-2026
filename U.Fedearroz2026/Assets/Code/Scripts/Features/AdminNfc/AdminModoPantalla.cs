using System;
using UnityEngine;
using UnityEngine.XR.Management;

/// <summary>
/// Deja las escenas Admin como pantalla plana: detiene XR (Cardboard) si venía activo
/// y fija la orientación correcta para poder configurar las tarjetas fuera del visor.
/// </summary>
public class AdminModoPantalla : MonoBehaviour
{
    [Tooltip("true = vertical (AdminHolobox) · false = horizontal (AdminRuleta).")]
    [SerializeField] private bool vertical = false;

    [Tooltip("Detener XR al entrar al admin (necesario cuando se viene de la ruleta VR).")]
    [SerializeField] private bool detenerXR = true;

    private void Awake()
    {
        ConfigurarOrientacion();

        if (detenerXR)
            DetenerXR();
    }

    private void ConfigurarOrientacion()
    {
        try
        {
            Screen.autorotateToPortrait = vertical;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = !vertical;
            Screen.autorotateToLandscapeRight = !vertical;
            Screen.orientation = vertical ? ScreenOrientation.Portrait : ScreenOrientation.LandscapeLeft;
        }
        catch (Exception e)
        {
            Debug.LogWarning("[Admin NFC] No se pudo fijar la orientación: " + e.Message);
        }
    }

    private void DetenerXR()
    {
        try
        {
            XRGeneralSettings ajustes = XRGeneralSettings.Instance;
            XRManagerSettings manager = ajustes != null ? ajustes.Manager : null;

            if (manager == null || manager.activeLoader == null)
                return;

            manager.StopSubsystems();
            manager.DeinitializeLoader();
            Debug.Log("[Admin NFC] XR detenido: el admin se muestra como pantalla plana.");
        }
        catch (Exception e)
        {
            Debug.LogWarning("[Admin NFC] No se pudo detener XR: " + e.Message);
        }
    }
}
