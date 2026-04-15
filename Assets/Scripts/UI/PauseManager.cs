using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public static PauseManager _Instance;
    public bool _IsPaused { get; private set; }

    [SerializeField] private GameObject _startMenuPanel;

    private void Awake()
    {
        if (_Instance == null) _Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        SetPause(true, _startMenuPanel);
    }

    public void SetPause(bool pause, GameObject panel = null)
    {
        _IsPaused = pause;
        Time.timeScale = pause ? 0f : 1f;

        if (InputManager._Instance != null)
        {
            var map = pause ? InputManager.InputType.UI : InputManager.InputType.Player;
            InputManager._Instance.ChangeInputMap(map);
        }

        Cursor.lockState = pause ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = pause;

        if (panel != null)
        {
            panel.SetActive(pause);
        }
    }

    public void UnpauseGame() => SetPause(false, _startMenuPanel);
}