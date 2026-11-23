using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class NFCReaderAndroid : MonoBehaviour
{
    [Tooltip("Opcional: objeto ControlNFC para compatibilidad con el flujo clásico (Proyecto B por UID).")]
    public ControlNFC control;

    public readonly struct ResultadoEscritura
    {
        public readonly string Texto;
        public readonly string Uid;
        public readonly bool Ok;
        public readonly string Error;

        public ResultadoEscritura(string texto, string uid, bool ok, string error)
        {
            Texto = texto;
            Uid = uid;
            Ok = ok;
            Error = error;
        }
    }

    AndroidJavaObject nfcAdapter;
    AndroidJavaObject activity;
    AndroidJavaProxy readerCallback;
    readonly Queue<NfcModel> lecturas = new Queue<NfcModel>();
    readonly Queue<ResultadoEscritura> escrituras = new Queue<ResultadoEscritura>();

    string textoPendiente = string.Empty;
    readonly object candado = new object();

    const int FLAG_READER_NFC_A = 0x01;

    bool isAndroid;

    /// <summary>Se dispara cuando termina una grabación NDEF (éxito o error).</summary>
    public event System.Action<ResultadoEscritura> OnEscrituraResultado;

    void Start()
    {
        isAndroid = Application.platform == RuntimePlatform.Android;

        if (!isAndroid)
        {
            enabled = false;
            return;
        }

        using (var cls = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            activity = cls.GetStatic<AndroidJavaObject>("currentActivity");

        using (var cls = new AndroidJavaClass("android.nfc.NfcAdapter"))
            nfcAdapter = cls.CallStatic<AndroidJavaObject>("getDefaultAdapter", activity);

        if (nfcAdapter == null)
            Debug.LogError("Este dispositivo no tiene NFC");

        readerCallback = new ReaderCallback(lecturas, escrituras, this);
        HabilitarReaderMode();
    }

    void OnApplicationFocus(bool focus)
    {
        if (!isAndroid || nfcAdapter == null) return;
        if (focus)
            HabilitarReaderMode();
        else
            activity.Call("runOnUiThread", new AndroidJavaRunnable(() =>
                nfcAdapter.Call("disableReaderMode", activity)));
    }

    /// <summary>
    /// Activa el modo lector. Se llama al arrancar (importante al cargar la escena Admin
    /// desde otra escena: OnApplicationFocus no siempre se dispara de nuevo).
    /// </summary>
    void HabilitarReaderMode()
    {
        if (!isAndroid || nfcAdapter == null || activity == null)
            return;

        try
        {
            activity.Call("runOnUiThread", new AndroidJavaRunnable(() =>
                nfcAdapter.Call("enableReaderMode", activity, readerCallback, FLAG_READER_NFC_A, null)));

            Debug.Log("[NFC] Reader mode activado.");
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("[NFC] No se pudo activar reader mode: " + e.Message);
        }
    }

    void Update()
    {
        if (!isAndroid) return;

        // Resultado de las grabaciones
        while (true)
        {
            ResultadoEscritura resultado;

            lock (escrituras)
            {
                if (escrituras.Count == 0)
                    break;

                resultado = escrituras.Dequeue();
            }

            Debug.Log($"[NFC] Grabación NDEF '{resultado.Texto}' -> {(resultado.Ok ? "OK" : resultado.Error)}");
            OnEscrituraResultado?.Invoke(resultado);
        }

        // Lecturas normales
        lock (lecturas)
        {
            while (lecturas.Count > 0)
            {
                NfcModel modelo = lecturas.Dequeue();

                NfcService.NotifyTag(modelo);

                if (control != null)
                    control.OnTagDetected(modelo.Uid);
            }
        }
    }

    // =====================================================================
    // Grabación NDEF
    // =====================================================================

    /// <summary>Deja preparado el texto que se escribirá en la próxima tarjeta que se acerque.</summary>
    public void SolicitarEscritura(string texto)
    {
        lock (candado)
            textoPendiente = texto ?? string.Empty;
    }

    public void CancelarEscritura()
    {
        lock (candado)
            textoPendiente = string.Empty;
    }

    public bool HayEscrituraPendiente
    {
        get { lock (candado) return !string.IsNullOrEmpty(textoPendiente); }
    }

    private string TomarTextoPendiente()
    {
        lock (candado)
        {
            string texto = textoPendiente;
            textoPendiente = string.Empty;
            return texto;
        }
    }

    private void EncolarEscritura(string texto, string uid, bool ok, string error)
    {
        lock (escrituras)
            escrituras.Enqueue(new ResultadoEscritura(texto, uid, ok, error));
    }

    private bool EscribirEnTag(AndroidJavaObject tag, string texto, out string error)
    {
        error = string.Empty;

        try
        {
            Debug.Log($"[NFC] Grabando NDEF '{texto}'...");

            using (var ndefClass = new AndroidJavaClass("android.nfc.tech.Ndef"))
            using (var ndef = ndefClass.CallStatic<AndroidJavaObject>("get", tag))
            {
                if (ndef != null)
                {
                    bool escribible = ndef.Call<bool>("isWritable");
                    int maximo = ndef.Call<int>("getMaxSize");
                    Debug.Log($"[NFC] Ndef encontrado. escribible={escribible} maxSize={maximo}");

                    if (!escribible)
                    {
                        error = "La tarjeta es de sólo lectura.";
                        return false;
                    }

                    ndef.Call("connect");

                    using (var mensajeJava = CrearMensajeTexto(texto))
                        ndef.Call("writeNdefMessage", mensajeJava);

                    string leido = LeerTextoNdef(ndef);
                    ndef.Call("close");

                    if (!string.Equals(leido, texto))
                    {
                        error = $"La tarjeta quedó con '{leido}' (se esperaba '{texto}').";
                        Debug.LogWarning("[NFC] " + error);
                        return false;
                    }

                    Debug.Log($"[NFC] Grabación verificada: '{leido}'");
                    return true;
                }
            }

            // Tarjeta sin formatear (NTAG en blanco)
            Debug.Log("[NFC] Sin Ndef: intentando formatear...");

            using (var formatableClass = new AndroidJavaClass("android.nfc.tech.NdefFormatable"))
            using (var formatable = formatableClass.CallStatic<AndroidJavaObject>("get", tag))
            {
                if (formatable == null)
                {
                    error = "La tarjeta no soporta NDEF.";
                    return false;
                }

                formatable.Call("connect");

                using (var mensajeJava = CrearMensajeTexto(texto))
                    formatable.Call("format", mensajeJava);

                formatable.Call("close");
                Debug.Log("[NFC] Tarjeta formateada y grabada.");
                return true;
            }
        }
        catch (System.Exception e)
        {
            error = e.Message;
            Debug.LogWarning("[NFC] Error grabando: " + e);
            return false;
        }
    }

    /// <summary>Crea un NdefMessage con un Text record (UTF-8, idioma "es") usando la API de Android.</summary>
    private static AndroidJavaObject CrearMensajeTexto(string texto)
    {
        IntPtr claseRecord = AndroidJNI.FindClass("android/nfc/NdefRecord");
        IntPtr metodo = AndroidJNI.GetStaticMethodID(
            claseRecord, "createTextRecord",
            "(Ljava/lang/String;Ljava/lang/String;)Landroid/nfc/NdefRecord;");

        jvalue[] args = new jvalue[2];
        args[0].l = AndroidJNI.NewStringUTF("es");
        args[1].l = AndroidJNI.NewStringUTF(texto ?? string.Empty);

        IntPtr record = AndroidJNI.CallStaticObjectMethod(claseRecord, metodo, args);

        AndroidJNI.DeleteLocalRef(args[0].l);
        AndroidJNI.DeleteLocalRef(args[1].l);

        IntPtr array = AndroidJNI.NewObjectArray(1, claseRecord, IntPtr.Zero);
        AndroidJNI.SetObjectArrayElement(array, 0, record);

        IntPtr claseMensaje = AndroidJNI.FindClass("android/nfc/NdefMessage");
        IntPtr constructor = AndroidJNI.GetMethodID(claseMensaje, "<init>", "([Landroid/nfc/NdefRecord;)V");

        jvalue[] argsMensaje = new jvalue[1];
        argsMensaje[0].l = array;

        IntPtr mensaje = AndroidJNI.NewObject(claseMensaje, constructor, argsMensaje);

        AndroidJNI.DeleteLocalRef(record);
        AndroidJNI.DeleteLocalRef(array);

        return new AndroidJavaObject(mensaje);
    }

    private static string LeerTextoNdef(AndroidJavaObject ndef)
    {
        AndroidJavaObject mensaje = null;

        try
        {
            mensaje = ndef.Call<AndroidJavaObject>("getNdefMessage");
        }
        catch
        {
            mensaje = ndef.Call<AndroidJavaObject>("getCachedNdefMessage");
        }

        if (mensaje == null)
            return string.Empty;

        using (mensaje)
        {
            var registros = mensaje.Call<AndroidJavaObject[]>("getRecords");

            foreach (var registro in registros)
            {
                using (registro)
                {
                    if (registro.Call<short>("getTnf") != 0x01)
                        continue;

                    byte[] tipo = registro.Call<byte[]>("getType");
                    if (tipo == null || tipo.Length != 1 || tipo[0] != 0x54)
                        continue;

                    byte[] payload = registro.Call<byte[]>("getPayload");
                    if (payload == null || payload.Length < 2)
                        return string.Empty;

                    int largoIdioma = payload[0] & 0x3F;
                    if (1 + largoIdioma >= payload.Length)
                        return string.Empty;

                    return Encoding.UTF8.GetString(payload, 1 + largoIdioma, payload.Length - 1 - largoIdioma);
                }
            }
        }

        return string.Empty;
    }

    // =====================================================================
    // Lectura
    // =====================================================================

    class ReaderCallback : AndroidJavaProxy
    {
        readonly Queue<NfcModel> cola;
        readonly Queue<ResultadoEscritura> escrituras;
        readonly NFCReaderAndroid lector;

        public ReaderCallback(Queue<NfcModel> c, Queue<ResultadoEscritura> e, NFCReaderAndroid l)
            : base("android.nfc.NfcAdapter$ReaderCallback")
        {
            cola = c;
            escrituras = e;
            lector = l;
        }

        void onTagDiscovered(AndroidJavaObject tag)
        {
            byte[] id = tag.Call<byte[]>("getId");
            string uid = System.BitConverter.ToString(id).Replace("-", "");

            string texto = lector.TomarTextoPendiente();

            if (!string.IsNullOrEmpty(texto))
            {
                bool ok = lector.EscribirEnTag(tag, texto, out string error);
                lector.EncolarEscritura(texto, uid, ok, error);
            }

            string contenido = LeerNdef(tag);
            if (string.IsNullOrEmpty(contenido))
                contenido = uid;

            lock (cola)
                cola.Enqueue(new NfcModel(uid, contenido));
        }

        string LeerNdef(AndroidJavaObject tag)
        {
            try
            {
                using (var ndefClass = new AndroidJavaClass("android.nfc.tech.Ndef"))
                using (var ndef = ndefClass.CallStatic<AndroidJavaObject>("get", tag))
                {
                    if (ndef == null) return "";

                    AndroidJavaObject msg = ndef.Call<AndroidJavaObject>("getCachedNdefMessage");
                    if (msg == null)
                    {
                        try { msg = ndef.Call<AndroidJavaObject>("getNdefMessage"); }
                        catch { msg = null; }
                    }

                    if (msg == null) return "";

                    using (msg)
                    {
                        var records = msg.Call<AndroidJavaObject[]>("getRecords");
                        foreach (var record in records)
                        {
                            using (record)
                            {
                                short tnf = record.Call<short>("getTnf");
                                if (tnf != 0x01) continue;

                                byte[] type = record.Call<byte[]>("getType");
                                if (type == null || type.Length != 1 || type[0] != 0x54) continue;

                                byte[] payload = record.Call<byte[]>("getPayload");
                                return DecodificarTexto(payload);
                            }
                        }
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[NFC] No se pudo leer NDEF: {e.Message}");
            }
            return "";
        }

        string DecodificarTexto(byte[] payload)
        {
            if (payload == null || payload.Length < 2) return "";
            int langLen = payload[0] & 0x3F;
            if (1 + langLen >= payload.Length) return "";
            return Encoding.UTF8.GetString(payload, 1 + langLen, payload.Length - 1 - langLen);
        }
    }
}
