using UnityEngine;

public class ScreenEffectController : MonoBehaviour
{
    [SerializeField] private Material _flashMaterial;
    [SerializeField] private string _intensityName = "_Intensity";
    [SerializeField] private float _fadeSpeed = 5f;
    private float _currentIntensity = 0f;

    public void TriggerFlash()
    {
        _currentIntensity = 1.0f;
    }

    void Update()
    {
        if (_currentIntensity > 0)
        {
            _currentIntensity -= Time.deltaTime * _fadeSpeed;
            _flashMaterial.SetFloat(_intensityName, Mathf.Max(0, _currentIntensity));
        }
    }
}