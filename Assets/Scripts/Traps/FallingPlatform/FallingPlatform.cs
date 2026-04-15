using Unity.Cinemachine;
using System.Collections;
using UnityEngine;

public class FallingPlatform : MonoBehaviour
{
    [Header("Settings")]
    public float _delayBeforeFall = 1.5f;
    public float _destroyDelay = 3f;
    public float _respawnTime = 5f;

    [Header("Shake Settings")]
    public Shaker _visualShaker;
    public float _shakeIntensity = 0.15f;
    public float _shakeSpeed = 50f;
    public CinemachineImpulseSource _impulseSource;

    private Vector3 _originalPosition;
    private Quaternion _originalRotation;
    private Rigidbody _rb;
    private bool _isFalling = false;
    private GameObject _currentShakeSound;

    [Header("«вук падени€")]
    [SerializeField] 
    private SoundType impactSound;

    void Start()
    {
        _impulseSource.ImpulseDefinition.ImpulseDuration = _delayBeforeFall;

        _originalPosition = transform.position;
        _originalRotation = transform.rotation;

        _rb = GetComponent<Rigidbody>();
        if (_rb == null) _rb = gameObject.AddComponent<Rigidbody>();

        SetPhysicsActive(false);

        GameEvents.OnPlayerDie += ForceReset;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") && !_isFalling)
        {
            StartCoroutine(FallSequence());
        }
    }

    private IEnumerator FallSequence()
    {
        _isFalling = true;

        if (_visualShaker != null)
        {
            _visualShaker.StartShake(_delayBeforeFall, _shakeIntensity, _shakeSpeed);
        }

        if (_impulseSource != null)
        {
            _impulseSource.GenerateImpulse();
        }

        if (SoundManager.Instance != null)
        {
            _currentShakeSound = SoundManager.Instance.PlaySFX(impactSound, transform.position);
        }

        yield return new WaitForSeconds(_delayBeforeFall);

        //  росс‘ейд: звук исчезнет за 0.5 сек
        if (_currentShakeSound != null)
        {
            SoundManager.Instance.StopSFXWithFade(_currentShakeSound, 0.5f);
        }

        SetPhysicsActive(true);

        yield return new WaitForSeconds(_destroyDelay);
        gameObject.SetActive(false);

        yield return new WaitForSeconds(_respawnTime);
        ResetPlatform();
    }

    private void SetPhysicsActive(bool active)
    {
        _rb.isKinematic = !active;
        _rb.useGravity = active;
    }

    private void ResetPlatform()
    {
        _isFalling = false;

        if (_rb != null)
        {
            _rb.linearVelocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
        }

        transform.position = _originalPosition;
        transform.rotation = _originalRotation;

        SetPhysicsActive(false);

        gameObject.SetActive(true);
    }

    private void StopCurrentSound(float fadeTime)
    {
        if (_currentShakeSound != null)
        {
            if (SoundManager.Instance != null)
                SoundManager.Instance.StopSFXWithFade(_currentShakeSound, fadeTime);
            else
                Destroy(_currentShakeSound);

            _currentShakeSound = null;
        }
    }


    private void OnDestroy()
    {
        GameEvents.OnPlayerDie -= ForceReset;
    }

    private void ForceReset()
    {
        StopAllCoroutines();
        StopCurrentSound(0f);
        ResetPlatform();
    }
}