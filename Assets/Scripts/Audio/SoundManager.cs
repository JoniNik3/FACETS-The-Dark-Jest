using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Library")]
    public List<SoundSettings> _sounds;

    [Header("SFX Settings")]
    public float _sfxCooldown = 0.05f;

    private AudioSource _sourceA;
    private AudioSource _sourceB;
    private AudioSource _activeSource;
    private AudioSource _sfxSource;

    private Dictionary<SoundType, float> _pitchTrackers = new Dictionary<SoundType, float>();
    private Dictionary<SoundType, float> _lastPlayTimes = new Dictionary<SoundType, float>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        _sourceA = gameObject.AddComponent<AudioSource>();
        _sourceB = gameObject.AddComponent<AudioSource>();
        _sfxSource = gameObject.AddComponent<AudioSource>();
        _activeSource = _sourceA;

        GameEvents.OnCrystalPickupSound += HandleCrystalPickup;
        GameEvents.OnChestOpenSound += HandleChestOpen;
        GameEvents.OnCrestPickupSound += HandleCrestPickup;
    }

    private void OnDestroy()
    {
        if (Instance != this) return;

        GameEvents.OnCrystalPickupSound -= HandleCrystalPickup;
        GameEvents.OnChestOpenSound -= HandleChestOpen;
        GameEvents.OnCrestPickupSound -= HandleCrestPickup;
    }

    private void HandleCrystalPickup(Vector3 pos) => PlaySFX(SoundType.CrystalPickup, pos);
    private void HandleChestOpen(Vector3 pos) => PlaySFX(SoundType.ChestOpen, pos);
    private void HandleCrestPickup(Vector3 pos) => PlaySFX(SoundType.CrestPickup, pos);

    void Update()
    {
        if (_activeSource != null && _activeSource.isPlaying)
        {
            SoundSettings s = _sounds.Find(x => x._clip == _activeSource.clip);
            if (s != null)
            {
                _activeSource.volume = s._volume;
                _activeSource.pitch = s._pitch;
                _activeSource.loop = s._loop;
            }
        }
    }

    public void PlayMusic(SoundType type, float fadeDuration = 1.5f)
    {
        SoundSettings s = _sounds.Find(x => x._soundType == type);
        if (s == null) return;

        AudioSource newSource = (_activeSource == _sourceA) ? _sourceB : _sourceA;

        newSource.clip = s._clip;
        newSource.volume = 0;
        newSource.pitch = s._pitch;
        newSource.loop = s._loop;
        newSource.outputAudioMixerGroup = s._group;
        newSource.Play();

        StopAllCoroutines();
        StartCoroutine(CrossfadeCoroutine(newSource, s._volume, fadeDuration));
        _activeSource = newSource;
    }

    public GameObject PlaySFX(SoundType type, Vector3 position = default)
    {
        SoundSettings s = _sounds.Find(x => x._soundType == type);
        if (s == null) return null;

        if (!_lastPlayTimes.ContainsKey(type)) _lastPlayTimes[type] = 0;
        if (Time.time - _lastPlayTimes[type] < _sfxCooldown) return null;

        float currentBonus = 0;

        if (s._usePitchEscalation)
        {
            if (Time.time - _lastPlayTimes[type] > s._resetTime)
            {
                _pitchTrackers[type] = 0;
            }
            else
            {
                float nextBonus = (_pitchTrackers.ContainsKey(type) ? _pitchTrackers[type] : 0) + s._pitchStep;
                _pitchTrackers[type] = Mathf.Min(nextBonus, s._maxPitchEscalation - s._pitch);
            }
            currentBonus = _pitchTrackers[type];
        }

        _lastPlayTimes[type] = Time.time;
        float finalPitch = s._pitch + currentBonus;

        if (position != Vector3.zero)
        {
            return Create3DSound(s, position, finalPitch);
        }
        else
        {
            _sfxSource.pitch = finalPitch;
            _sfxSource.outputAudioMixerGroup = s._group;
            _sfxSource.PlayOneShot(s._clip, s._volume);
            return null;
        }
    }

    private GameObject Create3DSound(SoundSettings s, Vector3 position, float calculatedPitch)
    {
        GameObject tempGO = new GameObject("Temp3DAudio_" + s._soundType);
        tempGO.transform.position = position;

        AudioSource aSource = tempGO.AddComponent<AudioSource>();
        aSource.clip = s._clip;
        aSource.volume = s._volume;
        aSource.pitch = calculatedPitch;
        aSource.outputAudioMixerGroup = s._group;

        aSource.spatialBlend = 1f;
        aSource.dopplerLevel = s._dopplerLevel;
        aSource.minDistance = 1f;
        aSource.maxDistance = 20f;

        aSource.Play();

        Destroy(tempGO, s._clip.length / Mathf.Max(0.01f, calculatedPitch));

        return tempGO;
    }

    public void StopMusic()
    {
        if (_sourceA != null) _sourceA.Stop();
        if (_sourceB != null) _sourceB.Stop();

        StopAllCoroutines();
    }

    public void StopSFXWithFade(GameObject soundObj, float duration)
    {
        if (soundObj == null) return;
        StartCoroutine(FadeOutAndDestroy(soundObj, duration));
    }

    private IEnumerator FadeOutAndDestroy(GameObject soundObj, float duration)
    {
        AudioSource audio = soundObj.GetComponent<AudioSource>();
        if (audio != null)
        {
            float startVolume = audio.volume;
            float elapsed = 0;

            while (elapsed < duration)
            {
                if (soundObj == null) yield break;
                elapsed += Time.deltaTime;
                audio.volume = Mathf.Lerp(startVolume, 0, elapsed / duration);
                yield return null;
            }
        }
        Destroy(soundObj);
    }

    private IEnumerator CrossfadeCoroutine(AudioSource targetSource, float targetVolume, float duration)
    {
        float startTime = 0;
        AudioSource oldSource = (targetSource == _sourceA) ? _sourceB : _sourceA;
        float startOldVolume = oldSource.volume;

        while (startTime < duration)
        {
            startTime += Time.deltaTime;
            float t = startTime / duration;
            targetSource.volume = Mathf.Lerp(0, targetVolume, t);
            oldSource.volume = Mathf.Lerp(startOldVolume, 0, t);
            yield return null;
        }
        oldSource.Stop();
    }
}