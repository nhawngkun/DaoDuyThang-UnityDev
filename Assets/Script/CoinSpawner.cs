using System.Collections.Generic;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public string _CoinPoolKey = "Coin";
    public int _CoinCount = 10;
    public List<Transform> _SpawnPoints = new List<Transform>();
    public bool _AvoidDuplicatePositions = true;
    public bool _SpawnOnStart = true;
    [Range(0f, 1f)] public float _RareGemChance = 0.25f;
    public Vector3 _PositionOffset = Vector3.zero;

    private readonly List<GameObject> _activeCoins = new List<GameObject>();

    private void Start()
    {
        if (_SpawnOnStart)
            SpawnCoins();
    }

    [ContextMenu("Spawn Coins")]
    public void SpawnCoins()
    {
        if (_SpawnPoints == null || _SpawnPoints.Count == 0)
        {
            Debug.LogWarning("[CoinSpawner] Chưa gán vị trí nào vào _SpawnPoints.");
            return;
        }

        if (ObjectPoolManager.Instance == null)
        {
            Debug.LogError("[CoinSpawner] Không tìm thấy ObjectPoolManager trong scene.");
            return;
        }

        if (_AvoidDuplicatePositions)
        {
            SpawnUniquePositions();
        }
        else
        {
            SpawnAllowDuplicatePositions();
        }
    }

    private void SpawnUniquePositions()
    {
        List<Transform> remaining = new List<Transform>(_SpawnPoints);
        int spawnCount = Mathf.Min(_CoinCount, remaining.Count);

        if (_CoinCount > remaining.Count)
        {
            Debug.LogWarning($"[CoinSpawner] _CoinCount ({_CoinCount}) > số điểm spawn ({remaining.Count}) " +
                              $"trong khi _AvoidDuplicatePositions đang bật -> chỉ spawn được {remaining.Count} coin.");
        }

        for (int i = 0; i < spawnCount; i++)
        {
            int index = Random.Range(0, remaining.Count);
            Transform point = remaining[index];
            remaining.RemoveAt(index);

            TrySpawnAt(point);
        }
    }

    private void SpawnAllowDuplicatePositions()
    {
        for (int i = 0; i < _CoinCount; i++)
        {
            Transform point = _SpawnPoints[Random.Range(0, _SpawnPoints.Count)];
            TrySpawnAt(point);
        }
    }

    private void TrySpawnAt(Transform point)
    {
        if (point == null) return;

        Vector3 spawnPos = point.position + _PositionOffset;
        GemType gemType = Random.value < _RareGemChance ? GemType.Rare : GemType.Normal;
        GemItem gem = GemFactory.CreateGem(gemType, spawnPos, point.rotation, _CoinPoolKey);

        if (gem != null)
            _activeCoins.Add(gem.gameObject);
    }

    [ContextMenu("Despawn All Coins")]
    public void DespawnAllCoins()
    {
        if (ObjectPoolManager.Instance == null) return;

        foreach (GameObject coin in _activeCoins)
        {
            if (coin != null)
                ObjectPoolManager.Instance.Despawn(coin);
        }

        _activeCoins.Clear();
    }

    public void RespawnCoins()
    {
        DespawnAllCoins();
        SpawnCoins();
    }

    private void OnDrawGizmosSelected()
    {
        if (_SpawnPoints == null) return;

        Gizmos.color = Color.yellow;
        foreach (Transform point in _SpawnPoints)
        {
            if (point == null) continue;
            Gizmos.DrawWireSphere(point.position + _PositionOffset, 0.3f);
        }
    }
}
