using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }
    [Header("Backsound utama")]
    public AudioSource music;

    [Header("Pause backsound di scene berikut")]
    [SerializeField] private List<string> pauseInScenes = new List<string> { "" };

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        ApplyPlayback(ShouldPlayInScene(SceneManager.GetActiveScene().name));
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyPlayback(ShouldPlayInScene(scene.name));
    }

    // === API untuk tombol mute ===
    public bool IsMuted => music != null && music.mute;

    public bool ToggleMute()
    {
        if (music == null) return false;
        music.mute = !music.mute;

        // jika unmute & scene ini boleh play, pastikan musik nyala
        if (!music.mute && ShouldPlayInScene(SceneManager.GetActiveScene().name))
        {
            if (!music.isPlaying) music.Play();
        }
        return music.mute;
    }

    // === Helper playback per scene ===
    private bool ShouldPlayInScene(string sceneName)
    {
        return !pauseInScenes.Contains(sceneName);
    }

    private void ApplyPlayback(bool shouldPlay)
    {
        if (music == null) return;

        if (shouldPlay)
        {
            if (!music.mute && !music.isPlaying)
                music.Play();
        }
        else
        {
            if (music.isPlaying) music.Pause(); // ganti ke Stop() kalau mau dari awal lagi
        }
    }
}
