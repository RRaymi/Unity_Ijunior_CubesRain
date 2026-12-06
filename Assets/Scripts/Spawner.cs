using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject _prefab;
    [SerializeField] private float _spawnPause;
    [SerializeField] private int _poolCapacity = 10;
    [SerializeField] private int _maxPoolSize = 20;

    private IObjectPool<GameObject> _pool;
    private Bounds _bounds;

    private void Awake()
    {
        _bounds = gameObject.GetComponent<BoxCollider>().bounds;

        _pool = new ObjectPool<GameObject>(
            createFunc: () => Instantiate(_prefab),
            actionOnGet: (obj) => obj.SetActive(true),
            actionOnRelease: (obj) => obj.SetActive(false),
            actionOnDestroy: (obj) => Destroy(obj),
            false,
            _poolCapacity,
            _maxPoolSize
        );
    }

    private void Start()
    {
        StartCoroutine(SpawnCoroutine());
    }

    private IEnumerator SpawnCoroutine()
    {
        while (true)
        {
            Spawn(_pool.Get());
            yield return new WaitForSeconds(_spawnPause);
        }
    }

    private void Spawn(GameObject obj)
    {
        obj.transform.position = new Vector3(
            Random.Range(_bounds.min.x, _bounds.max.x),
            Random.Range(_bounds.min.y, _bounds.max.y),
            Random.Range(_bounds.min.z, _bounds.max.z)
            );

        if (obj.TryGetComponent(out Renderer renderer))
            renderer.material.color = Color.white;

        if (obj.TryGetComponent(out Rigidbody rb))
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        obj.GetComponent<Hitable>().ObjectDied += Despawn;
    }

    private void Despawn(GameObject obj)
    {
        _pool.Release(obj);
        obj.GetComponent<Hitable>().ObjectDied -= Despawn;
    }
}
