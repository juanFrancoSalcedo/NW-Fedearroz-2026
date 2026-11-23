using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public enum ModoCaptura
{
    Ninguno,
    Asignar,
    Verificar,
    Grabar
}

[Serializable]
public struct NfcCaptura
{
    public string Crudo;      // tal cual llegó (hex del ESP32 o UID/NDEF de Android)
    public string Uid;        // normalizado, mayúsculas
    public string Contenido;  // NDEF leído (sólo Android)
    public bool EsUidValido;  // 14 caracteres hexadecimales
}

/// <summary>
/// Captura una lectura NFC desde cualquiera de las dos vías del proyecto:
/// - Holobox (Windows): el ESP32 se comporta como teclado HID y "teclea" el UID + salto de línea.
/// - Ruleta (Android): NFCReaderAndroid publica el tag en NfcService.
/// Sólo emite mientras el Admin está esperando una tarjeta (IniciarAsignacion / IniciarVerificacion).
/// </summary>
[DisallowMultipleComponent]
public class NfcCapture : MonoBehaviour
{
    [Header("Lectura")]
    [Tooltip("Escucha también el lector Android (NfcService).")]
    [SerializeField] private bool suscribirAndroid = true;

    [Tooltip("Ignora la misma lectura repetida dentro de esta ventana.")]
    [SerializeField] private float debounceSegundos = 0.7f;

    [Tooltip("Respaldo: si el lector no manda salto de línea, cierra la lectura tras esta pausa.")]
    [SerializeField] private float esperaFinBuffer = 0.15f;

    [Header("Eventos")]
    [SerializeField] private UnityEvent<NfcCaptura> onCaptura = new UnityEvent<NfcCaptura>();

    private readonly List<Keyboard> teclados = new List<Keyboard>();
    private string buffer = string.Empty;
    private float ultimoCaracter;
    private float ultimaEmision = -100f;
    private string ultimoCrudo = string.Empty;

    public ModoCaptura Modo { get; private set; } = ModoCaptura.Ninguno;
    public string Slot { get; private set; } = string.Empty;
    public bool Esperando => Modo != ModoCaptura.Ninguno;
    public UnityEvent<NfcCaptura> OnCaptura => onCaptura;

    // ---------- Ciclo de vida ----------

    private void OnEnable()
    {
        if (suscribirAndroid)
            NfcService.OnTagRead += HandleTagRead;

        BindTeclados();
    }

    private void OnDisable()
    {
        NfcService.OnTagRead -= HandleTagRead;
        UnbindTeclados();
        Cancelar();
    }

    private void Update()
    {
        BindTeclados();

        if (buffer.Length > 0 && Time.unscaledTime - ultimoCaracter > esperaFinBuffer)
            Finalizar(buffer);
    }

    // ---------- API del Admin ----------

    public void IniciarAsignacion(string slot)
    {
        Modo = ModoCaptura.Asignar;
        Slot = slot ?? string.Empty;
        buffer = string.Empty;
        Debug.Log($"[NFC] Esperando tarjeta para asignar: {Slot}");
    }

    public void IniciarVerificacion(string slot)
    {
        Modo = ModoCaptura.Verificar;
        Slot = slot ?? string.Empty;
        buffer = string.Empty;
        Debug.Log($"[NFC] Esperando tarjeta para verificar: {Slot}");
    }

    public void IniciarGrabacion(string slot)
    {
        Modo = ModoCaptura.Grabar;
        Slot = slot ?? string.Empty;
        buffer = string.Empty;
        Debug.Log($"[NFC] Esperando tarjeta NUEVA para grabar NDEF: {Slot}");
    }

    public void Cancelar()
    {
        Modo = ModoCaptura.Ninguno;
        Slot = string.Empty;
        buffer = string.Empty;
    }

    /// <summary>Entrada manual (pruebas en Editor o lectura inyectada por otro sistema).</summary>
    public void Simular(string crudo)
    {
        if (!Esperando)
            return;

        Finalizar(crudo);
    }

    // ---------- Teclado HID (ESP32 en Windows) ----------

    private void BindTeclados()
    {
        for (int i = teclados.Count - 1; i >= 0; i--)
        {
            Keyboard teclado = teclados[i];
            if (teclado == null || !teclado.added)
            {
                if (teclado != null)
                    teclado.onTextInput -= HandleTextInput;

                teclados.RemoveAt(i);
            }
        }

        foreach (InputDevice device in InputSystem.devices)
        {
            if (device is Keyboard teclado && !teclados.Contains(teclado))
            {
                teclado.onTextInput += HandleTextInput;
                teclados.Add(teclado);
            }
        }
    }

    private void UnbindTeclados()
    {
        foreach (Keyboard teclado in teclados)
            if (teclado != null)
                teclado.onTextInput -= HandleTextInput;

        teclados.Clear();
    }

    private void HandleTextInput(char c)
    {
        if (!Esperando)
            return;

        if (EsHex(c))
        {
            buffer += c;
            ultimoCaracter = Time.unscaledTime;
            return;
        }

        if ((c == '\n' || c == '\r') && buffer.Length > 0)
            Finalizar(buffer);
    }

    // ---------- Lector Android ----------

    private void HandleTagRead(NfcModel modelo)
    {
        if (!Esperando)
            return;

        string uid = (modelo.Uid ?? string.Empty).Trim().ToUpperInvariant();
        Emitir(new NfcCaptura
        {
            Crudo = uid,
            Uid = uid,
            Contenido = modelo.Contenido,
            EsUidValido = EsUidValido(uid)
        });
    }

    // ---------- Común ----------

    private void Finalizar(string crudo)
    {
        string valor = (crudo ?? string.Empty).Trim();
        buffer = string.Empty;

        if (!Esperando || string.IsNullOrEmpty(valor))
            return;

        Emitir(new NfcCaptura
        {
            Crudo = valor,
            Uid = valor.ToUpperInvariant(),
            Contenido = string.Empty,
            EsUidValido = EsUidValido(valor)
        });
    }

    private void Emitir(NfcCaptura captura)
    {
        if (!string.IsNullOrEmpty(captura.Uid) &&
            captura.Uid == ultimoCrudo &&
            Time.unscaledTime - ultimaEmision < debounceSegundos)
            return;

        ultimoCrudo = captura.Uid;
        ultimaEmision = Time.unscaledTime;

        Debug.Log($"[NFC] Captura: Uid={captura.Uid} NDEF={captura.Contenido} valido={captura.EsUidValido}");
        onCaptura?.Invoke(captura);
    }

    private static bool EsHex(char c) =>
        (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');

    private static bool EsUidValido(string valor)
    {
        if (string.IsNullOrEmpty(valor) || valor.Length != 14)
            return false;

        foreach (char c in valor)
            if (!EsHex(c))
                return false;

        return true;
    }
}
