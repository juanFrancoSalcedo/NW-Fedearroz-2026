using UnityEngine;

/// <summary>
/// Controla las pantallas de detalle que se abren desde el menú de Target 2 (MockUp2.0).
/// Al activarse el panel siempre vuelve al menú.
/// </summary>
public class Target2DetailController : MonoBehaviour
{
    [SerializeField] private GameObject menuScreen;

    [Header("Detalles")]
    [SerializeField] private GameObject detailAltaTemperatura;
    [SerializeField] private GameObject detailBajaTemperatura;
    [SerializeField] private GameObject detailAltaRadiacion;
    [SerializeField] private GameObject detailBajaRadiacion;
    [SerializeField] private GameObject detailAltaPresionEnfermedades;
    [SerializeField] private GameObject detailBajaPresionEnfermedades;
    [SerializeField] private GameObject detailBeneficio;
    [SerializeField] private GameObject detailRiego;
    [SerializeField] private GameObject detailSecano;

    private void OnEnable()
    {
        // Al entrar al Target 2 primero corre la intro; el menu se muestra al terminar el video.
        OcultarMenu();
    }

    /// <summary>Abre el detalle de "Alta temperatura" (MockUp2.2).</summary>
    public void AbrirDetalle()
    {
        Abrir(detailAltaTemperatura);
    }

    /// <summary>Abre el detalle de "Baja temperatura".</summary>
    public void AbrirBajaTemperatura()
    {
        Abrir(detailBajaTemperatura);
    }

    /// <summary>Abre el detalle de "Alta radiación".</summary>
    public void AbrirAltaRadiacion()
    {
        Abrir(detailAltaRadiacion);
    }

    /// <summary>Abre el detalle de "Baja radiación".</summary>
    public void AbrirBajaRadiacion()
    {
        Abrir(detailBajaRadiacion);
    }

    /// <summary>Abre el detalle de "Alta presión de enfermedades".</summary>
    public void AbrirAltaPresionEnfermedades()
    {
        Abrir(detailAltaPresionEnfermedades);
    }

    /// <summary>Abre el detalle de "Baja presión de enfermedades".</summary>
    public void AbrirBajaPresionEnfermedades()
    {
        Abrir(detailBajaPresionEnfermedades);
    }

    /// <summary>Abre la pantalla de beneficios (MockUp2.1).</summary>
    public void AbrirBeneficio()
    {
        Abrir(detailBeneficio);
    }

    /// <summary>Abre el detalle de "Sistema de siembra: Riego".</summary>
    public void AbrirRiego()
    {
        Abrir(detailRiego);
    }

    /// <summary>Abre el detalle de "Sistema de siembra: Secano".</summary>
    public void AbrirSecano()
    {
        Abrir(detailSecano);
    }

    public void CerrarDetalle()
    {
        MostrarMenu();
    }

    private void Abrir(GameObject detail)
    {
        if (menuScreen != null)
            menuScreen.SetActive(false);

        if (detailAltaTemperatura != null)
            detailAltaTemperatura.SetActive(detail == detailAltaTemperatura);

        if (detailBajaTemperatura != null)
            detailBajaTemperatura.SetActive(detail == detailBajaTemperatura);

        if (detailAltaRadiacion != null)
            detailAltaRadiacion.SetActive(detail == detailAltaRadiacion);

        if (detailBajaRadiacion != null)
            detailBajaRadiacion.SetActive(detail == detailBajaRadiacion);

        if (detailAltaPresionEnfermedades != null)
            detailAltaPresionEnfermedades.SetActive(detail == detailAltaPresionEnfermedades);

        if (detailBajaPresionEnfermedades != null)
            detailBajaPresionEnfermedades.SetActive(detail == detailBajaPresionEnfermedades);

        if (detailBeneficio != null)
            detailBeneficio.SetActive(detail == detailBeneficio);

        if (detailRiego != null)
            detailRiego.SetActive(detail == detailRiego);

        if (detailSecano != null)
            detailSecano.SetActive(detail == detailSecano);

        if (detail != null)
            detail.SetActive(true);
    }

    private void MostrarMenu()
    {
        if (menuScreen != null)
            menuScreen.SetActive(true);

        OcultarDetalles();
    }

    private void OcultarMenu()
    {
        if (menuScreen != null)
            menuScreen.SetActive(false);

        OcultarDetalles();
    }

    private void OcultarDetalles()
    {
        if (detailAltaTemperatura != null)
            detailAltaTemperatura.SetActive(false);

        if (detailBajaTemperatura != null)
            detailBajaTemperatura.SetActive(false);

        if (detailAltaRadiacion != null)
            detailAltaRadiacion.SetActive(false);

        if (detailBajaRadiacion != null)
            detailBajaRadiacion.SetActive(false);

        if (detailAltaPresionEnfermedades != null)
            detailAltaPresionEnfermedades.SetActive(false);

        if (detailBajaPresionEnfermedades != null)
            detailBajaPresionEnfermedades.SetActive(false);

        if (detailBeneficio != null)
            detailBeneficio.SetActive(false);

        if (detailRiego != null)
            detailRiego.SetActive(false);

        if (detailSecano != null)
            detailSecano.SetActive(false);
    }
}
