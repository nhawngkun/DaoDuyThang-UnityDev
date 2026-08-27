using UnityEngine;
using UnityEngine.EventSystems;

public class CameraFollow : MonoBehaviour
{
    private enum CameraState { Intro, Blending, Follow }

    public Transform _Target;
    public Vector3 _LookAtOffset = new Vector3(0f, 1.5f, 0f);

    public float _Distance = 6f;
    public float _MinPitch = -10f;
    public float _MaxPitch = 60f;
    public float _DefaultPitch = 20f;

    public float _SensitivityX = 0.4f;
    public float _SensitivityY = 0.3f;

    public float _SmoothTime = 0.18f;
    public float _AngleSmoothTime = 0.15f;
    public float _RotationSmoothSpeed = 10f;

    public bool _RequireMouseButtonToRotate = true;
    public int _MouseButton = 0;

    public bool _PlayIntroOnStart = true;
    public Transform _IntroCenter;

    public float _IntroHeight = 35f;
    public float _IntroRadius = 20f;
    public float _IntroOrbitSpeed = 18f;
    public float _IntroDuration = 4f;
    public float _BlendDuration = 1.6f;
    public AnimationCurve _BlendCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private float _targetYaw;
    private float _targetPitch;
    private float _currentYaw;
    private float _currentPitch;

    private float _yawVelocity;
    private float _pitchVelocity;

    private Vector3 _currentVelocity;
    private Vector3 _lastMousePosition;
    private bool _isDraggingCamera = false;
    private int _activeCameraTouchId = -1;

    private CameraState _state = CameraState.Follow;
    private PlayerController _playerController;

    private float _introAngle;
    private float _introTimer;

    private float _blendTimer;
    private Vector3 _blendStartPos;
    private Quaternion _blendStartRot;

    private void Awake()
    {
        FindTargetIfNull();
        _targetYaw = _currentYaw = transform.eulerAngles.y;
        _targetPitch = _currentPitch = _DefaultPitch;
    }

    public bool IsIntroRunning => _state == CameraState.Intro || _state == CameraState.Blending;

    private void Start()
    {
        FindTargetIfNull();
        if (_Target != null)
        {
            _targetYaw = _currentYaw = _Target.eulerAngles.y;
            _playerController = _Target.GetComponentInParent<PlayerController>();
            if (_playerController == null)
                _playerController = _Target.GetComponent<PlayerController>();
        }

        _state = CameraState.Follow;
    }

    private void FindTargetIfNull()
    {
        if (_Target == null)
        {
            PlayerController player = FindFirstObjectByType<PlayerController>();
            if (player != null)
            {
                _Target = player.transform;
            }
        }
    }

    public void StartIntro()
    {
        _state = CameraState.Intro;
        _introAngle = 0f;
        _introTimer = 0f;

        SetPlayerControlEnabled(false);

        Vector3 center = GetIntroCenter();
        Vector3 startPos = center + new Vector3(_IntroRadius, _IntroHeight, 0f);
        transform.position = startPos;
        transform.rotation = Quaternion.LookRotation(center - startPos, Vector3.up);
    }

    private Vector3 GetIntroCenter()
    {
        if (_IntroCenter != null) return _IntroCenter.position;
        if (_Target != null) return _Target.position;
        return transform.position;
    }

    private void SetPlayerControlEnabled(bool enabled)
    {
        if (_playerController != null)
            _playerController.enabled = enabled;
    }

    private void Update()
    {
        if (_state == CameraState.Follow)
        {
            HandleInput();
        }
    }

    private void HandleInput()
    {
        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);

                if (touch.phase == TouchPhase.Began)
                {
                    if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                        continue;

                    if (_activeCameraTouchId == -1)
                    {
                        _activeCameraTouchId = touch.fingerId;
                    }
                }
                else if (touch.phase == TouchPhase.Moved && touch.fingerId == _activeCameraTouchId)
                {
                    _targetYaw += touch.deltaPosition.x * _SensitivityX;
                    _targetPitch -= touch.deltaPosition.y * _SensitivityY;
                    _targetPitch = Mathf.Clamp(_targetPitch, _MinPitch, _MaxPitch);
                }
                else if ((touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) && touch.fingerId == _activeCameraTouchId)
                {
                    _activeCameraTouchId = -1;
                }
            }
        }
        else
        {
            _activeCameraTouchId = -1;

            if (Input.GetMouseButtonDown(_MouseButton))
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                {
                    _isDraggingCamera = false;
                }
                else
                {
                    _isDraggingCamera = true;
                    _lastMousePosition = Input.mousePosition;
                }
            }
            else if (Input.GetMouseButton(_MouseButton) && _isDraggingCamera)
            {
                Vector3 delta = Input.mousePosition - _lastMousePosition;
                _targetYaw += delta.x * _SensitivityX;
                _targetPitch -= delta.y * _SensitivityY;
                _targetPitch = Mathf.Clamp(_targetPitch, _MinPitch, _MaxPitch);
                _lastMousePosition = Input.mousePosition;
            }
            else if (Input.GetMouseButtonUp(_MouseButton))
            {
                _isDraggingCamera = false;
            }
        }
    }

    private void LateUpdate()
    {
        if (_Target == null) return;

        switch (_state)
        {
            case CameraState.Intro:
                UpdateIntro();
                break;
            case CameraState.Blending:
                UpdateBlend();
                break;
            case CameraState.Follow:
                UpdateFollow();
                break;
        }
    }

    private void UpdateIntro()
    {
        _introTimer += Time.deltaTime;
        _introAngle += _IntroOrbitSpeed * Time.deltaTime;

        Vector3 center = GetIntroCenter();
        float rad = _introAngle * Mathf.Deg2Rad;
        Vector3 offset = new Vector3(Mathf.Cos(rad) * _IntroRadius, _IntroHeight, Mathf.Sin(rad) * _IntroRadius);

        transform.position = center + offset;
        transform.rotation = Quaternion.LookRotation((center - transform.position).normalized, Vector3.up);

        if (_introTimer >= _IntroDuration)
        {
            StartBlend();
        }
    }

    private void StartBlend()
    {
        _state = CameraState.Blending;
        _blendTimer = 0f;
        _blendStartPos = transform.position;
        _blendStartRot = transform.rotation;
    }

    private void UpdateBlend()
    {
        _blendTimer += Time.deltaTime;
        float t = _BlendDuration > 0f ? Mathf.Clamp01(_blendTimer / _BlendDuration) : 1f;
        float eased = _BlendCurve.Evaluate(t);

        (Vector3 followPos, Quaternion followRot) = CalculateFollowPose();

        transform.position = Vector3.Lerp(_blendStartPos, followPos, eased);
        transform.rotation = Quaternion.Slerp(_blendStartRot, followRot, eased);

        if (t >= 1f)
        {
            _state = CameraState.Follow;
            SetPlayerControlEnabled(true);
        }
    }

    private void UpdateFollow()
    {
        _currentYaw = Mathf.SmoothDampAngle(_currentYaw, _targetYaw, ref _yawVelocity, _AngleSmoothTime);
        _currentPitch = Mathf.SmoothDampAngle(_currentPitch, _targetPitch, ref _pitchVelocity, _AngleSmoothTime);

        (Vector3 targetPosition, Quaternion targetRotation) = CalculateFollowPose();

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref _currentVelocity, _SmoothTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _RotationSmoothSpeed * Time.deltaTime);
    }

    private (Vector3 position, Quaternion rotation) CalculateFollowPose()
    {
        Vector3 targetLookPos = _Target.position + _LookAtOffset;
        Quaternion targetRotation = Quaternion.Euler(_currentPitch, _currentYaw, 0f);
        Vector3 targetPosition = targetLookPos - (targetRotation * Vector3.forward * _Distance);
        return (targetPosition, targetRotation);
    }
}