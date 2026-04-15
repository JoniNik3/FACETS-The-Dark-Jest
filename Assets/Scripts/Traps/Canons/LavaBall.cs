using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class LavaBall : BaseProjectile
{
    private Rigidbody _rb;

    protected override void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        base.Start();
        Move();
    }

    protected override void Move()
    {
        _rb.AddForce(transform.forward * _speed, ForceMode.VelocityChange);
    }

    protected override void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SpawnLavaSplatter();
        }

        base.OnTriggerEnter(other);
    }

    private void SpawnLavaSplatter()
    {
        Debug.Log("Лава разбрызгалась!");
    }
}