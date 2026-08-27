using System;
using UnityEngine;

public enum GameState
{
    Home,
    Playing,
    Win,
    Lose
}

public class GameManager : Singleton<GameManager>
{
    private const string SAVE_SCORE_KEY = "TOTAL_GEM_SCORE";

    public int _TargetGemCount = 10;
    public float _TimeLimit = 30f;
    public GameObject _ConfettiVfxPrefab;

    public GameState State { get; private set; } = GameState.Home;
    public int CurrentSessionGems { get; private set; } = 0;
    public float RemainingTime { get; private set; } = 30f;
    public int TotalSavedScore { get; private set; } = 0;

    public event Action<int, int> OnGemCountChanged;
    public event Action<float> OnTimerChanged;
    public event Action<GameState> OnGameStateChanged;

    private PlayerController _playerController;
    private CameraFollow _cameraFollow;
    private CoinSpawner _coinSpawner;

    public override void Awake()
    {
        base.Awake();
        TotalSavedScore = PlayerPrefs.GetInt(SAVE_SCORE_KEY, 0);

        if (_ConfettiVfxPrefab == null)
        {
            _ConfettiVfxPrefab = Resources.Load<GameObject>("ConfettiBlastRainbow");
        }
    }

    private void Start()
    {
        FindReferences();
        ReturnToHome();
    }

    private void FindReferences()
    {
        if (_playerController == null) _playerController = FindFirstObjectByType<PlayerController>();
        if (_cameraFollow == null) _cameraFollow = FindFirstObjectByType<CameraFollow>();
        if (_coinSpawner == null) _coinSpawner = FindFirstObjectByType<CoinSpawner>();
    }

    private void Update()
    {
        if (State == GameState.Playing)
        {
            if (_cameraFollow != null && _cameraFollow.IsIntroRunning)
                return;

            RemainingTime -= Time.deltaTime;
            if (RemainingTime < 0f) RemainingTime = 0f;

            OnTimerChanged?.Invoke(RemainingTime);

            if (RemainingTime <= 0f && CurrentSessionGems < _TargetGemCount)
            {
                LoseGame();
            }
        }
    }

    public void StartGame()
    {
        FindReferences();
        State = GameState.Playing;
        CurrentSessionGems = 0;
        RemainingTime = _TimeLimit;

        OnGemCountChanged?.Invoke(CurrentSessionGems, _TargetGemCount);
        OnTimerChanged?.Invoke(RemainingTime);
        OnGameStateChanged?.Invoke(GameState.Playing);

        if (_playerController != null)
        {
            _playerController.ResetToInitialPosition();
            _playerController.enabled = false;
        }

        if (_coinSpawner != null)
        {
            _coinSpawner.RespawnCoins();
        }

        if (_cameraFollow != null)
        {
            _cameraFollow.enabled = true;
            _cameraFollow.StartIntro();
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.EnableHome(false);
            UIManager.Instance.EnableWin(false);
            UIManager.Instance.EnableLoss(false);
            UIManager.Instance.EnableGameplay(true);
        }
    }

    public void AddGemScore(int amount)
    {
        if (State != GameState.Playing) return;

        CurrentSessionGems += amount;
        TotalSavedScore += amount;

        PlayerPrefs.SetInt(SAVE_SCORE_KEY, TotalSavedScore);
        PlayerPrefs.Save();

        OnGemCountChanged?.Invoke(CurrentSessionGems, _TargetGemCount);

        if (CurrentSessionGems >= _TargetGemCount)
        {
            WinGame();
        }
    }

    public void WinGame()
    {
        if (State == GameState.Win) return;
        State = GameState.Win;
        OnGameStateChanged?.Invoke(GameState.Win);

        if (_playerController != null)
        {
            _playerController.enabled = false;
        }

        SpawnConfettiVfx();

        if (UIManager.Instance != null)
        {
            UIManager.Instance.EnableGameplay(false);
            UIManager.Instance.EnableWin(true);
        }
    }

    public void LoseGame()
    {
        if (State == GameState.Lose) return;
        State = GameState.Lose;
        OnGameStateChanged?.Invoke(GameState.Lose);

        if (_playerController != null)
        {
            _playerController.enabled = false;
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.EnableGameplay(false);
            UIManager.Instance.EnableLoss(true);
        }
    }

    public void ReturnToHome()
    {
        FindReferences();
        State = GameState.Home;
        OnGameStateChanged?.Invoke(GameState.Home);

        if (_playerController != null)
        {
            _playerController.enabled = false;
        }

        if (_coinSpawner != null)
        {
            _coinSpawner.DespawnAllCoins();
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.EnableWin(false);
            UIManager.Instance.EnableLoss(false);
            UIManager.Instance.EnableGameplay(false);
            UIManager.Instance.EnableHome(true);
        }
    }

    public void RestartGame()
    {
        StartGame();
    }

    private void SpawnConfettiVfx()
    {
        GameObject prefab = _ConfettiVfxPrefab;
        if (prefab == null)
        {
            prefab = Resources.Load<GameObject>("Prefab/ConfettiBlastRainbow");
        }

        if (prefab != null)
        {
            Vector3 spawnPos = _playerController != null ? _playerController.transform.position + Vector3.up * 1.5f : Vector3.zero;
            GameObject vfx = Instantiate(prefab, spawnPos, Quaternion.identity);
            Destroy(vfx, 5f);
        }
    }
}
