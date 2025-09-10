using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DeksripsiObject : MonoBehaviour
{
    [Serializable]
    public struct Entry
    {
        public GameObject obj;      // drag INSTANCE dari Hierarchy
        [TextArea] public string desc;
    }

    public Text textNamaObject;
    public Text textDeksripsiObject;
    public GameObject panelDeksripsi;

    [Header("Daftar objek & deskripsinya (drag instance di scene)")]
    public List<Entry> entries = new List<Entry>();

    private Dictionary<GameObject, string> map = new Dictionary<GameObject, string>();

    void Awake()
    {
        map.Clear();
        foreach (var e in entries)
        {
            if (e.obj == null)
            {
                Debug.LogWarning("[DeksripsiObject] Entry.obj kosong.");
                continue;
            }
            if (!map.ContainsKey(e.obj))
                map.Add(e.obj, e.desc);
        }

        if (panelDeksripsi != null) panelDeksripsi.SetActive(false);
    }

    // Overload aman: kalau ada yang masih manggil dengan 'object' / UnityEvent
    public void OnTargetFound(UnityEngine.Object target)
    {
        OnTargetFound(ResolveGO(target));
    }

    // API utama: wajib GameObject
    public void OnTargetFound(GameObject targetGO)
    {
        if (panelDeksripsi != null) panelDeksripsi.SetActive(true);

        if (textNamaObject != null)
            textNamaObject.text = SafeName(targetGO);

        // 1) Langsung by reference
        if (targetGO != null && map.TryGetValue(targetGO, out var desc))
        {
            if (textDeksripsiObject != null) textDeksripsiObject.text = desc;
            return;
        }

        // 2) Fallback: cek parent/child terdaftar
        foreach (var kv in map)
        {
            var reg = kv.Key != null ? kv.Key.transform : null;
            var t = targetGO != null ? targetGO.transform : null;
            if (reg == null || t == null) continue;

            if (t == reg || t.IsChildOf(reg) || reg.IsChildOf(t))
            {
                if (textDeksripsiObject != null) textDeksripsiObject.text = kv.Value;
                return;
            }
        }

        // 3) Tidak ketemu
        if (textDeksripsiObject != null) textDeksripsiObject.text = "(deskripsi belum diisi)";
        Debug.LogWarning($"[DeksripsiObject] Deskripsi tidak ditemukan untuk: {SafeName(targetGO)}. Cek Entries di Inspector.");
    }

    public void OnTargetLost()
    {
        if (panelDeksripsi != null) panelDeksripsi.SetActive(false);
    }

    // -------- Helpers --------

    private GameObject ResolveGO(UnityEngine.Object o)
    {
        if (o == null) return null;

        // Kalau sudah GameObject
        if (o is GameObject go) return go;

        // Kalau Component (MonoBehaviour, Renderer, Collider, dsb)
        if (o is Component c) return c.gameObject;

        // Kalau Transform
        if (o is Transform t) return t.gameObject;

        // Tidak diketahui → null + log
        Debug.LogWarning($"[DeksripsiObject] ResolveGO gagal untuk tipe: {o.GetType().Name}");
        return null;
    }

    private string SafeName(GameObject go)
    {
        if (go == null) return "(null)";
        var n = go.name;
        return n.EndsWith("(Clone)") ? n.Replace("(Clone)", "").Trim() : n;
    }
}
