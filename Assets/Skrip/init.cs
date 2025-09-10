using UnityEngine;

public class InitSettings : MonoBehaviour
{
    private static InitSettings _instance;

    void Awake()
    {
        // Cegah duplikasi saat pindah-pindah scene
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);  // Tetap hidup di semua scene

        // Set awal (jalan sekali di awal app)
        QualitySettings.vSyncCount = 0;           // Kurangi latency (jangan antri frame)
        Application.targetFrameRate = 60;         // Ubah ke 30 jika device lemah
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }

    // Opsi: ganti FPS saat runtime jika perlu
    public void SetTargetFps(int fps)
    {
        Application.targetFrameRate = fps;
    }

    // Opsi: aktif/nonaktif “mode uji” cepat
    [ContextMenu("Enable Test Mode")]
    public void EnableTestMode()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }
}
