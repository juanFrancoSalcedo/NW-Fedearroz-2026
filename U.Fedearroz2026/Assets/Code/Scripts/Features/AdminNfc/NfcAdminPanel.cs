using System;
using System.Collections.Generic;
using B_Extensions;
using TMPro;
using UnityEngine;

/// <summary>
/// Controlador de las pantallas de administración NFC (AdminHolobox / AdminRuleta).
/// Lista los destinos, espera la tarjeta física, guarda el UID en <see cref="NfcAdminStore"/>,
/// avisa conflictos y permite volver a la escena de origen.
/// </summary>
public class NfcAdminPanel : MonoBehaviour
{
    [Header("Identidad")]
    [Tooltip("Clave del proyecto en NfcAdminStore: holobox | ruleta.")]
    [SerializeField] private string proyecto = "holobox";
    [SerializeField] private string titulo = "ADMIN NFC · HOLOBOX";
    [SerializeField] private string ayuda = "Elija un destino y acerque la tarjeta NFC.";
    [ListToEnumEditor(typeof(NfcEscenasBuild), nameof(NfcEscenasBuild.listScenes))]
    [SerializeField] private string escenaOrigenPorDefecto = "Holobox";
    [SerializeField] private string etiquetaVolver = "VOLVER";

    [Header("UI")]
    [SerializeField] private TMP_Text textoTitulo;
    [SerializeField] private TMP_Text textoAyuda;
    [SerializeField] private TMP_Text textoVolver;
    [SerializeField] private List<CardNfcSlot> filas = new List<CardNfcSlot>();
    [SerializeField] private TextNfcEstado estado;

    [Header("Captura")]
    [SerializeField] private NfcCapture captura;
    [SerializeField] private bool guardarNdef = true;

    [Header("Grabación NDEF (Ruleta)")]
    [Tooltip("Permite escribir el valor NDEF en tarjetas nuevas desde el admin.")]
    [SerializeField] private bool permitirGrabar = false;

    [Tooltip("Lector NFC de la escena (NFCReaderAndroid) que ejecuta la grabación.")]
    [SerializeField] private NFCReaderAndroid lector;

    [Header("Valores por defecto de la escena (sólo lectura)")]
    [SerializeField] private List<SlotPorDefecto> porDefecto = new List<SlotPorDefecto>();

    [Serializable]
    public class SlotPorDefecto
    {
        public string clave;
        public string uid;
    }

    private string slotPendiente = string.Empty;

#if UNITY_EDITOR
    private void OnValidate() => NfcEscenasBuild.Refrescar();
#endif

    private void Start()
    {
        if (textoTitulo != null) textoTitulo.text = titulo;
        if (textoAyuda != null) textoAyuda.text = ayuda;
        if (textoVolver != null) textoVolver.text = etiquetaVolver;

        RefrescarTodo();
        estado?.Mostrar("Pulse ASIGNAR en un destino para vincular esa tarjeta física.", TipoEstadoNfc.Neutro);
    }

    private void OnEnable()
    {
        if (captura != null)
        {
            captura.OnCaptura.RemoveListener(HandleCaptura);
            captura.OnCaptura.AddListener(HandleCaptura);
        }

        if (lector != null)
            lector.OnEscrituraResultado += HandleEscrituraResultado;
    }

    private void OnDisable()
    {
        if (captura != null)
            captura.OnCaptura.RemoveListener(HandleCaptura);

        if (lector != null)
        {
            lector.OnEscrituraResultado -= HandleEscrituraResultado;
            lector.CancelarEscritura();
        }
    }

    // ---------- Botones ----------

    public void Asignar(string clave)
    {
        if (captura == null)
        {
            estado?.Mostrar("No hay NfcCapture en la escena.", TipoEstadoNfc.Error);
            return;
        }

        lector?.CancelarEscritura();

        slotPendiente = clave;
        captura.IniciarAsignacion(clave);
        RefrescarTodo();
        estado?.Mostrar($"Acerque la tarjeta para \"{clave}\"...", TipoEstadoNfc.Esperando);
    }

    public void Verificar(string clave)
    {
        if (captura == null)
        {
            estado?.Mostrar("No hay NfcCapture en la escena.", TipoEstadoNfc.Error);
            return;
        }

        lector?.CancelarEscritura();

        slotPendiente = clave;
        captura.IniciarVerificacion(clave);
        RefrescarTodo();
        estado?.Mostrar($"Acerque la tarjeta de \"{clave}\" para verificar...", TipoEstadoNfc.Esperando);
    }

    public void Grabar(string clave)
    {
        if (!permitirGrabar)
            return;

        if (Application.platform != RuntimePlatform.Android)
        {
            estado?.Mostrar("La grabación NDEF sólo funciona desde el teléfono (Android).", TipoEstadoNfc.Error);
            return;
        }

        if (lector == null)
        {
            estado?.Mostrar("Falta el lector NFC (NFCReaderAndroid) en la escena.", TipoEstadoNfc.Error);
            return;
        }

        if (captura == null)
        {
            estado?.Mostrar("Falta NfcCapture en la escena.", TipoEstadoNfc.Error);
            return;
        }

        lector.SolicitarEscritura(clave);
        slotPendiente = clave;
        captura.IniciarGrabacion(clave);
        RefrescarTodo();
        estado?.Mostrar($"Acerque una tarjeta NUEVA (NTAG) y manténgala para grabar NDEF \"{clave}\"...", TipoEstadoNfc.Esperando);
    }

    public void Limpiar(string clave)
    {
        NfcAdminStore.Clear(proyecto, clave);

        if (slotPendiente == clave)
        {
            captura?.Cancelar();
            lector?.CancelarEscritura();
            slotPendiente = string.Empty;
        }

        RefrescarTodo();
        estado?.Mostrar($"\"{clave}\" quedó libre (vuelve al valor por defecto de la escena).", TipoEstadoNfc.Neutro);
    }

    public void Restaurar()
    {
        List<string> claves = new List<string>();
        foreach (CardNfcSlot fila in filas)
            if (fila != null)
                claves.Add(fila.Clave);

        NfcAdminStore.ClearTodo(proyecto, claves);

        captura?.Cancelar();
        lector?.CancelarEscritura();
        slotPendiente = string.Empty;
        RefrescarTodo();
        estado?.Mostrar("Valores restaurados: se usan las tarjetas configuradas en la escena.", TipoEstadoNfc.Neutro);
    }

    public void Volver() => NfcAdminRouter.Volver(escenaOrigenPorDefecto);

    // ---------- Lectura NFC ----------

    private void HandleCaptura(NfcCaptura capturaNfc)
    {
        string slot = slotPendiente;

        if (string.IsNullOrEmpty(slot) && captura != null)
            slot = captura.Slot;

        if (string.IsNullOrEmpty(slot))
            return;

        // La grabación se resuelve cuando el lector reporta el resultado
        if (captura != null && captura.Modo == ModoCaptura.Grabar)
            return;

        string detalle = $"Leído: {capturaNfc.Uid}";
        if (!string.IsNullOrEmpty(capturaNfc.Contenido) && capturaNfc.Contenido != capturaNfc.Uid)
            detalle += $"  ·  NDEF: {capturaNfc.Contenido}";

        if (captura != null && captura.Modo == ModoCaptura.Verificar)
        {
            string guardado = NfcAdminStore.GetUid(proyecto, slot);
            string efectivo = UidEfectivo(slot);

            if (!string.IsNullOrEmpty(guardado) && guardado == capturaNfc.Uid)
                estado?.Mostrar($"OK: la tarjeta corresponde a \"{slot}\".\n{detalle}", TipoEstadoNfc.Ok);
            else if (!string.IsNullOrEmpty(guardado))
                estado?.Mostrar($"Esta tarjeta NO es la de \"{slot}\".\n{detalle}", TipoEstadoNfc.Error);
            else if (!string.IsNullOrEmpty(efectivo) && efectivo == capturaNfc.Uid)
                estado?.Mostrar($"OK: corresponde al valor por defecto de \"{slot}\".\n{detalle}", TipoEstadoNfc.Ok);
            else
                estado?.Mostrar($"\"{slot}\" no tiene tarjeta asignada.\n{detalle}", TipoEstadoNfc.Error);

            TerminarEspera();
            return;
        }

        // Modo asignar: no permitir que una tarjeta quede en dos destinos.
        CardNfcSlot dueno = null;
        foreach (CardNfcSlot fila in filas)
        {
            if (fila == null || fila.Clave == slot)
                continue;

            if (UidEfectivo(fila.Clave) == capturaNfc.Uid)
            {
                dueno = fila;
                break;
            }
        }

        if (dueno != null)
        {
            estado?.Mostrar($"Esa tarjeta ya es de \"{dueno.Clave}\". Acerque otra.\n{detalle}", TipoEstadoNfc.Error);
            return; // se queda esperando la misma tarjeta
        }

        NfcAdminStore.SetUid(proyecto, slot, capturaNfc.Uid);

        if (guardarNdef && !string.IsNullOrEmpty(capturaNfc.Contenido) && capturaNfc.Contenido != capturaNfc.Uid)
            NfcAdminStore.SetContenido(proyecto, slot, capturaNfc.Contenido);

        string aviso = capturaNfc.EsUidValido ? string.Empty : "\n(aviso: el formato no son 14 caracteres hex)";
        estado?.Mostrar($"Listo: \"{slot}\" quedó con la tarjeta {capturaNfc.Uid}.{aviso}", TipoEstadoNfc.Ok);

        TerminarEspera();
    }

    private void TerminarEspera()
    {
        captura?.Cancelar();
        lector?.CancelarEscritura();
        slotPendiente = string.Empty;
        RefrescarTodo();
    }

    private void HandleEscrituraResultado(NFCReaderAndroid.ResultadoEscritura resultado)
    {
        if (captura == null || captura.Modo != ModoCaptura.Grabar)
            return;

        string slot = slotPendiente;
        if (string.IsNullOrEmpty(slot))
            return;

        if (!resultado.Ok)
        {
            estado?.Mostrar($"No se pudo grabar \"{resultado.Texto}\": {resultado.Error}", TipoEstadoNfc.Error);
            TerminarEspera();
            return;
        }

        NfcAdminStore.SetUid(proyecto, slot, resultado.Uid);
        NfcAdminStore.SetContenido(proyecto, slot, resultado.Texto);

        estado?.Mostrar($"Tarjeta grabada: NDEF \"{resultado.Texto}\" · vinculada a \"{slot}\".", TipoEstadoNfc.Ok);
        TerminarEspera();
    }

    private void RefrescarTodo()
    {
        foreach (CardNfcSlot fila in filas)
        {
            if (fila == null)
                continue;

            string guardado = NfcAdminStore.GetUid(proyecto, fila.Clave);
            string porDefectoUid = UidPorDefecto(fila.Clave);
            string visible = string.IsNullOrEmpty(guardado) ? porDefectoUid : guardado;
            bool esPorDefecto = string.IsNullOrEmpty(guardado) && !string.IsNullOrEmpty(porDefectoUid);

            EstadoSlot estadoFila = fila.Clave == slotPendiente
                ? EstadoSlot.Esperando
                : string.IsNullOrEmpty(guardado) ? EstadoSlot.Libre : EstadoSlot.Asignado;

            fila.Mostrar(visible, estadoFila, esPorDefecto);
        }
    }

    private string UidPorDefecto(string clave)
    {
        foreach (SlotPorDefecto slot in porDefecto)
            if (slot != null && slot.clave == clave)
                return slot.uid ?? string.Empty;

        return string.Empty;
    }

    private string UidEfectivo(string clave)
    {
        string guardado = NfcAdminStore.GetUid(proyecto, clave);
        return string.IsNullOrEmpty(guardado) ? UidPorDefecto(clave) : guardado;
    }
}
