using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovingPlatform : MonoBehaviour
{
    [Header("Movement (Ping-Pong)")]
    [SerializeField] private Vector3 _offset = new Vector3(0, 5f, 0);
    [SerializeField] private float _moveSpeed = 2f;
    [SerializeField] private bool _isMoving = true;

    [Header("Rotation")]
    [SerializeField] private Vector3 _rotationAxis = Vector3.up;
    [SerializeField] private float _rotationSpeed = 90f;
    [SerializeField] private bool _isRotating = true;

    private Rigidbody _rb;
    private Vector3 _startPos;
    private float _pingPongValue;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _startPos = transform.position;

        _rb.isKinematic = true;
        _rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void FixedUpdate()
    {
        if (_isMoving)
        {
            _pingPongValue = Mathf.PingPong(Time.time * _moveSpeed / _offset.magnitude, 1f);
            Vector3 targetPos = _startPos + (_offset * _pingPongValue);

            _rb.MovePosition(targetPos);
        }

        if (_isRotating)
        {
            float angle = _rotationSpeed * Time.fixedDeltaTime;
            Quaternion deltaRotation = Quaternion.Euler(_rotationAxis * angle);
            _rb.MoveRotation(_rb.rotation * deltaRotation);
        }
    }

    // ÏÐÈÂßÇÊÀ ÈÃÐÎÊÀ (Parent)
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector3 start = Application.isPlaying ? _startPos : transform.position;
        Gizmos.DrawLine(start, start + _offset);
        Gizmos.DrawWireCube(start + _offset, transform.localScale);
    }
}