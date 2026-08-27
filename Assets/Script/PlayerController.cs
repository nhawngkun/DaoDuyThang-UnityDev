using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float _RunSpeed = 7f;
    public float _RotateSpeed = 10f;

    public float _Gravity = -20f;

    public float _JumpHeight = 2f;

    public VariableJoystick_SilkyWoods _Joystick;
    public float _AttackCollectRadius = 3.5f;

    public LayerMask _ClimbableLayer;
    public float _ClimbCheckDistance = 0.6f;
    public float _ClimbSpeed = 3f;
    public Vector3 _ClimbCheckOffset = new Vector3(0f, 1f, 0f);
    public float _ClimbTopClearance = 0.3f;
    public float _VaultForwardDistance = 0.6f;

    public bool IsMove { get; private set; }
    public bool IsJump { get; private set; }
    public bool IsAttack { get; private set; }
    public bool IsClimb { get; private set; }
    public bool IsClimbMoving { get; private set; }
    public float AttackID { get; private set; }
    public bool IsGrounded { get; private set; }

    public event Action OnJump;
    public event Action OnAttackStart;
    public event Action OnAttackEnd;
    public event Action OnClimbStart;
    public event Action OnClimbEnd;

    private CharacterController _controller;
    private Vector3 _moveDir;
    private float _verticalVelocity;
    private bool _isAttacking = false;
    private bool _isClimbing = false;
    private Vector3 _climbWallNormal;

    private Vector3 _initialPosition;
    private Quaternion _initialRotation;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _initialPosition = transform.position;
        _initialRotation = transform.rotation;
    }

    public void ResetToInitialPosition()
    {
        if (_controller == null) _controller = GetComponent<CharacterController>();

        if (_controller != null) _controller.enabled = false;
        transform.position = _initialPosition;
        transform.rotation = _initialRotation;
        if (_controller != null) _controller.enabled = true;

        _verticalVelocity = 0f;
        _isAttacking = false;
        _isClimbing = false;
        IsMove = false;
        IsJump = false;
    }

    void Update()
    {
        CheckGround();

        if (_isClimbing)
        {
            HandleClimb();
        }
        else
        {
            HandleMovement();
            HandleJump();
            HandleAttack();
            CheckClimbEnter();
            ApplyGravity();
        }

        UpdateState();
    }

    void CheckGround()
    {
        IsGrounded = _controller.isGrounded;

        if (IsGrounded && _verticalVelocity < 0f)
            _verticalVelocity = -2f;
    }

    void HandleMovement()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        if (_Joystick == null)
        {
            _Joystick = FindFirstObjectByType<VariableJoystick_SilkyWoods>();
        }

        if (_Joystick != null && (Mathf.Abs(_Joystick.Horizontal) > 0.05f || Mathf.Abs(_Joystick.Vertical) > 0.05f))
        {
            h = _Joystick.Horizontal;
            v = _Joystick.Vertical;
        }

        Vector3 input = new Vector3(h, 0f, v);
        bool isPressingMove = input.sqrMagnitude > 0.01f;

        if (isPressingMove)
        {
            Camera cam = Camera.main;
            Vector3 camForward = cam != null ? cam.transform.forward : Vector3.forward;
            Vector3 camRight = cam != null ? cam.transform.right : Vector3.right;

            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            _moveDir = (camForward * v + camRight * h).normalized;

            Quaternion targetRot = Quaternion.LookRotation(_moveDir, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, _RotateSpeed * Time.deltaTime);

            Vector3 motion = _moveDir * _RunSpeed * Time.deltaTime;
            _controller.Move(motion);
        }

        IsMove = isPressingMove;
    }

    void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded && !_isAttacking)
        {
            TriggerJump();
        }
    }

    public void TriggerJump()
    {
        if (IsGrounded && !_isAttacking && enabled)
        {
            _verticalVelocity = Mathf.Sqrt(_JumpHeight * -2f * _Gravity);
            OnJump?.Invoke();
        }
    }

    void ApplyGravity()
    {
        _verticalVelocity += _Gravity * Time.deltaTime;
        _controller.Move(new Vector3(0f, _verticalVelocity * Time.deltaTime, 0f));
    }

    void HandleAttack()
    {
        if (Input.GetKeyDown(KeyCode.Z) && !_isAttacking)
        {
            StartAttack();
        }
    }

    public void TriggerAttack()
    {
        if (!_isAttacking && enabled)
        {
            StartAttack();
        }
    }

    void StartAttack()
    {
        _isAttacking = true;
        AttackID = 0f;
        OnAttackStart?.Invoke();

        CollectNearbyGems();
    }

    private void CollectNearbyGems()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position + Vector3.up * 0.8f, _AttackCollectRadius);
        UiGameplay uiGameplay = UIManager.Instance != null ? UIManager.Instance.GetUI<UiGameplay>() : FindFirstObjectByType<UiGameplay>();
        RectTransform targetIcon = uiGameplay != null ? uiGameplay._GemIcon : null;
        Canvas canvas = uiGameplay != null ? uiGameplay.GetComponent<Canvas>() : null;
        Camera canvasCam = canvas != null && canvas.renderMode == RenderMode.ScreenSpaceCamera ? canvas.worldCamera : null;

        foreach (Collider hit in hits)
        {
            GemItem gem = hit.GetComponent<GemItem>();
            if (gem == null) gem = hit.GetComponentInParent<GemItem>();

            if (gem != null && gem.gameObject.activeSelf && !gem.IsBeingCollected)
            {
                int scoreVal = gem._ScoreValue;
                gem.Collect(targetIcon, canvasCam, () =>
                {
                    if (GameManager.Instance != null)
                    {
                        GameManager.Instance.AddGemScore(scoreVal);
                    }
                });
            }
        }
    }

    public void EndAttack()
    {
        if (!_isAttacking) return;

        _isAttacking = false;
        OnAttackEnd?.Invoke();
    }

    void CheckClimbEnter()
    {
        float v = Input.GetAxisRaw("Vertical");
        if (v <= 0.1f) return;

        Vector3 origin = transform.position + _ClimbCheckOffset;
        if (Physics.Raycast(origin, transform.forward, out RaycastHit hit,
                             _ClimbCheckDistance, _ClimbableLayer))
        {
            StartClimb(hit.normal);
        }
    }

    void StartClimb(Vector3 wallNormal)
    {
        _isClimbing = true;
        _climbWallNormal = wallNormal;

        transform.rotation = Quaternion.LookRotation(-wallNormal, Vector3.up);
        _verticalVelocity = 0f;

        OnClimbStart?.Invoke();
    }

    void HandleClimb()
    {
        Vector3 topCheckOrigin = transform.position + _ClimbCheckOffset
                                  + Vector3.up * _ClimbCheckDistance;
        bool stillWall = Physics.Raycast(topCheckOrigin, transform.forward,
                                          _ClimbCheckDistance, _ClimbableLayer);

        if (!stillWall)
        {
            EndClimb(vault: true);
            return;
        }

        float v = Input.GetAxisRaw("Vertical");

        if (v < -0.1f)
        {
            EndClimb(vault: false);
            return;
        }

        IsClimbMoving = v > 0.01f;

        Vector3 climbMotion = Vector3.up * _ClimbSpeed * Mathf.Max(v, 0f) * Time.deltaTime;
        _controller.Move(climbMotion);
    }

    void EndClimb(bool vault)
    {
        _isClimbing = false;
        IsClimbMoving = false;

        if (vault)
        {
            _controller.Move(transform.forward * _VaultForwardDistance
                              + Vector3.up * _ClimbTopClearance);
        }

        _verticalVelocity = 0f;
        OnClimbEnd?.Invoke();
    }

    void UpdateState()
    {
        IsJump = !IsGrounded && !_isClimbing;
        IsAttack = _isAttacking;
        IsClimb = _isClimbing;
        if (!_isClimbing)
        {
            IsClimbMoving = false;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 origin = transform.position + _ClimbCheckOffset;
        Gizmos.DrawLine(origin, origin + transform.forward * _ClimbCheckDistance);
    }
}