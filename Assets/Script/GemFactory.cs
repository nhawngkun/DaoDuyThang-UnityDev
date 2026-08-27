using UnityEngine;

public static class GemFactory
{
    public const string GEM_POOL_KEY = "Coin";

    public static GemItem CreateGem(GemType type, Vector3 position, Quaternion rotation, string poolKey = GEM_POOL_KEY)
    {
        if (ObjectPoolManager.Instance == null)
        {
            Debug.LogError("[GemFactory] ObjectPoolManager.Instance bị NULL!");
            return null;
        }

        GameObject gemObj = ObjectPoolManager.Instance.Spawn(poolKey, position, rotation);
        if (gemObj == null)
        {
            Debug.LogWarning($"[GemFactory] Không thể spawn gem với key '{poolKey}' từ ObjectPoolManager.");
            return null;
        }

        GemItem gemItem = gemObj.GetComponent<GemItem>();
        if (gemItem == null)
        {
            gemItem = gemObj.AddComponent<GemItem>();
        }

        switch (type)
        {
            case GemType.Normal:
                gemItem.SetupGem(GemType.Normal, scoreValue: 1, color: new Color(1f, 0.84f, 0f));
                break;

            case GemType.Rare:
                gemItem.SetupGem(GemType.Rare, scoreValue: 2, color: new Color(0.6f, 0.2f, 1f));
                gemItem.transform.localScale = Vector3.one * 1.3f;
                break;
        }

        return gemItem;
    }
}
