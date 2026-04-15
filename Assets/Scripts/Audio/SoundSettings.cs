using UnityEngine;

[System.Serializable]
public class SoundSettings
{
    public SoundType _soundType;
    public AudioClip _clip;
    [Range(0f, 1f)] public float _volume = 1f;
    [Range(0.1f, 3f)] public float _pitch = 1f;
    public bool _loop;
    public UnityEngine.Audio.AudioMixerGroup _group;

    [Header("Doppler Settings")]
    [Range(0f, 5f)] public float _dopplerLevel = 1f;

    [Header("Pitch Progression (Optional)")]
    public bool _usePitchEscalation = false;
    public float _pitchStep = 0.05f;
    public float _maxPitchEscalation = 1.5f;
    public float _resetTime = 1.0f;
}