using System;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager _Instance { get; private set; }
    public InputSystem_Actions _actions;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Init()
    {
        if (_Instance != null) return;

        GameObject go = new GameObject("InputManager");
        _Instance = go.AddComponent<InputManager>();
        DontDestroyOnLoad(go);
    }

    public void Awake()
    {
        if (_Instance != null && _Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _actions = new InputSystem_Actions();
        _actions.Enable();
    }

    public string GetControlName(InputAction action)
    {
        if (action == null) return "...";
        return action.GetBindingDisplayString(
       group: IsGamepadActive() ? "Gamepad" : "Keyboard&Mouse"
        );
    }

    public bool IsGamepadActive()
    {
        var lastDevice = InputSystem.devices
         .OrderByDescending(d => d.lastUpdateTime)
         .FirstOrDefault();

        if (lastDevice != null)
        {
            return lastDevice is Gamepad;
        }

        return false;
    }

    public void OnDestroy()
    {
        if (_Instance == this)
        {
            _actions.Disable();
            _actions = null;
            _Instance = null;
        }
    }

    public void ChangeInputMap(InputType inputType)
    {
        switch (inputType)
        {
            case InputType.Player:
                _actions.Player.Enable();
                _actions.UI.Disable();
                break;
            case InputType.UI:
                _actions.Player.Disable();
                _actions.UI.Enable();
                break;
        }
    }

    public enum InputType { Player, UI }
}