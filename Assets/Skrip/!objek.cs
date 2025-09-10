using UnityEngine;
using Vuforia;
using System.Collections.Generic;

public class ShowOnlyThisWhenFound : MonoBehaviour
{
    public GameObject model3D;
    static readonly List<ShowOnlyThisWhenFound> all = new List<ShowOnlyThisWhenFound>();
    ObserverBehaviour ob;

    void Awake()
    {
        all.Add(this);
        if (model3D != null) model3D.SetActive(false);
    }

    void OnDestroy() { all.Remove(this); }

    void Start()
    {
        ob = GetComponent<ObserverBehaviour>();
        if (ob != null) ob.OnTargetStatusChanged += OnStatus;
    }

    void OnStatus(ObserverBehaviour b, TargetStatus s)
    {
        bool tracked = s.Status == Status.TRACKED || s.Status == Status.EXTENDED_TRACKED;
        if (tracked)
        {
            // matikan semua model lain
            foreach (var h in all)
                if (h != this && h.model3D != null) h.model3D.SetActive(false);
            if (model3D != null) model3D.SetActive(true);
        }
        else
        {
            if (model3D != null) model3D.SetActive(false);
        }
    }
}
