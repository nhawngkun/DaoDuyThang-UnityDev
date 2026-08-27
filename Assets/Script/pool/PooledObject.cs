using UnityEngine;

[DisallowMultipleComponent]
public class PooledObject : MonoBehaviour
{
    public string PoolKey { get; internal set; }
}
