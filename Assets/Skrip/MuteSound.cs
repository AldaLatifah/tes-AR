using UnityEngine;
using UnityEngine.UI;

public class MuteButton : MonoBehaviour
{
    [Header("Referensi UI")]
    public Button button;
    public Sprite spriteUnmuted; // ikon suara ON
    public Sprite spriteMuted;   // ikon MUTE

    void Start() { SyncIcon(); }
    void OnEnable() { SyncIcon(); }

    public void OnClickToggle()
    {
        if (SoundManager.Instance == null) return;
        bool nowMuted = SoundManager.Instance.ToggleMute();
        ApplyIcon(nowMuted);
    }

    private void SyncIcon()
    {
        if (SoundManager.Instance == null || button == null) return;
        ApplyIcon(SoundManager.Instance.IsMuted);
    }

    private void ApplyIcon(bool muted)
    {
        if (button != null && button.image != null)
            button.image.sprite = muted ? spriteMuted : spriteUnmuted;
    }
}
