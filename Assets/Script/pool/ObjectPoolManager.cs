using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolManager : Singleton<ObjectPoolManager>
{
    [System.Serializable]
    public class PoolData
    {
        
        public string Key;

        public GameObject Prefab;

       
        public int PrewarmCount = 5;

        
        public bool CanGrow = true;
    }

    
    [SerializeField] private List<PoolData> _Pools = new List<PoolData>();

    private readonly Dictionary<string, PoolData> _dataByKey = new Dictionary<string, PoolData>();
    private readonly Dictionary<string, Queue<GameObject>> _availableByKey = new Dictionary<string, Queue<GameObject>>();
    private readonly Dictionary<string, Transform> _containerByKey = new Dictionary<string, Transform>();

    public override void Awake()
    {
        base.Awake();

        if (Instance != this) return;

        BuildAllPools();
    }

    private void BuildAllPools()
    {
        foreach (PoolData data in _Pools)
        {
            if (data.Prefab == null)
            {
                Debug.LogWarning("[ObjectPoolManager] Có 1 entry trong _Pools chưa gán Prefab, đã bỏ qua.");
                continue;
            }

            string key = GetKey(data);
            if (_dataByKey.ContainsKey(key))
            {
                Debug.LogWarning($"[ObjectPoolManager] Key '{key}' bị trùng (prefab '{data.Prefab.name}'), đã bỏ qua entry này.");
                continue;
            }

            _dataByKey[key] = data;
            _availableByKey[key] = new Queue<GameObject>();
            _containerByKey[key] = CreateContainer(key);

            for (int i = 0; i < data.PrewarmCount; i++)
            {
                GameObject obj = CreateNewInstance(key, data);
                ReturnToPool(key, obj);
            }
        }
    }

    private Transform CreateContainer(string key)
    {
        GameObject containerGO = new GameObject($"Pool_{key}");
        containerGO.transform.SetParent(transform);
        return containerGO.transform;
    }

    private string GetKey(PoolData data)
    {
        return string.IsNullOrEmpty(data.Key) ? data.Prefab.name : data.Key;
    }

    private GameObject CreateNewInstance(string key, PoolData data)
    {
        GameObject obj = Instantiate(data.Prefab, _containerByKey[key]);
        obj.name = data.Prefab.name;

        PooledObject tag = obj.GetComponent<PooledObject>();
        if (tag == null) tag = obj.AddComponent<PooledObject>();
        tag.PoolKey = key;

        obj.SetActive(false);
        return obj;
    }

    public GameObject Spawn(string key, Vector3 position, Quaternion rotation, Transform parent = null)
    {
        if (!_dataByKey.TryGetValue(key, out PoolData data))
        {
            Debug.LogError($"[ObjectPoolManager] Không tìm thấy Pool với key '{key}'. Kiểm tra lại danh sách _Pools trong Inspector.");
            return null;
        }

        Queue<GameObject> queue = _availableByKey[key];
        GameObject obj = queue.Count > 0 ? queue.Dequeue() : null;

        if (obj == null)
        {
            if (!data.CanGrow)
            {
                Debug.LogWarning($"[ObjectPoolManager] Pool '{key}' đã hết và CanGrow = false.");
                return null;
            }
            obj = CreateNewInstance(key, data);
        }

        Transform t = obj.transform;
        t.SetParent(parent, false);
        t.SetPositionAndRotation(position, rotation);

        obj.SetActive(true);

        foreach (IPoolable poolable in obj.GetComponents<IPoolable>())
            poolable.OnSpawn();

        return obj;
    }

    public T Spawn<T>(string key, Vector3 position, Quaternion rotation, Transform parent = null) where T : Component
    {
        GameObject obj = Spawn(key, position, rotation, parent);
        return obj != null ? obj.GetComponent<T>() : null;
    }

    public void Despawn(GameObject obj)
    {
        if (obj == null) return;

        PooledObject tag = obj.GetComponent<PooledObject>();
        if (tag == null || string.IsNullOrEmpty(tag.PoolKey) || !_availableByKey.ContainsKey(tag.PoolKey))
        {
            Debug.LogWarning($"[ObjectPoolManager] '{obj.name}' không thuộc pool nào đã đăng ký, sẽ Destroy thay vì trả về pool.");
            Destroy(obj);
            return;
        }

        if (!obj.activeSelf)
        {
            return;
        }

        foreach (IPoolable poolable in obj.GetComponents<IPoolable>())
            poolable.OnDespawn();

        ReturnToPool(tag.PoolKey, obj);
    }

    public void Despawn(GameObject obj, float delay)
    {
        if (obj == null) return;
        StartCoroutine(DespawnAfterDelay(obj, delay));
    }

    private IEnumerator DespawnAfterDelay(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        Despawn(obj);
    }

    private void ReturnToPool(string key, GameObject obj)
    {
        obj.SetActive(false);
        obj.transform.SetParent(_containerByKey[key], false);
        _availableByKey[key].Enqueue(obj);
    }

    public void ClearPool(string key)
    {
        if (!_availableByKey.TryGetValue(key, out Queue<GameObject> queue)) return;

        while (queue.Count > 0)
        {
            GameObject obj = queue.Dequeue();
            if (obj != null) Destroy(obj);
        }
    }

    public bool HasPool(string key) => _dataByKey.ContainsKey(key);
}