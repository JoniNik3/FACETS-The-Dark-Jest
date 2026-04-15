using UnityEngine;

public class InstantKillTrigger : MonoBehaviour
{

    [Header("Movement Settings")]
    public float _riseSpeed = 0.5f;
    public float _targetHeight = 50f;

    private bool _isActive = false;

    private void Start()
    {
        GameEvents.OnPlayerDie += StopLava;
    }

    private void OnDestroy() => GameEvents.OnPlayerDie -= StopLava;

    public void StartRising() => _isActive = true;

    private void Update()
    {
        if (_isActive && transform.position.y < _targetHeight)
        {
            transform.Translate(Vector3.up * _riseSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (_isActive)
            {
                Debug.Log("Игрок настигнут лавой во время подъема! Game Over.");
                GameEvents.SendCrystalZero();
                GameEvents.SendRespawnsUpdated(0);
                GameEvents.SendGameOver();
            }
            else
            {
                Debug.Log("Игрок упал в лаву. Обычный респаун.");
                GameEvents.SendPlayerDie();
                GameEvents.SendCrystalZero();
            }
        }
    }

    private void StopLava() => _isActive = false;
}