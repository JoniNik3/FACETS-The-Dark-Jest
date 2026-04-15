using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelResultManager : MonoBehaviour
{
    [Header("Настройки стоимости (Очков за 1 шт)")]
    public int _pricePerCrystal = 10;
    public int _pricePerChest = 50;
    public int _pricePerLife = 100;

    [Header("UI Поля: Количество")]
    public TextMeshProUGUI _countCrystals;
    public TextMeshProUGUI _countChests;
    public TextMeshProUGUI _countLives;
    public TextMeshProUGUI _timeDisplay;

    [Header("UI Поля: Очки")]
    public TextMeshProUGUI _pointsCrystals;
    public TextMeshProUGUI _pointsChests;
    public TextMeshProUGUI _pointsLives;
    public TextMeshProUGUI _pointsTime;
    public TextMeshProUGUI _totalScoreText;

    [Header("UI Подсказка кнопки")]
    public TextMeshProUGUI _continuePromptText;

    [Header("Ссылки на системы")]
    public GameObject _resultPanel;
    public ScorePlayer _playerStats;
    public PlayerRespawnSystem _respawnSystem;
    public LevelTimer _levelTimer;
    public ContinueManager _continueManager;

    [Header("UI Панели для скрытия")]
    public GameObject _gameItemUI;
    public GameObject _gameTimerUI;

    [Header("Настройки анимации")]
    public float _scrollDuration = 1.0f;
    public float _stepDelay = 0.5f;

    private void OnEnable()
    {
        GameEvents.OnSendGameOver += ShowGameOver;
        GameEvents.OnLevelVictory += ShowVictory;
    }

    private void OnDisable()
    {
        GameEvents.OnSendGameOver -= ShowGameOver;
        GameEvents.OnLevelVictory -= ShowVictory;
    }

    public void ShowGameOver() => ShowResults(false);
    public void ShowVictory() => ShowResults(true);

    private void ShowResults(bool isWin)
    {
        if (_gameItemUI != null) _gameItemUI.SetActive(false);
        if (_gameTimerUI != null) _gameTimerUI.SetActive(false);

        _levelTimer.StopTimer();
        _resultPanel.SetActive(true);

        InitialHideAll();

        if (PauseManager._Instance != null)
        {
            PauseManager._Instance.SetPause(true);
        }
        else
        {
            Time.timeScale = 0f;
        }

        StartCoroutine(AnimateResultsRoutine(isWin));
    }

    private IEnumerator AnimateResultsRoutine(bool isWin)
    {
        int cry = _playerStats._Points;
        int chsCount = _playerStats._Chest;
        int lvs = _respawnSystem.CurrentRespawns;

        int cryScore = cry * _pricePerCrystal;
        int chsScore = chsCount * _pricePerChest;
        int lvsScore = lvs * _pricePerLife;

        int tScore = isWin ? _levelTimer.CalculateFinalScore() : 0;

        yield return StartCoroutine(ScrollAndFade(
            new[] { _countCrystals, _countChests, _countLives },
            new[] { cry, chsCount, lvs }));
        yield return new WaitForSecondsRealtime(_stepDelay);

        yield return StartCoroutine(ScrollAndFade(
            new[] { _pointsCrystals, _pointsChests, _pointsLives },
            new[] { cryScore, chsScore, lvsScore }));
        yield return new WaitForSecondsRealtime(_stepDelay);

        _timeDisplay.text = string.Format("{0:00}:{1:00}", _levelTimer._minutes, _levelTimer._seconds);
        yield return StartCoroutine(ScrollAndFade(new[] { _timeDisplay, _pointsTime }, new[] { 0, tScore }, true));
        yield return new WaitForSecondsRealtime(_stepDelay);

        int total = cryScore + chsScore + lvsScore + tScore;

        if (_levelTimer._totalSeconds > _levelTimer._maxTimeAllowed)
        {
            total /= 2;
            _totalScoreText.text = $"{total} <color=red><size=70%>(50% PENALTY)</color>";
        }
        else
        {
            _totalScoreText.text = total.ToString();
        }

        SetTextAlpha(_totalScoreText, 1f);

        if (_continuePromptText != null)
        {
            _continuePromptText.gameObject.SetActive(true);
            StartCoroutine(UpdateContinuePromptRoutine());
        }

        if (_continueManager != null)
        {
            yield return StartCoroutine(_continueManager.WaitForContinue());
        }
        else
        {
            yield return new WaitForSecondsRealtime(2f);
        }

        RestartLevel();
    }

    private IEnumerator UpdateContinuePromptRoutine()
    {
        while (true)
        {
            if (InputManager._Instance != null)
            {
                var action = InputManager._Instance._actions.Player.Interact;
                string keyName = InputManager._Instance.GetControlName(action);
                bool isGamepad = InputManager._Instance.IsGamepadActive();

                string colorTag = "#FA7800";
                _continuePromptText.text = $"Press <color={colorTag}>[{keyName}]</color> to continue";

                float alpha = (Mathf.Sin(Time.unscaledTime * 4f) + 1f) / 2f;
                SetTextAlpha(_continuePromptText, alpha);
            }
            yield return null;
        }
    }

    private void RestartLevel()
    {
        if (PauseManager._Instance != null)
            PauseManager._Instance.SetPause(false);

        if (SoundManager.Instance != null)
            SoundManager.Instance.StopMusic();

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }

    private IEnumerator ScrollAndFade(TextMeshProUGUI[] texts, int[] targets, bool isTimeRow = false)
    {
        float elapsed = 0;
        while (elapsed < _scrollDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / _scrollDuration);

            for (int i = 0; i < texts.Length; i++)
            {
                SetTextAlpha(texts[i], progress);

                if (isTimeRow)
                {
                    if (i == 1) texts[i].text = Mathf.FloorToInt(targets[i] * progress).ToString();
                }
                else
                {
                    texts[i].text = Mathf.FloorToInt(targets[i] * progress).ToString();
                }
            }
            yield return null;
        }

        for (int i = 0; i < texts.Length; i++)
        {
            SetTextAlpha(texts[i], 1f);
            if (!isTimeRow || i == 1) texts[i].text = targets[i].ToString();
        }
    }

    private void InitialHideAll()
    {
        if (_continuePromptText != null)
        {
            SetTextAlpha(_continuePromptText, 0);
            _continuePromptText.gameObject.SetActive(false);
        }

        SetTextAlpha(_countCrystals, 0); SetTextAlpha(_countChests, 0); SetTextAlpha(_countLives, 0);
        SetTextAlpha(_pointsCrystals, 0); SetTextAlpha(_pointsChests, 0); SetTextAlpha(_pointsLives, 0);
        SetTextAlpha(_timeDisplay, 0); SetTextAlpha(_pointsTime, 0); SetTextAlpha(_totalScoreText, 0);
    }

    private void SetTextAlpha(TextMeshProUGUI txt, float alpha)
    {
        if (txt == null) return;
        Color c = txt.color;
        c.a = alpha;
        txt.color = c;
    }
}