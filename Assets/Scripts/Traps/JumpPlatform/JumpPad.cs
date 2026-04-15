using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpPad : MonoBehaviour
{
    [Header("Platform Settings")]
    public float _launchPower = 15f;
    public float _delayBeforeLaunch = 0.5f;
    public float _cooldownTime = 2f;
    public bool _isInstant = true;

    [Header("Shake Settings")]
    public Shaker _visualShaker;
    public float _shakeIntensity = 0.1f;
    public float _shakeSpeed = 50f;

    public SoundType soundType = SoundType.BattleThemeLava;

    private HashSet<IJumpable> _objectsOnCooldown = new HashSet<IJumpable>();

    private void OnTriggerEnter(Collider other)
    {
        IJumpable jumpable = other.GetComponent<IJumpable>();

        if (jumpable != null && !_objectsOnCooldown.Contains(jumpable))
        {
            StartCoroutine(LaunchRoutine(jumpable));
        }
    }

    private IEnumerator LaunchRoutine(IJumpable target)
    {
        _objectsOnCooldown.Add(target);

        if (_isInstant)
        {
            ExecuteLaunch(target);
            yield return new WaitForSeconds(_cooldownTime);
        }
        else
        {
            if (_visualShaker != null)
                _visualShaker.StartShake(_delayBeforeLaunch, _shakeIntensity, _shakeSpeed);

            yield return new WaitForSeconds(_delayBeforeLaunch);
            ExecuteLaunch(target);
            yield return new WaitForSeconds(_cooldownTime);
        }

        _objectsOnCooldown.Remove(target);
    }

    private void ExecuteLaunch(IJumpable target)
    {
        if (target != null)
        {
            target.ApplyLaunchForce(GetWindVelocity());
            SoundManager.Instance.PlaySFX(soundType, transform.position);
        }
    }
    public virtual Vector3 GetWindVelocity()
    {
        float gravity = Mathf.Abs(Physics.gravity.y);
        float velocityMag = Mathf.Sqrt(2 * gravity * _launchPower);
        Vector3 launchVector = transform.forward * velocityMag;

        return launchVector;
    }

    private void OnDrawGizmos()
    {
        Vector3 initialVelocity = GetWindVelocity();

        Gizmos.color = Color.cyan;
        Vector3 previousPoint = transform.position;

        float timeStep = 0.05f;
        int totalSteps = 100;

        for (int i = 1; i <= totalSteps; i++)
        {
            float t = i * timeStep;
            // Формула позиции: p = p0 + v0*t + 0.5*g*t^2
            Vector3 currentPoint = transform.position + initialVelocity * t + 0.5f * Physics.gravity * t * t;

            if (Physics.Linecast(previousPoint, currentPoint, out RaycastHit hit))
            {
                Gizmos.DrawLine(previousPoint, hit.point);
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(hit.point, 0.2f);
                break;
            }

            Gizmos.DrawLine(previousPoint, currentPoint);
            previousPoint = currentPoint;
        }
    }
}
