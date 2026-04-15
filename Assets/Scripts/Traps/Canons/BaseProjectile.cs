using UnityEngine;

public abstract class BaseProjectile : MonoBehaviour
{
    [Header("Base Settings")]
    public float _speed = 10f;
    public int _damage = 10;
    public float _timeLife = 3f;
    public bool _useGravity = false;

    [Header("Collision Settings")]
    [Tooltip("Слои, сквозь которые снаряд пролетит без столкновения")]
    public LayerMask ignoreLayers;

    protected virtual void Start()
    {
        Destroy(gameObject, _timeLife);
        if (TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.useGravity = _useGravity;
        }
    }

    protected abstract void Move();

    protected virtual void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            ApplyDamage(other);
            OnHitAnything(other);
            return;
        }

        bool isIgnoredLayer = (ignoreLayers.value & (1 << other.gameObject.layer)) != 0;

        if (isIgnoredLayer)
        {
            return;
        }

        OnHitAnything(other);
    }

    protected virtual void ApplyDamage(Collider target)
    {
        GameEvents.SendPlayerTakeDamage(_damage);
    }

    protected virtual void OnHitAnything(Collider other)
    {
        Destroy(gameObject);
    }
}