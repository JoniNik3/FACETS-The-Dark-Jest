using UnityEngine;
using System.Collections;

public class Shaker : MonoBehaviour
{
    private Vector3 _originalPos;
    private Coroutine _shakeCoroutine;

    void Awake()
    {
        _originalPos = transform.localPosition;
    }

    public void StartShake(float duration, float intensity, float speed)
    {
        if (_shakeCoroutine != null) StopCoroutine(_shakeCoroutine);
        _shakeCoroutine = StartCoroutine(ShakeRoutine(duration, intensity, speed));
    }

    private IEnumerator ShakeRoutine(float duration, float intensity, float speed)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float currentIntensity = intensity;

            float x = (Mathf.PerlinNoise(Time.time * speed, 0) - 0.5f) * currentIntensity;
            float z = (Mathf.PerlinNoise(0, Time.time * speed) - 0.5f) * currentIntensity;

            transform.localPosition = _originalPos + new Vector3(x, 0, z);
            yield return null;
        }

        transform.localPosition = _originalPos;
        _shakeCoroutine = null;
    }
}