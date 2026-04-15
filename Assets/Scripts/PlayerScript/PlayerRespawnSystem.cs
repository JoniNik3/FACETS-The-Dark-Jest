using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerRespawnSystem : MonoBehaviour
{
    public int _crystals = 3;
    public int _maxRespawns = 3;
    public float _recordInterval = 2f;
    public int _bufferSize = 5;

    public int CurrentRespawns => _maxRespawns;

    [Header("Safety Check")]
    public float _safetyRadius = 3f;

    private List<Vector3> _positionBuffer = new List<Vector3>();
    private Vector3 _lastRecordedPos;

    [Header("References")]
    [SerializeField] private RbCharacterInput _player;
    public ContinueManager _continueManager;

    [Header("Gizmos Settings")]
    public bool _showGizmos = true;
    public Color _safeColor = Color.green;
    public Color _dangerColor = Color.red;

    private bool _isRespawning = false;


    private void OnEnable()
    {
        GameEvents.OnPlayerDie += PlayerDie;
        GameEvents.OnRequestAddLife += AddLife;
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerDie -= PlayerDie;
        GameEvents.OnRequestAddLife -= AddLife;
    }

    private void PlayerDie() 
    {
        TryRespawn();
    }

    private void AddLife(int amount)
    {
        _maxRespawns += amount;

        GameEvents.SendRespawnsUpdated(_maxRespawns);
        Debug.Log($"Жизнь добавлена! Текущее кол-во: {_maxRespawns}");
    }

    void Start()
    {
        _player = this.GetComponent<RbCharacterInput>();

        _lastRecordedPos = transform.position;
        _positionBuffer.Add(_lastRecordedPos);

        GameEvents.SendRespawnsUpdated(_maxRespawns);
    }

    void Update()
    {
        bool canRecord = _player._isGrounded;
        bool isSafeLocation = !IsEnemyNearby();

        float distanceMoved = Vector3.Distance(_player.transform.position, _lastRecordedPos);

        if (canRecord && distanceMoved >= _recordInterval)
        {
            RecordNewPoint();
        }
    }

    private bool IsEnemyNearby()
    {

        Collider[] hitColliders = Physics.OverlapSphere(_player.transform.position, _safetyRadius);

        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Enemy"))
            {
                return true;
            }
        }
        return false;
    }

    private void RecordNewPoint()
    {
        _lastRecordedPos = _player.transform.position;
        _positionBuffer.Add(_lastRecordedPos);

        if (_positionBuffer.Count > _bufferSize)
        {
            _positionBuffer.RemoveAt(0);
        }
    }

    private void TryRespawn()
    {
        if (_isRespawning) return;
        _isRespawning = true;

        if (_maxRespawns > 0 && _positionBuffer.Count > 0)
        {
            Debug.Log("1. Начинаю респаун");

            _maxRespawns--;

            GameEvents.SendRespawnsUpdated(_maxRespawns);

            int pointIndex = Mathf.Max(0, _positionBuffer.Count - 2);
            Vector3 respawnPoint = _positionBuffer[pointIndex];

            _player.transform.position = respawnPoint;

            if (_player.TryGetComponent<Rigidbody>(out Rigidbody rb))
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            _positionBuffer.RemoveRange(pointIndex, _positionBuffer.Count - pointIndex);
            _lastRecordedPos = respawnPoint;
            Debug.Log("2. Отправляю Zero");
            GameEvents.SendCrystalZero();
            Debug.Log("3. Отправляю AddScore");
            GameEvents.SendRequestAddScore(_crystals);
        }
        else
        {
            GameEvents.SendGameOver();
        }

        _isRespawning = false;
    }

    private void OnDrawGizmos()
    {
        if (!_showGizmos || _player == null) return;

        bool isEnemyNearby = false;
        Collider[] hitColliders = Physics.OverlapSphere(_player.transform.position, _safetyRadius);

        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Enemy"))
            {
                isEnemyNearby = true;
                break;
            }
        }

        Gizmos.color = isEnemyNearby ? _dangerColor : _safeColor;
        Gizmos.DrawWireSphere(_player.transform.position, _safetyRadius);
        Gizmos.color = new Color(Gizmos.color.r, Gizmos.color.g, Gizmos.color.b, 0.2f);
        Gizmos.DrawSphere(_player.transform.position, _safetyRadius);
    }
}