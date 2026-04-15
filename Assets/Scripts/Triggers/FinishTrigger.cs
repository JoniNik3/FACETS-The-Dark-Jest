using UnityEngine;

public class FinishTrigger : MonoBehaviour
{
    [Tooltip("Тег игрока")]
    public string _playerTag = "Player";

    private bool _isActivated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!_isActivated && other.CompareTag(_playerTag))
        {
            _isActivated = true;
            Debug.Log("<color=green>ФИНИШ! Уровень пройден.</color>");

            GameEvents.SendLevelVictory();
        }
    }
}