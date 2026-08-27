using UnityEngine;
using UnityEngine.UI;

public class UIwin : UICanvas
{
    [Header("UI Controls")]
    [SerializeField] private Button _homeButton;
    [SerializeField] private Button _playAgainButton;

    protected override void Awake()
    {
        base.Awake();
        SetupButtons();
    }

    public override void Open()
    {
        base.Open();
        SetupButtons();
    }

    private void SetupButtons()
    {
        if (_homeButton != null)
        {
            _homeButton.onClick.RemoveAllListeners();
            _homeButton.onClick.AddListener(OnHomeClicked);
        }

        if (_playAgainButton != null)
        {
            _playAgainButton.onClick.RemoveAllListeners();
            _playAgainButton.onClick.AddListener(OnPlayAgainClicked);
        }
    }

    private void OnHomeClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ReturnToHome();
        }
    }

    private void OnPlayAgainClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame();
        }
    }
}
