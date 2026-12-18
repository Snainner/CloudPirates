using NaughtyAttributes;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField]
    GameObject _enemyPrefab;
    //List<Enemy> _enemies;
    //Vector2Int _enemyCountRange;
    [SerializeField]
    float _spawnDist = 20f;
    [SerializeField]    
    int _baseWaveCount = 3;
    [SerializeField]
    float _waveIncrease = 1.1f;

    List<Vector3> _spawns = new List<Vector3>();

    EnemyPool _pool;
    
    private void Awake()
    {
    }
    private void OnEnable()
    {
        _pool = CreatePool();
        if (_pool != null)
            Debug.Log("pool aint null");
    }
    private  void FixedUpdate()
    {
        if (_pool == null || GameManager.Instance.IsPaused)
            return;
       
        var active = _pool.Active;
        for (int i = active.Count - 1; i >= 0; i--) //Iterating backwards to prevent issues with enemies dying mid for loop
        {
            active[i].EnemyFixedTick();
        }
    }
    EnemyPool CreatePool()
    {
        if( _pool != null )
        {
            Debug.Log("EnemyManager: Pool already exists");
            return _pool;
        }
        var pool = gameObject.AddComponent<EnemyPool>();
        pool.InitPool(_enemyPrefab);
        
        return pool;
    }

    public async Awaitable SpawnWave(int wave)
    {
        int count = WaveCalculator(wave);
        for (int i = 0; i < count; i++)
        {
            var spawn = GetSpawnLocation();
            _pool.SpawnEnemy(spawn, Quaternion.identity);
            await Awaitable.WaitForSecondsAsync(.2f);
        }
    }
    [Button]
    public void Spawn()
    {
        var spawn = GetSpawnLocation();
        _pool.SpawnEnemy(spawn, Quaternion.identity);
    }

    [Button]
    void ShowSpawnPoint()
    {
        _spawns.Clear();
        for (int i = 0; i < _baseWaveCount; i++)
        {
            _spawns.Add(GetSpawnLocation());
            Debug.Log($"EnemyManager: SpawnPos: {_spawns[i]}");
        }
    }
    Vector3 GetSpawnLocation()
    {

        Vector3 bottomRight = Camera.main.ViewportToWorldPoint(new Vector3(0, 1, -_spawnDist));
        Vector3 topLeft = Camera.main.ViewportToWorldPoint(new Vector3(1, 0, -_spawnDist));
        //Vector3 spawnPoint = RandomVectorPos(bottomRight, topLeft) + (_spawnDist * Vector3.back);
        Vector3 spawnPoint = RandomVectorPos(bottomRight, topLeft);
        return spawnPoint;
    }

    Vector3 RandomVectorPos(Vector3 minVector,  Vector3 maxVector)
    {
        Vector3 randomPos = new Vector3(
            Random.Range(minVector.x, maxVector.x),
            Random.Range(minVector.y, maxVector.y),
            Random.Range(minVector.z, maxVector.z));
        return randomPos;
    }

    int WaveCalculator(int wave)
    {
        //enemies = base count + (wave number − 1) × increase per wave;
        if (wave <= 1)
            return _baseWaveCount;

        return Mathf.CeilToInt(_baseWaveCount + (wave - 1) * _waveIncrease);
    }
    //private void OnDrawGizmos()
    //{
    //    Gizmos.color = Color.yellow;
    //    if (_spawns.Count <= 0)
    //        return;

    //    foreach(var s in _spawns )
    //    {
    //        Gizmos.DrawSphere(s, .4f);
    //    }
    //}
}
