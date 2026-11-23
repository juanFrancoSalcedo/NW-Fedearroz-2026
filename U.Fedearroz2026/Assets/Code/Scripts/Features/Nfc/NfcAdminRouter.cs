using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Abre la escena de administración NFC recordando desde qué escena se entró,
/// para que el botón "Volver" del admin regrese al lugar correcto.
/// </summary>
public static class NfcAdminRouter
{
    private const string ClaveOrigen = "nfc.admin.origen";

    public static void Abrir(string escenaAdmin)
    {
        if (string.IsNullOrEmpty(escenaAdmin))
        {
            Debug.LogError("[Admin NFC] No hay escena admin configurada.");
            return;
        }

        string origen = SceneManager.GetActiveScene().name;
        PlayerPrefs.SetString(ClaveOrigen, origen);
        PlayerPrefs.Save();

        Debug.Log($"[Admin NFC] Abriendo '{escenaAdmin}' desde '{origen}'.");
        SceneManager.LoadScene(NombreEscena(escenaAdmin), LoadSceneMode.Single);
    }

    public static void Volver(string escenaPorDefecto)
    {
        string origen = PlayerPrefs.GetString(ClaveOrigen, string.Empty);
        if (string.IsNullOrEmpty(origen))
            origen = escenaPorDefecto;

        if (string.IsNullOrEmpty(origen))
        {
            Debug.LogError("[Admin NFC] No se sabe a qué escena volver.");
            return;
        }

        SceneManager.LoadScene(NombreEscena(origen), LoadSceneMode.Single);
    }

    public static string NombreEscena(string ruta)
    {
        if (string.IsNullOrEmpty(ruta))
            return string.Empty;

        return Path.GetFileNameWithoutExtension(ruta);
    }
}
