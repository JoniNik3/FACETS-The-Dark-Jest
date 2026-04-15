using UnityEngine;
using System.Collections;

public class LavaCannon : MonoBehaviour
{
    [Header("Setup")]
    public GameObject _projectilePrefab;
    public Transform _firePoint;

    [Header("Override Toggle")]
    public bool _overrideProjectileSettings = false;

    [Header("Bullet Override Settings")]
    public float _speedOverride = 15f;
    public float _timeLifeOverride = 3f;
    public bool _useGravityOverride = true;

    [Header("Burst Settings")]
    public int _shotsInBurst = 3;
    public float _timeBetweenShots = 0.5f;
    public float _restTime = 3f;

    [Header("Conic Rotation Settings")]
    public bool _isRotating = false;
    public float _rotationSpeed = 2f;
    public float _coneRadius = 30f;

    [Header("Gizmos")]
    public bool _showTrajectory = true;
    public int _segmentCount = 20;

    private void Start()
    {
        if (_projectilePrefab != null && _firePoint != null)
            StartCoroutine(ShootingRoutine());
    }

    private void Update()
    {
        if (_isRotating && _firePoint != null)
        {
            float offsetX = Mathf.Cos(Time.time * _rotationSpeed) * _coneRadius;
            float offsetY = Mathf.Sin(Time.time * _rotationSpeed) * _coneRadius;

            _firePoint.localRotation = Quaternion.Euler(offsetY, offsetX, 0);
        }
    }

    private IEnumerator ShootingRoutine()
    {
        while (true)
        {
            for (int i = 0; i < _shotsInBurst; i++)
            {
                Shoot();
                yield return new WaitForSeconds(_timeBetweenShots);
            }
            yield return new WaitForSeconds(_restTime);
        }
    }

    private void Shoot()
    {
        var obj = Instantiate(_projectilePrefab, _firePoint.position, _firePoint.rotation);
        var proj = obj.GetComponent<BaseProjectile>();

        if (proj != null && _overrideProjectileSettings)
        {

            proj._speed = _speedOverride;
            proj._timeLife = _timeLifeOverride;
            proj._useGravity = _useGravityOverride;
        }
    }

    private void OnDrawGizmos()
    {
        if (!_showTrajectory || _firePoint == null || _projectilePrefab == null) return;

        BaseProjectile projScript = _projectilePrefab.GetComponent<BaseProjectile>();
        if (projScript == null) return;

        float speed = _overrideProjectileSettings ? _speedOverride : projScript._speed;
        float timeLife = _overrideProjectileSettings ? _timeLifeOverride : projScript._timeLife;
        bool useGravity = _overrideProjectileSettings ? _useGravityOverride : projScript._useGravity;
        LayerMask ignoreLayers = projScript.ignoreLayers;

        Gizmos.color = _overrideProjectileSettings ? Color.yellow : Color.cyan;
        Vector3 previousPosition = _firePoint.position;
        float timeStep = timeLife / _segmentCount;

        for (int i = 1; i <= _segmentCount; i++)
        {
            float elapsedTime = i * timeStep;
            Vector3 nextPosition = CalculatePosition(elapsedTime, speed, useGravity);

            if (Physics.Linecast(previousPosition, nextPosition, out RaycastHit hit, ~ignoreLayers))
            {
                Gizmos.DrawLine(previousPosition, hit.point);
                Gizmos.DrawWireSphere(hit.point, 0.15f);
                break;
            }

            Gizmos.DrawLine(previousPosition, nextPosition);
            previousPosition = nextPosition;
        }
    }

    private Vector3 CalculatePosition(float time, float speed, bool useGravity)
    {
        Vector3 startVelocity = _firePoint.forward * speed;
        if (useGravity)
            return _firePoint.position + startVelocity * time + 0.5f * Physics.gravity * time * time;
        return _firePoint.position + startVelocity * time;
    }
}