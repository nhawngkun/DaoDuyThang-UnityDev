using UnityEngine;

public class PlayerAnim : MonoBehaviour
{
    public Animator _Animator;

    private PlayerController _controller;

    private void OnValidate()
    {
        if (_Animator == null)
            _Animator = GetComponent<Animator>();
    }

    private void Awake()
    {
        _controller = GetComponentInParent<PlayerController>();

        if (_controller == null)
        {
            Debug.LogError($"[PlayerAnim] Không tìm thấy PlayerController ở GameObject cha của '{name}'.", this);
        }
    }

    private void OnEnable()
    {
        if (_controller == null) return;

        _controller.OnJump += HandleJump;
        _controller.OnAttackStart += HandleAttackStart;
        _controller.OnAttackEnd += HandleAttackEnd;
        _controller.OnClimbStart += HandleClimbStart;
        _controller.OnClimbEnd += HandleClimbEnd;
    }

    private void OnDisable()
    {
        if (_controller == null) return;

        _controller.OnJump -= HandleJump;
        _controller.OnAttackStart -= HandleAttackStart;
        _controller.OnAttackEnd -= HandleAttackEnd;
        _controller.OnClimbStart -= HandleClimbStart;
        _controller.OnClimbEnd -= HandleClimbEnd;
    }

    void Update()
    {
        SyncMoveAndJump();
        SyncClimb();
    }

    void SyncMoveAndJump()
    {
        if (_Animator == null || !_Animator.gameObject.activeSelf) return;

        _Animator.SetBool(AnimatorParameters.IS_MOVE, _controller.IsMove);
        _Animator.SetBool(AnimatorParameters.IS_JUMP, _controller.IsJump);
    }

    void SyncClimb()
    {
        if (_Animator == null || !_Animator.gameObject.activeSelf) return;

        if (_controller.IsClimb)
        {
            _Animator.speed = _controller.IsClimbMoving ? 1f : 0f;
        }
    }

    void HandleJump()
    {
    }

    void HandleAttackStart()
    {
        if (_Animator == null) return;
        _Animator.SetBool(AnimatorParameters.IS_ATTACK, true);
    }

    void HandleAttackEnd()
    {
        if (_Animator == null) return;
        _Animator.SetBool(AnimatorParameters.IS_ATTACK, false);
    }

    public void AnimEvent_AttackEnd()
    {
        if (_controller == null) return;
        _controller.EndAttack();
    }

    void HandleClimbStart()
    {
        if (_Animator == null) return;
        _Animator.SetBool(AnimatorParameters.IS_CLIMB, true);
        _Animator.speed = 1f;
    }

    void HandleClimbEnd()
    {
        if (_Animator == null) return;
        _Animator.SetBool(AnimatorParameters.IS_CLIMB, false);
        _Animator.speed = 1f;
    }
}

public static class AnimatorParameters
{
    public static readonly int IS_MOVE = Animator.StringToHash("IsMove");
    public static readonly int IS_JUMP = Animator.StringToHash("IsJump");
    public static readonly int IS_ATTACK = Animator.StringToHash("IsAttack");
    public static readonly int IS_CLIMB = Animator.StringToHash("IsClimb");
}