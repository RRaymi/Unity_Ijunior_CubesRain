using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Hitable : MonoBehaviour
{
    [SerializeField] private int _minLifetime = 2;
    [SerializeField] private int _maxLifetime = 5;

    private int _lifetime;
    private bool _isHit = false;
    public event UnityAction<GameObject> ObjectDied;

    public void OnHit()
    {
        if (_isHit) return;

        StartLifetime();
        ChangeColor();

        _isHit = true;
    }

    private void OnEnable()
    {
        int maxLifetime = _maxLifetime + 1;
        _lifetime = Random.Range(_minLifetime, maxLifetime);
    }

    private void StartLifetime()
    {
        StartCoroutine(DelayInvoke(_lifetime, ObjectDied));
    }

    private IEnumerator DelayInvoke(int seconds, UnityAction<GameObject> action)
    {
        yield return new WaitForSeconds(seconds);
        action?.Invoke(gameObject);
        _isHit = false;
    }
    
    private void ChangeColor()
    {
        if (gameObject.TryGetComponent(out Renderer renderer) && _isHit == false)
            renderer.material.color = Random.ColorHSV();
    }
}
