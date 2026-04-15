using UnityEngine;
using TMPro;

public class LevelTimer : MonoBehaviour
{
    [Header("Настройки времени")]
    public float _maxTimeAllowed = 120f; // Лимит времени (в секундах)
    public TextMeshProUGUI _timerText;

    [Header("Настройки очков")]
    public int _initialScore = 1000; // Начальные очки
    public int _pointsPerSecond = 5; // Сколько очков отнимаем каждую секунду

    private float _currentTime = 0f;
    private bool _isActive = false;

    public int _minutes => Mathf.FloorToInt(_currentTime / 60f);
    public int _seconds => Mathf.FloorToInt(_currentTime % 60f);
    public float _totalSeconds => _currentTime;

    void Update()
    {
        if (_isActive) return;

        _currentTime += Time.deltaTime;

        //Ограничение в 99 минут (5940 секунд)
        if (_currentTime > 5940f) _currentTime = 5940f;

        UpdateTimerUI();
    }

    void UpdateTimerUI()
    {
        _timerText.text = string.Format("{0:00}:{1:00}", _minutes, _seconds);
    }

    public void StopTimer() => _isActive = false;

    public int CalculateFinalScore()
    {
        _isActive = true;

        if (_currentTime >= 5940f)
        {
            Debug.Log("<color=black>Время истекло полностью (99 мин). Очки: 0</color>");
            return 0;
        }

        int currentPoints = _initialScore - Mathf.FloorToInt(_currentTime * _pointsPerSecond);

        if (currentPoints < 0) currentPoints = 0;

        if (_currentTime > _maxTimeAllowed)
        {
            currentPoints /= 2;
            Debug.Log("<color=red>Превышен лимит времени! Очки урезаны вдвое.</color>");
        }

        return currentPoints;
    }
}