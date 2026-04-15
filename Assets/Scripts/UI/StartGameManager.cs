using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class StartGameManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private CanvasGroup _startOverlay;
    [SerializeField] private TextMeshProUGUI _pressAnyKeyText;
    [SerializeField] private float _fadeSpeed = 1.0f;

    [Header("References")]
    [SerializeField] private InputReader _input;

    private bool _hasStarted = false;
    private bool _isReadyToStart = false;

    [Header("Звук готовности")]
    [SerializeField] private SoundType _readySound;
    [SerializeField] private bool _playReadySound = true;

    private IEnumerator Start()
    {

        Time.timeScale = 0f;

        if (_pressAnyKeyText != null)
        {
            _pressAnyKeyText.gameObject.SetActive(false);
            _pressAnyKeyText.alpha = 0f;
        }

        if (InputManager._Instance != null)
            InputManager._Instance.ChangeInputMap(InputManager.InputType.UI);

        if (_startOverlay != null)
        {
            _startOverlay.alpha = 1f;
            _startOverlay.gameObject.SetActive(true);
        }

        yield return StartCoroutine(CheckResourcesRoutine());

        if (_playReadySound && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySFX(_readySound);
        }

        _isReadyToStart = true;
        if (_pressAnyKeyText != null)
        {
            _pressAnyKeyText.gameObject.SetActive(true);
            StartCoroutine(BlinkTextRoutine());
        }
    }

    private IEnumerator CheckResourcesRoutine()
    {
        Debug.Log("[StartGameManager] Проверка ресурсов...");

        //Ждём появления основных менеджеров
        while (InputManager._Instance == null || SoundManager.Instance == null)
        {
            yield return null;
        }

        //Проверка настроек звука
        while (SoundManager.Instance._sounds == null || SoundManager.Instance._sounds.Count == 0)
        {
            yield return null;
        }

        //Дополнительная техническая пауза (прогрузка шейдеров/физики)
        yield return new WaitForSecondsRealtime(1.0f);

        Debug.Log("[StartGameManager] Все системы готовы!");
    }

    private void Update()
    {
        if (!_isReadyToStart || _hasStarted) return;

        if (_input._SubmitPressed)
        {
            StartCoroutine(FadeOutStartScreen());
        }
    }

    private IEnumerator FadeOutStartScreen()
    {
        _hasStarted = true;

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlaySFX(_readySound);

        float elapsed = 0;
        while (elapsed < 1f)
        {
            elapsed += Time.unscaledDeltaTime * _fadeSpeed;
            if (_startOverlay != null) _startOverlay.alpha = Mathf.Lerp(1f, 0f, elapsed);
            yield return null;
        }

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (InputManager._Instance != null)
        {
            InputManager._Instance.ChangeInputMap(InputManager.InputType.Player);
        }

        _input._LastJumpPressedTime = 0;

        if (_startOverlay != null) _startOverlay.gameObject.SetActive(false);

        Debug.Log("Пауза снята, игра началась!");
    }


    private IEnumerator BlinkTextRoutine()
    {
        _pressAnyKeyText.gameObject.SetActive(true);

        while (!_hasStarted)
        {

            var submitAction = InputManager._Instance._actions.UI.Submit;
            string keyName = InputManager._Instance.GetControlName(submitAction);
            bool isGamepad = InputManager._Instance.IsGamepadActive();

            string colorTag = "#FA7800";
            _pressAnyKeyText.text = $"Press <color={colorTag}>[{keyName}]</color> to play";

            float time = Time.unscaledTime * 4f;
            float alpha = (Mathf.Sin(time) + 1f) / 2f;

            _pressAnyKeyText.alpha = alpha;

            yield return null;
        }

        _pressAnyKeyText.alpha = 0f;
    }
}