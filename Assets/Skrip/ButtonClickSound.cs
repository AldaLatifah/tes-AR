using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class ButtonClickSound : MonoBehaviour
{
    [Header("SFX klik umum untuk semua Button")]
    public AudioClip clickSound;

    private AudioSource audioSource;
    private static ButtonClickSound _instance;

    void Awake()
    {
        // Jadikan singleton global
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        AttachToAllButtonsInScene();
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AttachToAllButtonsInScene();
    }

    private void AttachToAllButtonsInScene()
    {
        //  Unity 2023+ pakai FindObjectsByType, bukan FindObjectsOfType
        var buttons = FindObjectsByType<Button>(FindObjectsSortMode.None);

        foreach (var btn in buttons)
        {
            btn.onClick.RemoveListener(PlayClick); // cegah dobel listener
            btn.onClick.AddListener(PlayClick);
        }
    }

    private void PlayClick()
    {
        if (clickSound != null && audioSource != null)
            audioSource.PlayOneShot(clickSound);
    }
}
