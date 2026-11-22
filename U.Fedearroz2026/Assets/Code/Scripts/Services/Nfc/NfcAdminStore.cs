using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Persistencia del Admin NFC: vincula un slot (Target / ítem) con el UID de una tarjeta física.
/// Vive en PlayerPrefs para sobrevivir a cerrar la app y para poder configurarlo desde
/// otra escena (AdminHolobox / AdminRuleta) sin tocar los valores serializados del juego.
/// </summary>
public static class NfcAdminStore
{
    private const string Raiz = "nfc.admin.";

    private static string Clave(string proyecto, string slot, string campo) =>
        Raiz + proyecto + "." + campo + "." + slot;

    // ---------- UID (Holobox y Ruleta) ----------

    public static string GetUid(string proyecto, string slot)
    {
        if (string.IsNullOrEmpty(proyecto) || string.IsNullOrEmpty(slot))
            return string.Empty;

        return PlayerPrefs.GetString(Clave(proyecto, slot, "uid"), string.Empty);
    }

    public static bool TieneUid(string proyecto, string slot) => !string.IsNullOrEmpty(GetUid(proyecto, slot));

    public static void SetUid(string proyecto, string slot, string uid)
    {
        if (string.IsNullOrEmpty(proyecto) || string.IsNullOrEmpty(slot))
            return;

        string normalizado = (uid ?? string.Empty).Trim().ToUpperInvariant();
        PlayerPrefs.SetString(Clave(proyecto, slot, "uid"), normalizado);
        PlayerPrefs.Save();
    }

    // ---------- Contenido NDEF esperado (opcional, Ruleta) ----------

    public static string GetContenido(string proyecto, string slot)
    {
        if (string.IsNullOrEmpty(proyecto) || string.IsNullOrEmpty(slot))
            return string.Empty;

        return PlayerPrefs.GetString(Clave(proyecto, slot, "ndef"), string.Empty);
    }

    public static void SetContenido(string proyecto, string slot, string contenido)
    {
        if (string.IsNullOrEmpty(proyecto) || string.IsNullOrEmpty(slot))
            return;

        PlayerPrefs.SetString(Clave(proyecto, slot, "ndef"), (contenido ?? string.Empty).Trim());
        PlayerPrefs.Save();
    }

    // ---------- Baja ----------

    public static void Clear(string proyecto, string slot)
    {
        if (string.IsNullOrEmpty(proyecto) || string.IsNullOrEmpty(slot))
            return;

        PlayerPrefs.DeleteKey(Clave(proyecto, slot, "uid"));
        PlayerPrefs.DeleteKey(Clave(proyecto, slot, "ndef"));
        PlayerPrefs.Save();
    }

    public static void ClearTodo(string proyecto, IList<string> slots)
    {
        if (string.IsNullOrEmpty(proyecto) || slots == null)
            return;

        for (int i = 0; i < slots.Count; i++)
            Clear(proyecto, slots[i]);

        PlayerPrefs.Save();
    }
}
