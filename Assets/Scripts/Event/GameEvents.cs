using System;
using UnityEngine;

public static class GameEvents
{
    public static event Action<int, int> OnScoreInitialized;
    public static event Action<int> OnCrystalCollected;
    public static event Action<int> OnRequestAddScore;
    public static event Action<int> OnRequestChestOpened;
    public static event Action<int> OnChestOpened;
    public static event Action<int> OnPlayerTakeDamage;
    public static event Action<int> OnRequestSpendPoints;
    public static event Action OnPlayerDie;
    public static event Action OnCrystalZero;
    public static event Action OnSendGameOver;
    public static event Action OnLevelVictory;
    public static event Action OnContinuePressed;
    public static event Action<int> OnRespawnsUpdated;
    public static event Action<int> OnRequestAddLife;

    public static event Action<Vector3> OnCrystalPickupSound;
    public static event Action<Vector3> OnChestOpenSound;
    public static event Action<Vector3> OnCrestPickupSound;

    // ƒо стрелки метод, после тело метода
    public static void SendPlayerDie() => OnPlayerDie?.Invoke();
    public static void SendCrystalZero() => OnCrystalZero?.Invoke();

    public static void SendGameOver() => OnSendGameOver?.Invoke();

    public static void SendLevelVictory() => OnLevelVictory?.Invoke();

    public static void SendContinuePressed() => OnContinuePressed?.Invoke();

    public static void SendCrystalCollected(int amount) => OnCrystalCollected?.Invoke(amount);

    public static void SendRequestAddScore(int amount) => OnRequestAddScore?.Invoke(amount);

    public static void SendChestOpened(int amount) => OnChestOpened?.Invoke(amount);

    public static void SendRequestChestOpened(int amount) => OnRequestChestOpened?.Invoke(amount);

    public static void SendPlayerTakeDamage(int damage) => OnPlayerTakeDamage?.Invoke(damage);

    public static void SendScoreInitialized(int diamonds, int chests) => OnScoreInitialized?.Invoke(diamonds, chests);

    //“ратим кристалы на способность замедлени€ времени
    public static void SendRequestSpendPoints(int amount) => OnRequestSpendPoints?.Invoke(amount);

    public static void SendRespawnsUpdated(int count) => OnRespawnsUpdated?.Invoke(count);

    public static void SendRequestAddLife(int amount) => OnRequestAddLife?.Invoke(amount);

    public static void SendCrystalPickupSound(Vector3 pos) => OnCrystalPickupSound?.Invoke(pos);
    public static void SendChestOpenSound(Vector3 pos) => OnChestOpenSound?.Invoke(pos);
    public static void SendCrestPickupSound(Vector3 pos) => OnCrestPickupSound?.Invoke(pos);
}