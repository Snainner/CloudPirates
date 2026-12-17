using UnityEngine;
using UnityEngine.Pool;

public class EnemyPool : MonoBehaviour
{

    GameObject _enemyPrefab;
    [SerializeField]
    int _defaultCapacity = 20;
    [SerializeField]
    int _maxCapacity = 50;
    ObjectPool<Enemy> _pool;
    
    public void InitPool(GameObject prefab)
    {
        _enemyPrefab = prefab;
        if (_pool != null)
        {
            Debug.Log("EnemyPool: pool already exists");
            return;
        }

        _pool = new ObjectPool<Enemy>(InstantiateEnemy, OnGetEnemy, OnReleaseEnemy, OnDestroyEnemy, defaultCapacity: _defaultCapacity, maxSize: _maxCapacity);
    }
    void OnGetEnemy(Enemy e) => e.gameObject.SetActive(true);
    void OnReleaseEnemy(Enemy e) => e.gameObject.SetActive(false);
    void OnDestroyEnemy(Enemy e) => Destroy(e.gameObject);
    Enemy InstantiateEnemy()
    {
        GameObject go = Instantiate(_enemyPrefab);
        Enemy ai = go.GetComponent<Enemy>();
        ai.ReturnToPool = _pool.Release;
        
        return ai;
    }

    public Enemy SpawnEnemy(Vector3 pos, Quaternion rot)
    {
        var e = _pool.Get();
        e.transform.SetPositionAndRotation(pos, rot);
        e.ResetEnemy();
        return e;
    }
}
