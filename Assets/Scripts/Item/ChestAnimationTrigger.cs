using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ChestAnimationTrigger : MonoBehaviour
{
    public int _points;
    public string _nameChest;
    public AnimationClip _animationClip;
    public GameObject _animObject;
    public GameObject _triggerObject;
    [SerializeField] private GameObject _openEffectPrefab;


    private bool _isPlayerInside = false;
    private bool _checkOpenChest = false;

    private Trigger _trigerZone;
    private Animator _animationChest;
    private float _interact;
    private InputReader _inputReader;


    public void Start()
    {
        _trigerZone = _triggerObject.GetComponent<Trigger>();

        if (_trigerZone == null)
        {
            Debug.LogWarning($"component TRIGGER not found on trigerZone: {_triggerObject.name}.");
            return;
        }

        _animationChest = _animObject.GetComponent<Animator>();

        if (_animationChest == null)
        {
            Debug.LogWarning($"component ANIMATION not found on animation object: {_animObject.name}.");
            return;
        }
    }


    void OnPickedUp()
    {
        GameEvents.SendRequestChestOpened(_points);
        GameEvents.SendChestOpenSound(transform.position);

        if (_openEffectPrefab != null)
        {
            Instantiate(_openEffectPrefab, transform.position, Quaternion.identity);
        }
    }


    private void PlayChestAnimation()
    {
        if (_animationChest != null && _animationClip != null)
        {
            _animationChest.SetTrigger(_animationClip.name);
        }
        else
        {
            Debug.LogWarning("Animation component or AnimationClip is not assigned!");
        }
    }

    private void Update()
    {
        _isPlayerInside = _trigerZone._isPlayerInside;

        if (_isPlayerInside == true) 
        {
            _inputReader = _trigerZone._trigeredObject.GetComponent<InputReader>();
            _interact = _inputReader._InteractValue;

            if (_interact > 0 && _checkOpenChest != true)
            {
                _checkOpenChest = true;
                PlayChestAnimation();
                OnPickedUp();
            }
        }

    }
}
