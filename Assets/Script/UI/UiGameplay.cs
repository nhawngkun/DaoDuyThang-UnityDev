using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UiGameplay : UICanvas
{
    [Header("UI Controls")]
    public VariableJoystick_SilkyWoods _Joystick;
    public Button _AttackButton;
    public Button _JumpButton;
    public Button _ResetButton;
    public Button _HomeButton;

    [Header("Displays")]
    public Text _GemCountText;
    public TextMeshProUGUI _GemCountTmpText;
    public Text _TimerText;
    public TextMeshProUGUI _TimerTmpText;
    public RectTransform _GemIcon;

    protected override void Awake()
    {
        base.Awake();
        SetupButtons();
    }

    private void OnEnable()
    {
        SetupButtons();
        RegisterEvents();
    }

    private void OnDisable()
    {
        UnregisterEvents();
    }

    public override void Open()
    {
        base.Open();
        SetupButtons();
        RegisterEvents();

        if (GameManager.Instance != null)
        {
            UpdateGemCount(GameManager.Instance.CurrentSessionGems, GameManager.Instance._TargetGemCount);
            UpdateTimer(GameManager.Instance.RemainingTime);
        }
    }

    private void SetupButtons()
    {
        if (_AttackButton != null)
        {
            _AttackButton.onClick.RemoveAllListeners();
            _AttackButton.onClick.AddListener(OnAttackClicked);
        }

        if (_JumpButton != null)
        {
            _JumpButton.onClick.RemoveAllListeners();
            _JumpButton.onClick.AddListener(OnJumpClicked);
        }

        if (_ResetButton != null)
        {
            _ResetButton.onClick.RemoveAllListeners();
            _ResetButton.onClick.AddListener(OnResetClicked);
        }

        if (_HomeButton != null)
        {
            _HomeButton.onClick.RemoveAllListeners();
            _HomeButton.onClick.AddListener(OnHomeClicked);
        }
    }

    private void RegisterEvents()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGemCountChanged -= UpdateGemCount;
            GameManager.Instance.OnGemCountChanged += UpdateGemCount;

            GameManager.Instance.OnTimerChanged -= UpdateTimer;
            GameManager.Instance.OnTimerChanged += UpdateTimer;
        }
    }

    private void UnregisterEvents()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGemCountChanged -= UpdateGemCount;
            GameManager.Instance.OnTimerChanged -= UpdateTimer;
        }
    }

    private void OnAttackClicked()
    {
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            player.TriggerAttack();
        }
    }

    private void OnJumpClicked()
    {
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            player.TriggerJump();
        }
    }

    private void OnResetClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartGame();
        }
    }

    private void OnHomeClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ReturnToHome();
        }
    }

    public void UpdateGemCount(int current, int target)
    {
        string textStr = $"{current} / {target}";
        if (_GemCountText != null) _GemCountText.text = textStr;
        if (_GemCountTmpText != null) _GemCountTmpText.text = textStr;
    }

    public void UpdateTimer(float remainingTime)
    {
        string timeStr = $"{remainingTime:F1}s";
        if (_TimerText != null) _TimerText.text = timeStr;
        if (_TimerTmpText != null) _TimerTmpText.text = timeStr;
    }
}
