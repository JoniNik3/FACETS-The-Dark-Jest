using UnityEngine;

public class PlatformController : MonoBehaviour
{
    public BalancingPlatform _platform;
    public ActivationZone _zone;

    private void OnEnable()
    {
        _zone._OnActivationChanged += HandleActivationChanged;
    }

    private void OnDisable()
    {
        _zone._OnActivationChanged -= HandleActivationChanged;
    }

    private void HandleActivationChanged(bool allowed, Collider other)
    {
        _platform.SetActivationAllowed(allowed, other);
    }
}