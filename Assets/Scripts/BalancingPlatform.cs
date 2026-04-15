using UnityEngine;

public class BalancingPlatform : MonoBehaviour
{
    public float _maxTiltAngle = 30f;
    public float _tiltSpeed = 3f;

    private float _currentTiltX = 0f;
    private float _targetTiltX = 0f;

    private bool _activationAllowed = false; // Разрешение на наклон

    public Transform _playerTransform;

    private float _platformLengthZ = 1f;

    private Quaternion _originalLocalRotation;

    private void Start()
    {
        _originalLocalRotation = transform.localRotation;

        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            Vector3 size = transform.InverseTransformVector(col.bounds.size);
            _platformLengthZ = size.z;
        }
    }

    private void Update()
    {
        if (_activationAllowed && _playerTransform != null)
        {
            Vector3 localPos = transform.InverseTransformPoint(_playerTransform.position);
            float normalizedZ = Mathf.Clamp(localPos.z / _platformLengthZ * 2f, -1f, 1f);
            _targetTiltX = normalizedZ * _maxTiltAngle;
        }
        else
        {
            _targetTiltX = 0f;
        }

        _currentTiltX = Mathf.Lerp(_currentTiltX, _targetTiltX, Time.deltaTime * _tiltSpeed);

        Quaternion tiltRotation = Quaternion.Euler(_currentTiltX, 0f, 0f);
        Quaternion finalRotation = _originalLocalRotation * tiltRotation;

        transform.localRotation = Quaternion.Slerp(transform.localRotation, finalRotation, Time.deltaTime * _tiltSpeed);
    }

    public void SetActivationAllowed(bool allowed, Collider other)
    {
        Debug.Log(other.gameObject.name);
        _activationAllowed = allowed;
    }
}