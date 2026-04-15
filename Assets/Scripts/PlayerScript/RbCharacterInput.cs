using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Windows;

[RequireComponent(typeof(Rigidbody))]
public class RbCharacterInput : MonoBehaviour, IJumpable
{
    [Header("Movement")]
    public float _moveSpeed = 10f;
    public float _sprintMultiplier = 1.5f;
    public float _jumpForce = 7f;
    public float _groundDrag = 5f;
    public float _rotationSpeed = 10f;

    [Header("Coyote Time")]
    public float _coyoteTime = 0.15f;
    private float _coyoteCounter;
    public float _jumpBufferTime = 0.2f;

    [Header("Ground Check")]
    public LayerMask _groundLayer;
    public LayerMask _platformLayer;
    public Transform _groundCheck;
    public float _checkRadius = 0.3f;
    public bool _isGrounded;
    private bool _isOnPlatform;

    [Header("Air Control")]
    [Range(0, 1)]
    public float _airControlMultiplier = 0.5f;
    private float _airControlBlockTime = 0.3f;
    public float _landingBobAmount = 0.2f;
    private float _landingOffset = 0f;

    [Header("First Person Bob")]
    public float _walkBobSpeed = 10f;
    public float _walkBobAmount = 0.05f;
    public float _sprintBobSpeed = 14f;
    public float _sprintBobAmount = 0.1f;

    private float _timer = 0;
    private Vector3 _defaultPos;

    private CinemachineBasicMultiChannelPerlin _noise;

    [Header("Camera Tilt")]
    public float _tiltAmount = 2f;
    public float _tiltSpeed = 5f;
    private bool _wasGrounded;

    private Rigidbody _rb;

    private InputReader _inputReader;
    private ScorePlayer _score;
    [SerializeField] private CinemachineCamera _cinemachineCamera;

    private bool _isSlowMoCooldown = false;
    public int _costSlowMo = 3; 

    void Start()
    {
        _inputReader = GetComponent<InputReader>();
        _score = this.GetComponent<ScorePlayer>();
        _rb = GetComponent<Rigidbody>();
        _rb.freezeRotation = true;
        _defaultPos = _cinemachineCamera.transform.localPosition;
    }

    void Update()
    {

        HandleHeadBob();
        HandleCameraTilt();
        HandleLandingEffect();
        ActivateSlowMo();

        _isGrounded = Physics.CheckSphere(_groundCheck.position, _checkRadius, _groundLayer);
        _isOnPlatform = Physics.CheckSphere(_groundCheck.position, _checkRadius, _platformLayer);

        bool canMoveNormally = (_isGrounded || _isOnPlatform) && _airControlBlockTime <= 0;

        if (canMoveNormally)
        {
            _coyoteCounter = _coyoteTime;
            _rb.linearDamping = _groundDrag;
        }
        else
        {
            _coyoteCounter -= Time.deltaTime;
            _rb.linearDamping = 0;
        }

        bool canJump = (_isGrounded || _isOnPlatform) && _coyoteCounter > 0;
        bool jumpBufferValid = Time.time - _inputReader._LastJumpPressedTime <= _jumpBufferTime;

        if (jumpBufferValid && canJump)
        {
            Jump();
        }

        RotateCharacter();
    }

    void FixedUpdate()
    {
        MovePlayer();
    }

    private Vector3 GetForward()
    {
        Vector3 forward = _cinemachineCamera.transform.forward;
        forward.y = 0f;
        return forward.normalized;
    }

    private Vector3 GetRight()
    {
        Vector3 right = _cinemachineCamera.transform.right;
        right.y = 0f;
        return right.normalized;
    }

    void MovePlayer()
    {

        if (_airControlBlockTime > 0)
        {
            _airControlBlockTime -= Time.fixedDeltaTime;
            return;
        }

        Vector3 moveDir = (GetForward() * _inputReader._MoveInput.y + GetRight() * _inputReader._MoveInput.x).normalized;
        float targetSpeed = _moveSpeed * (_inputReader._IsRunning ? _sprintMultiplier : 1f);

        if (_isGrounded || _isOnPlatform)
        {
            Vector3 targetVel = moveDir * targetSpeed;
            _rb.linearVelocity = new Vector3(targetVel.x, _rb.linearVelocity.y, targetVel.z);
        }
        else
        {
            Vector3 currentHorizontalVel = new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z);

            if (moveDir.magnitude > 0.1f)
            {
                Vector3 targetAirVel = moveDir * targetSpeed;

                if (currentHorizontalVel.magnitude > targetSpeed + 0.1f)
                {
                    Vector3 combinedVel = Vector3.Lerp(currentHorizontalVel.normalized, moveDir, _airControlMultiplier * Time.fixedDeltaTime);
                    Vector3 finalVel = combinedVel.normalized * currentHorizontalVel.magnitude;
                    _rb.linearVelocity = new Vector3(finalVel.x, _rb.linearVelocity.y, finalVel.z);
                }
                else
                {
                    Vector3 lerpedVel = Vector3.Lerp(currentHorizontalVel, targetAirVel, _airControlMultiplier * Time.fixedDeltaTime * 5f);
                    _rb.linearVelocity = new Vector3(lerpedVel.x, _rb.linearVelocity.y, lerpedVel.z);
                }
            }
        }
    }

    private void Jump()
    {
        _coyoteCounter = 0;

        float jumpVelocity = Mathf.Sqrt(2 * Mathf.Abs(Physics.gravity.y) * _jumpForce);
        _rb.linearVelocity = new Vector3(_rb.linearVelocity.x, jumpVelocity, _rb.linearVelocity.z);
    }

    void RotateCharacter()
    {
        /*
        if (_inputReader.MoveInput.magnitude > 0.1f)
        {
            Vector3 moveDir = (GetForward() * _inputReader.MoveInput.y + GetRight() * _inputReader.MoveInput.x).normalized;
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }*/
    }

    public void ApplyLaunchForce(Vector3 force)
    {
        _rb.linearVelocity = Vector3.zero;
        _airControlBlockTime = 0.3f;
        _rb.AddForce(force, ForceMode.VelocityChange);

        _coyoteCounter = 0;
    }

    private void HandleHeadBob()
    {
        bool isMoving = _inputReader._MoveInput.magnitude > 0.1f && _isGrounded;

        if (isMoving)
        {

            float speed = _inputReader._IsRunning ? _sprintBobSpeed : _walkBobSpeed;
            float amount = _inputReader._IsRunning ? _sprintBobAmount : _walkBobAmount;

            _timer += Time.deltaTime * speed;

            float x = Mathf.Cos(_timer / 2) * amount;
            float y = Mathf.Sin(_timer) * amount;

            _cinemachineCamera.transform.localPosition = _defaultPos + new Vector3(x, y, 0);
        }
        else
        {

            _timer = 0;
            _cinemachineCamera.transform.localPosition = Vector3.Lerp(_cinemachineCamera.transform.localPosition, _defaultPos, Time.deltaTime * 10f);
        }
    }

    private void HandleCameraTilt()
    {

        float targetTilt = -_inputReader._MoveInput.x * _tiltAmount;

        float currentTilt = Mathf.LerpAngle(_cinemachineCamera.transform.localEulerAngles.z, targetTilt, Time.deltaTime * _tiltSpeed);

        Vector3 angles = _cinemachineCamera.transform.localEulerAngles;
        _cinemachineCamera.transform.localEulerAngles = new Vector3(angles.x, angles.y, currentTilt);
    }

    private void HandleLandingEffect()
    {
        if (_isGrounded && !_wasGrounded)
        {
            if (_rb.linearVelocity.y < -5f)
            {
                _landingOffset = Mathf.Abs(_rb.linearVelocity.y) * 0.02f;
            }
        }

        _wasGrounded = _isGrounded;
        _landingOffset = Mathf.Lerp(_landingOffset, 0f, Time.deltaTime * 10f);
    }

    public void ActivateSlowMo()
    {
        if (_inputReader._PreviousValue > 0 && !_isSlowMoCooldown)
        {
            if (_score != null && _score._Points >= _costSlowMo)
            {
                float duration = 5f;

                TimeManager.Instance.DoSlowMotion(duration, 0.5f);
                GameEvents.SendRequestSpendPoints(_costSlowMo);
                StartCoroutine(SlowMoCooldownRoutine(duration));
            }
            else
            {
                Debug.Log("Недостаточно кристаллов для замедления!");
            }
        }
    }

    private IEnumerator SlowMoCooldownRoutine(float duration)
    {
        _isSlowMoCooldown = true;

        yield return new WaitForSecondsRealtime(duration);

        _isSlowMoCooldown = false;
    }
}