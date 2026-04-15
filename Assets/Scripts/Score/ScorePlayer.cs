using System.Net;
using UnityEngine;

public class ScorePlayer : MonoBehaviour
{
    [Header("Current Stats")]
    public int _Points = 0;
    public int _Chest = 0;

    private void Start()
    {
        SyncAll();
    }
    private void OnEnable()
    {
        GameEvents.OnRequestAddScore += AddScore;
        GameEvents.OnRequestChestOpened += AddChest;
        GameEvents.OnPlayerTakeDamage += TakeDamage;
        GameEvents.OnCrystalZero += ResetPoints;
        GameEvents.OnRequestSpendPoints += SpendPoints;
    }

    private void OnDisable()
    {
        GameEvents.OnRequestAddScore -= AddScore;
        GameEvents.OnRequestChestOpened -= AddChest;
        GameEvents.OnPlayerTakeDamage -= TakeDamage;
        GameEvents.OnCrystalZero -= ResetPoints;
        GameEvents.OnRequestSpendPoints -= SpendPoints;
    }

    private void AddScore(int amount)
    {
        Debug.Log($"ScorePlayer: Получен запрос на добавление {amount} очков");
        _Points += amount;

        SyncPoints();
    }

    private void AddChest(int amount)
    {
        _Chest += amount;
        SyncChests();
    }

    private void TakeDamage(int amount)
    {
        if (_Points <= 0) return;

        _Points -= amount;

        if (_Points <= 0)
        {
            _Points = 0;
            SyncPoints();
            Debug.Log("Кристаллы кончились! Вызываем смерть...");
            GameEvents.SendPlayerDie();
        }
        else
        {
            SyncPoints();
        }
    }

    private void SpendPoints(int amount)
    {
        if (_Points >= amount)
        {
            _Points -= amount;
            SyncPoints();
        }
    }

    private void ResetPoints()
    {
        Debug.Log("ScorePlayer: Получен сигнал на ОБНУЛЕНИЕ");
        if (_Points == 0) return;
        _Points = 0;
        SyncPoints();
        Debug.Log("SCORE"+ _Points);
    }

    private void SyncPoints() => GameEvents.SendCrystalCollected(_Points);
    private void SyncChests() => GameEvents.SendChestOpened(_Chest);
    private void SyncAll() { SyncPoints(); SyncChests(); }
}