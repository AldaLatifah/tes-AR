using UnityEngine;
using Vuforia;

public class MarkerEventHandler : MonoBehaviour
{
    private ObserverBehaviour observer;

    [Header("Drag instance 3D di HIERARCHY (bukan prefab Project)")]
    public GameObject model3D;

    [Header("Opsional: skrip deskripsi di Canvas/Manager")]
    public DeksripsiObject deksripsi;

    private bool isCurrentlyTracked = false;

    void Awake()
    {
        if (model3D != null) model3D.SetActive(false);
    }

    void Start()
    {
        observer = GetComponent<ObserverBehaviour>();
        if (observer != null)
            observer.OnTargetStatusChanged += OnTargetStatusChanged;
    }

    void OnDestroy()
    {
        if (observer != null)
            observer.OnTargetStatusChanged -= OnTargetStatusChanged;
    }

    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        bool isTracked = status.Status == Status.TRACKED || status.Status == Status.EXTENDED_TRACKED;

        if (isTracked && !isCurrentlyTracked)
        {
            isCurrentlyTracked = true;

            if (model3D != null) model3D.SetActive(true);

            // Selalu pakai GameObject yang valid:
            GameObject targetGO = (model3D != null) ? model3D : behaviour.gameObject;

            if (deksripsi != null)
                deksripsi.OnTargetFound(targetGO); // <- kirim GameObject

            var pron = targetGO.GetComponent<PronounceOnShow>();
            if (pron != null) pron.PlayPronunciation();
        }
        else if (!isTracked && isCurrentlyTracked)
        {
            isCurrentlyTracked = false;

            GameObject targetGO = (model3D != null) ? model3D : behaviour.gameObject;

            var pron = targetGO.GetComponent<PronounceOnShow>();
            if (pron != null) pron.StopPronunciation();

            if (deksripsi != null)
                deksripsi.OnTargetLost();

            if (model3D != null) model3D.SetActive(false);
        }
    }
}
