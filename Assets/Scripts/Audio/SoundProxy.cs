using UnityEngine;
using System.Collections;

public class SoundProxy : MonoBehaviour
{
    private Transform _anchor;
    private bool _isAnchored = true;
    private AudioSource _source;
    private float _fadeTime;

    public void Setup(Transform anchor, float fadeTime)
    {
        _anchor = anchor;
        _fadeTime = fadeTime;
        _source = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (_isAnchored)
        {
            if (_anchor != null) transform.position = _anchor.position;
            else
            {
                _isAnchored = false;
                StartCoroutine(FadeOutAndDestroy());
            }
        }
    }

    private IEnumerator FadeOutAndDestroy()
    {
        if (TryGetComponent<ReflectiveDopplerAudio>(out var acc)) acc.enabled = false;
        if (TryGetComponent<AudioEchoFilter>(out var echo)) echo.wetMix = 0;

        float startVol = _source.volume;
        for (float t = 0; t < _fadeTime; t += Time.deltaTime)
        {
            if (_source) _source.volume = Mathf.Lerp(startVol, 0, t / _fadeTime);
            yield return null;
        }
        Destroy(gameObject);
    }
}