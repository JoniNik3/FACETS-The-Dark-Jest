using UnityEngine;

public class LevelMusicStarter : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private SoundType _musicToPlay = SoundType.BackgroundThemeTomb;
    [SerializeField] private float _fadeTime = 2.0f;
    public SoundManager _SoundManager;

    void Awake()
    {
        if (_SoundManager != null)
        {
            _SoundManager.PlayMusic(_musicToPlay, _fadeTime);
        }
        else
        {
            Debug.LogWarning("[LevelMusicStarter] SoundManager не найден на сцене!");
        }
    }
}