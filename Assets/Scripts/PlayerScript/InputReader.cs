using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour
{
    //PLAYER
    public Vector2 _MoveInput { get; private set; }
    public Vector2 _LookInput { get; private set; }
    public bool _IsRunning { get; private set; }
    public float _InteractValue { get; private set; }
    public float _PreviousValue { get; private set; }
    public float _LastJumpPressedTime { get; set; }
    public bool _SubmitPressed { get; private set; }

    public System.Action _OnQuitPressed;

    private InputSystem_Actions.PlayerActions _playerActions;

    //UI
    private InputSystem_Actions.UIActions _uiActions;

    private void Awake()
    {
        _SubmitPressed = false;
        _LastJumpPressedTime = 0;

        if (InputManager._Instance == null || InputManager._Instance._actions == null)
        {
            Debug.LogWarning("InputManager еще не инициализирован!");
            return;
        }

        _playerActions = InputManager._Instance._actions.Player;
        _uiActions = InputManager._Instance._actions.UI;
    }

    private void OnEnable()
    {
        //PLAYER
        _playerActions.Move.performed += OnMove;
        _playerActions.Move.canceled += OnMove;
        _playerActions.Look.performed += OnLook;
        _playerActions.Look.canceled += OnLook;
        _playerActions.Sprint.started += OnSprintStarted;
        _playerActions.Sprint.canceled += OnSprintCanceled;
        _playerActions.Jump.started += OnJumpStarted;
        _playerActions.Interact.started += OnInteract;
        _playerActions.Interact.canceled += OnInteract;
        _playerActions.Previous.started += OnPrevious;
        _playerActions.Previous.canceled += OnPrevious;
        _playerActions.Quit.performed += OnQuit;

        //UI
        _uiActions.Submit.performed += OnSubmit;
        _uiActions.Submit.canceled += OnSubmit;
    }

    private void OnDisable()
    {
        //PLAYER
        _playerActions.Move.performed -= OnMove;
        _playerActions.Move.canceled -= OnMove;
        _playerActions.Look.performed -= OnLook;
        _playerActions.Look.canceled -= OnLook;
        _playerActions.Sprint.started -= OnSprintStarted;
        _playerActions.Sprint.canceled -= OnSprintCanceled;
        _playerActions.Jump.started -= OnJumpStarted;
        _playerActions.Interact.started -= OnInteract;
        _playerActions.Interact.canceled -= OnInteract;
        _playerActions.Previous.started -= OnPrevious;
        _playerActions.Previous.canceled -= OnPrevious;
        _playerActions.Quit.performed -= OnQuit;

        //UI
        _uiActions.Submit.performed -= OnSubmit;
        _uiActions.Submit.canceled -= OnSubmit;
    }

    //PLAYER
    private void OnMove(InputAction.CallbackContext ctx) => _MoveInput = ctx.ReadValue<Vector2>();
    private void OnLook(InputAction.CallbackContext ctx) => _LookInput = ctx.ReadValue<Vector2>();
    private void OnSprintStarted(InputAction.CallbackContext ctx) => _IsRunning = true;
    private void OnSprintCanceled(InputAction.CallbackContext ctx) => _IsRunning = false;
    private void OnJumpStarted(InputAction.CallbackContext ctx) => _LastJumpPressedTime = Time.time;
    private void OnInteract(InputAction.CallbackContext ctx) => _InteractValue = ctx.ReadValue<float>();
    private void OnPrevious(InputAction.CallbackContext ctx) => _PreviousValue = ctx.ReadValue<float>();

    private void OnQuit(InputAction.CallbackContext ctx)
    {
        _OnQuitPressed?.Invoke();
    }

    //UI
    private void OnSubmit(InputAction.CallbackContext ctx) => _SubmitPressed = ctx.ReadValueAsButton();
}