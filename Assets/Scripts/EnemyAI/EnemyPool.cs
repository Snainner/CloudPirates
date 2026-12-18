using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class EnemyPool : MonoBehaviour
{

    GameObject _enemyPrefab;
    [SerializeField]
    int _defaultCapacity = 20;
    [SerializeField]
    int _maxCapacity = 50;
    ObjectPool<Enemy> _objPool;
    List<Enemy> _active;

    public List<Enemy> Active => _active; 

    public ObjectPool<Enemy> InitPool(GameObject prefab)
    {
        _enemyPrefab = prefab;
        _active = new List<Enemy>();
        if (_objPool != null)
        {
            Debug.Log("EnemyPool: pool already exists");
            return _objPool;
        }
        _objPool = new ObjectPool<Enemy>(InstantiateEnemy, OnGetEnemy, OnReleaseEnemy, OnDestroyEnemy, defaultCapacity: _defaultCapacity, maxSize: _maxCapacity);
        return _objPool;
    }
    void OnGetEnemy(Enemy e)
    {
        e.gameObject.SetActive(true);
        _active.Add(e);
    }

    void OnReleaseEnemy(Enemy e) 
    {
         e.gameObject.SetActive(false);
        _active.Remove(e);
    }
    void OnDestroyEnemy(Enemy e) => Destroy(e.gameObject);
    Enemy InstantiateEnemy()
    {
        GameObject go = Instantiate(_enemyPrefab);
        Enemy ai = go.GetComponent<Enemy>();
        ai.ReturnToPool = _objPool.Release;
        
        return ai;
    }

    public Enemy SpawnEnemy(Vector3 pos, Quaternion rot)
    {
        var e = _objPool.Get();
        _active.Add(e);
        e.transform.SetPositionAndRotation(pos, rot);
        e.ResetEnemy();
        return e;
    }
}
