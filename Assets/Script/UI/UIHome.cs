using UnityEngine;
using UnityEngine.UI;

public class UIHome : UICanvas
{
    [SerializeField] private Button _playButton;

    protected override void Awake()
    {
        base.Awake();
        if (_playButton == null)
            _playButton = GetComponentInChildren<Button>();

        if (_playButton != null)
        {
            _playButton.onClick.RemoveAllListeners();
            _playButton.onClick.AddListener(OnPlayClicked);
        }
    }

    public override void Open()
    {
        base.Open();
        if (_playButton != null)
        {
            _playButton.onClick.RemoveAllListeners();
            _playButton.onClick.AddListener(OnPlayClicked);
        }
    }

    private void OnPlayClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame();
        }
    }
}
