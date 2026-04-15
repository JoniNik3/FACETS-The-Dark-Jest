using UnityEngine;

public class MoveAndRotateWithCurves : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private Vector3 _stepMove = new Vector3(0, 5f, 0);
    [SerializeField] private float _speed = 1.0f;
    public bool _isMoving = true;

    [Header("Rotation Settings")]
    [SerializeField] private Vector3 _rotationAxis = Vector3.up;
    [SerializeField] private float _rotationSpeed = 90.0f;
    public bool _isRotate = true;

    private Vector3 _basePosition;

    private void Start()
    {
        _basePosition = transform.position;
    }

    private void Move()
    {
        float progress = Mathf.PingPong(Time.time * _speed, 1f);
        Vector3 targetOffset = _basePosition + _stepMove;
        transform.position = Vector3.Lerp(_basePosition, targetOffset, progress);
    }

    private void Rotate()
    {
        transform.Rotate(_rotationAxis, _rotationSpeed * Time.deltaTime);
    }

    void Update()
    {
        if (_isMoving) Move();
        if (_isRotate) Rotate();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 start = Application.isPlaying ? _basePosition : transform.position;
        Gizmos.DrawLine(start, start + _stepMove);
        Gizmos.DrawSphere(start + _stepMove, 0.2f);
    }
}