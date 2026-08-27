using UnityEngine;

public class CoinPool : MonoBehaviour, IPoolable
{
    [SerializeField] private Collider _collider;
    [SerializeField] private ParticleSystem _sparkleEffect;

    public void OnSpawn()
    {
        if (_collider != null) _collider.enabled = true;
        if (_sparkleEffect != null) _sparkleEffect.Play();
    }

    public void OnDespawn()
    {
        if (_collider != null) _collider.enabled = false;
        if (_sparkleEffect != null) _sparkleEffect.Stop();
    }
}
