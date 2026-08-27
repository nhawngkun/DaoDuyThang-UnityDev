using UnityEngine;
using DG.Tweening;
using System;

public enum GemType
{
    Normal,
    Rare
}

public class GemItem : MonoBehaviour, IPoolable
{
    public GemType _GemType = GemType.Normal;
    public int _ScoreValue = 1;

    [SerializeField] private Collider _collider;
    [SerializeField] private Renderer _renderer;
    [SerializeField] private ParticleSystem _sparkleEffect;

    private Vector3 _originalScale = Vector3.one;
    private bool _isBeingCollected = false;

    public bool IsBeingCollected => _isBeingCollected;

    private void Awake()
    {
        if (_collider == null) _collider = GetComponent<Collider>();
        if (_renderer == null) _renderer = GetComponentInChildren<Renderer>();
        if (_sparkleEffect == null) _sparkleEffect = GetComponentInChildren<ParticleSystem>();
        _originalScale = transform.localScale;
    }

    public void SetupGem(GemType type, int scoreValue, Color color)
    {
        _GemType = type;
        _ScoreValue = scoreValue;

        if (_renderer != null && _renderer.material != null)
        {
            _renderer.material.color = color;
        }
    }

    public void OnSpawn()
    {
        _isBeingCollected = false;
        transform.localScale = _originalScale;

        if (_collider != null) _collider.enabled = true;
        if (_sparkleEffect != null) _sparkleEffect.Play();
    }

    public void OnDespawn()
    {
        _isBeingCollected = false;
        DOTween.Kill(transform);

        if (_collider != null) _collider.enabled = false;
        if (_sparkleEffect != null) _sparkleEffect.Stop();
    }

    public void Collect(RectTransform uiTargetIcon, Camera canvasCam, Action onCompleteCallback)
    {
        if (_isBeingCollected) return;
        _isBeingCollected = true;

        if (_collider != null) _collider.enabled = false;
        if (_sparkleEffect != null) _sparkleEffect.Stop();

        Camera mainCam = Camera.main != null ? Camera.main : Camera.current;

        Vector3 targetWorldPos = transform.position + Vector3.up * 2f;
        if (uiTargetIcon != null && mainCam != null)
        {
            Vector3 screenPoint = RectTransformUtility.WorldToScreenPoint(canvasCam, uiTargetIcon.position);
            screenPoint.z = mainCam.nearClipPlane + 1.5f;
            targetWorldPos = mainCam.ScreenToWorldPoint(screenPoint);
        }

        Sequence flySeq = DOTween.Sequence();
        flySeq.Append(transform.DOMove(transform.position + Vector3.up * 1.2f, 0.2f).SetEase(Ease.OutQuad));
        flySeq.Append(transform.DOMove(targetWorldPos, 0.45f).SetEase(Ease.InCubic));
        flySeq.Join(transform.DOScale(Vector3.zero, 0.45f).SetEase(Ease.InBack));
        flySeq.OnComplete(() =>
        {
            onCompleteCallback?.Invoke();
            if (ObjectPoolManager.Instance != null)
            {
                ObjectPoolManager.Instance.Despawn(gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
        });
        flySeq.Play();
    }
}
