using Unity.Cinemachine;
using System.Collections;
using UnityEngine;

public class LavaTrigger : MonoBehaviour
{
    [Header("Настройки лавы")]
    [SerializeField] private InstantKillTrigger _lava;

    [Header("Землетрясение (Цикличная тряска)")]
    [SerializeField] private int _shakeCycles = 5;
    [SerializeField] private float _cycleDuration = 0.8f;
    [SerializeField] private float _delayBetweenShakes = 0.7f;

    [Header("Камера (Look At)")]
    [SerializeField] private CinemachineCamera _vCam;
    [SerializeField] private Transform _lavaLookAtTarget;

    [Header("Таймер")]
    [SerializeField] private LevelTimer _timer;
    [SerializeField] private Color _dangerColor = Color.red;
    [SerializeField] private float _pulseScale = 1.3f;

    [Header("Shake Settings")]
    public CinemachineImpulseSource _impulseSource;
    public SoundType _lavaUp;
    public SoundType _shake;

    private bool _triggered = false;

    private void Start()
    {
        if (_impulseSource != null)
            _impulseSource.ImpulseDefinition.ImpulseDuration = _cycleDuration;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!_triggered && other.CompareTag("Player"))
        {
            _triggered = true;
            StartCoroutine(LavaSequence());
        }
    }

    private IEnumerator LavaSequence()
    {
        if (InputManager._Instance != null)
            InputManager._Instance.ChangeInputMap(InputManager.InputType.UI);

        if (SoundManager.Instance != null) SoundManager.Instance.PlaySFX(_shake);

        if (_impulseSource != null)
        {
            for (int i = 0; i < _shakeCycles; i++)
            {
                _impulseSource.GenerateImpulse();

                yield return new WaitForSeconds(_delayBetweenShakes);
            }
        }

        var panTilt = _vCam.GetComponent<CinemachinePanTilt>();
        if (panTilt != null && _lavaLookAtTarget != null)
        {
            Vector3 dir = (_lavaLookAtTarget.position - _vCam.transform.position).normalized;
            Quaternion lookRot = Quaternion.LookRotation(dir);

            float targetPan = lookRot.eulerAngles.y;
            float targetTilt = lookRot.eulerAngles.x;
            if (targetTilt > 180) targetTilt -= 360;

            float elapsed = 0;
            float startPan = panTilt.PanAxis.Value;
            float startTilt = panTilt.TiltAxis.Value;

            while (elapsed < 1.5f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / 1.5f;
                panTilt.PanAxis.Value = Mathf.LerpAngle(startPan, targetPan, t);
                panTilt.TiltAxis.Value = Mathf.LerpAngle(startTilt, targetTilt, t);
                yield return null;
            }
        }

        if (_timer != null && _timer._timerText != null)
        {
            _timer._timerText.color = _dangerColor;
            yield return StartCoroutine(PulseTimerRoutine(3));
        }

        if (SoundManager.Instance != null) SoundManager.Instance.PlayMusic(_lavaUp, 2.0f);
        if (_lava != null) _lava.StartRising();

        if (InputManager._Instance != null)
            InputManager._Instance.ChangeInputMap(InputManager.InputType.Player);

        Debug.Log("Землетрясение стихло. Лава поднимается. БЕГИ!");
    }

    private IEnumerator PulseTimerRoutine(int count)
    {
        RectTransform rt = _timer._timerText.GetComponent<RectTransform>();
        Vector3 originalScale = Vector3.one;

        for (int i = 0; i < count; i++)
        {
            float t = 0;
            while (t < 1)
            {
                t += Time.deltaTime * 5f;
                rt.localScale = Vector3.Lerp(originalScale, originalScale * _pulseScale, t);
                yield return null;
            }
            t = 0;
            while (t < 1)
            {
                t += Time.deltaTime * 5f;
                rt.localScale = Vector3.Lerp(originalScale * _pulseScale, originalScale, t);
                yield return null;
            }
        }
        rt.localScale = originalScale;
    }
}