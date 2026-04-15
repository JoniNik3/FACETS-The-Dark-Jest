using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    [Header("References")]
    public TextMeshProUGUI _scoreTextDiamond;
    public TextMeshProUGUI _scoreTextChest;
    public TextMeshProUGUI _scoreTextLives;

    private int _totalDiamonds;
    private int _totalChests;
    private int _totalLives;

    private void OnEnable()
    {
        GameEvents.OnCrystalCollected += UpdateScoreDiamond;
        GameEvents.OnChestOpened += UpdateScoreChest;
        GameEvents.OnRespawnsUpdated += UpdateLivesUI;
    }

    private void OnDisable()
    {
        GameEvents.OnCrystalCollected -= UpdateScoreDiamond;
        GameEvents.OnChestOpened -= UpdateScoreChest;
        GameEvents.OnRespawnsUpdated -= UpdateLivesUI;
    }

    private void UpdateScoreDiamond(int totalAmount)
    {
        _totalDiamonds = totalAmount;
        _scoreTextDiamond.text = _totalDiamonds.ToString();
    }

    private void UpdateScoreChest(int totalAmount)
    {
        _totalChests = totalAmount;
        _scoreTextChest.text = _totalChests.ToString();
    }

    private void UpdateLivesUI(int count)
    {
        _totalLives = count;
        _scoreTextLives.text = _totalLives.ToString();
    }
}