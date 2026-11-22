using System;
using System.Collections.Generic;
using UnityEngine;

public class NfcHandler : MonoBehaviour
{
    public List<Wrapper> nfcs = new List<Wrapper>();

    [Header("---Default---")]
    [SerializeField] private GameObject defaultState;

    [Header("---Admin NFC---")]
    [Tooltip("Clave del proyecto en NfcAdminStore: ruleta")]
    [SerializeField] private string proyecto = "ruleta";

    [Header("---Test---")]
    [SerializeField] private int _numberTest;

    private void Awake()
    {
        AplicarAdmin();
        SetDefaultState();
    }

    private void OnEnable() => Subscribe();
    private void OnDisable() => Unsubscribe();

    public void Subscribe()
    {
        NfcService.OnTagRead -= HandleTagRead;
        NfcService.OnTagRead += HandleTagRead;
    }
    public void Unsubscribe()
    {
        NfcService.OnTagRead -= HandleTagRead;
    }

    private void HandleTagRead(NfcModel model) => SetState(model);

    /// <summary>
    /// Activa el contenido de la tarjeta leída.
    /// Prioridad: UID asignado desde el Admin NFC; si no, contenido NDEF == id (comportamiento original).
    /// </summary>
    public void SetState(NfcModel model)
    {
        foreach (var m in nfcs)
            if (m != null && m.ObjetEnable != null)
                m.ObjetEnable.SetActive(false);

        var element = Buscar(model);

        if (element != null)
        {
            SetDefaultStateActive(false);

            if (element.ObjetEnable != null)
                element.ObjetEnable.SetActive(true);

            return;
        }

        SetDefaultStateActive(true);
    }

    public void SetState(string contenido) => SetState(new NfcModel(string.Empty, contenido));
    public void SetState(int id) => SetState(id.ToString());

    public void SetDefaultState()
    {
        foreach (var m in nfcs)
            if (m != null && m.ObjetEnable != null)
                m.ObjetEnable.SetActive(false);

        SetDefaultStateActive(true);
    }

    private Wrapper Buscar(NfcModel model)
    {
        // 1) Tarjeta física asignada desde el Admin NFC
        if (!string.IsNullOrEmpty(model.Uid))
        {
            var porUid = nfcs.Find(m => m != null
                                         && !string.IsNullOrEmpty(m.Uid)
                                         && m.Uid.Equals(model.Uid, StringComparison.OrdinalIgnoreCase));

            if (porUid != null)
                return porUid;
        }

        // 2) Valor NDEF de la tarjeta == id del contenido
        string contenido = model.Contenido;
        if (string.IsNullOrEmpty(contenido))
            return null;

        return nfcs.Find(m => m != null && m.Id.ToString().Equals(contenido));
    }

    private void AplicarAdmin()
    {
        foreach (var m in nfcs)
        {
            if (m == null)
                continue;

            string uid = NfcAdminStore.GetUid(proyecto, m.Id.ToString());
            if (!string.IsNullOrEmpty(uid))
                m.SetUid(uid);
        }
    }

    private void SetDefaultStateActive(bool active)
    {
        if (defaultState != null)
            defaultState.SetActive(active);
    }

    [ContextMenu("ActiveTest")]
    private void ActiveTest()
    {
        HandleTagRead(new NfcModel { Contenido = $"{_numberTest}", Uid = "sasas" });
    }


    [System.Serializable]
    public class Wrapper
    {
        [SerializeField] private int id;
        [SerializeField] private string uid;
        [SerializeField] private GameObject objetEnable;
        public GameObject ObjetEnable => objetEnable;
        public int Id => id;
        public string Uid => uid;
        public void SetUid(string nuevoUid) => uid = nuevoUid;
    }
}
