using UnityEngine;
using UnityEngine.Audio;

public class SoundLink : MonoBehaviour
{
    [Header("Audio Resources")]
    [SerializeField] private AudioClip _clip;
    [SerializeField] private AudioMixerGroup _mixerGroup;

    [Header("Playback Settings")]
    [Range(0f, 1f)][SerializeField] private float _volume = 1f;
    [Range(0.1f, 3f)][SerializeField] private float _pitch = 1f;
    [SerializeField] private float _fadeOutTime = 0.5f;

    [Header("Randomization")]
    [SerializeField] private bool _usePitchRandom = false;
    [Range(0f, 1f)][SerializeField] private float _pitchRandomRange = 0.1f;

    [Header("Acoustic Settings")]
    [SerializeField] private LayerMask _obstacleMask;
    [Range(0f, 1f)][SerializeField] private float _energyLossPerBounce = 0.25f;
    [SerializeField] private float _diffractionPenalty = 4000f;
    [SerializeField] private int _searchRays = 32;
    [SerializeField] private float _dopplerIntensity = 1.5f;

    [Header("3D Sound Settings")]
    [SerializeField] private float _minDistance = 5f;
    [SerializeField] private float _maxDistance = 100f;

    [Header("Fly-by Settings (Optional)")]
    [SerializeField] private bool _useFlyBy = false;
    [SerializeField] private AudioClip[] _flyByClips;
    [Range(1f, 10f)][SerializeField] private float _flyByTriggerRadius = 4f;
    [Range(0f, 2f)][SerializeField] private float _flyByVolume = 1.0f;

    void Start()
    {
        GameObject proxyObj = new GameObject("SoundProxy_" + (_clip != null ? _clip.name : "Audio"));
        proxyObj.transform.position = transform.position;

        float finalPitch = _pitch;
        if (_usePitchRandom) finalPitch += Random.Range(-_pitchRandomRange, _pitchRandomRange);

        AudioSource source = proxyObj.AddComponent<AudioSource>();
        source.clip = _clip;
        source.outputAudioMixerGroup = _mixerGroup;
        source.loop = true;

        source.spatialBlend = 1f;
        source.dopplerLevel = 0f;
        source.rolloffMode = AudioRolloffMode.Custom;

        AnimationCurve volumeCurve = new AnimationCurve(
            new Keyframe(0f, 1f),
            new Keyframe(1f, 1f)
        );
        source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, volumeCurve);

        source.minDistance = _minDistance;
        source.maxDistance = _maxDistance;

        source.volume = 0f;
        source.pitch = finalPitch;
        source.Play();

        proxyObj.AddComponent<AudioLowPassFilter>();
        proxyObj.AddComponent<AudioEchoFilter>();

        var acoustics = proxyObj.AddComponent<ReflectiveDopplerAudio>();
        acoustics._worldMask = _obstacleMask;
        acoustics._baseVolume = _volume;
        acoustics._basePitch = finalPitch;
        acoustics._minDistance = _minDistance;
        acoustics._maxRayDistance = _maxDistance;
        acoustics._energyLossPerBounce = _energyLossPerBounce;
        acoustics._diffractionPenalty = _diffractionPenalty;
        acoustics._searchRays = _searchRays;
        acoustics._dopplerIntensity = _dopplerIntensity;

        acoustics._useFlyBy = _useFlyBy;
        if (_useFlyBy && _flyByClips != null && _flyByClips.Length > 0)
        {
            acoustics._flyByClip = _flyByClips[Random.Range(0, _flyByClips.Length)];
            acoustics._flyByTriggerRadius = _flyByTriggerRadius;
            acoustics._flyByVolume = _flyByVolume;
        }

        var proxy = proxyObj.AddComponent<SoundProxy>();
        proxy.Setup(this.transform, _fadeOutTime);
    }
}