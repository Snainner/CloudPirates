using NaughtyAttributes;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField]
    GameObject _enemyPrefab;
    List<Enemy> _enemies;
    Vector2Int _enemyCountRange;
    [SerializeField]
    float _spawnDist = 20f;
    [SerializeField]    
    int _spawnPoints = 5;

    List<Vector3> _spawns = new List<Vector3>();

    EnemyPool _pool;
    int _playerLevel;
    void OnLevelUp(LevelUpEvent e) =>  _playerLevel = e.Level;  

    private void OnEnable()
    {
        EventManager.AddListener<LevelUpEvent>(OnLevelUp);
    }

    private void OnDisable()
    {
        EventManager.RemoveListener<LevelUpEvent>(OnLevelUp);
    }

    private void Awake()
    {
        _pool = CreatePool();
    }
    EnemyPool CreatePool()
    {
        if( _pool != null )
        {
            Debug.Log("EnemyManager: Pool already exists");
            return _pool;
        }
        var pool = new EnemyPool();
        pool.InitPool(_enemyPrefab);
        
        return pool;
    }

    public void SpawnWave()
    {
        for (int i = 0; i < _spawnPoints; i++)
        {
            var spawn = GetSpawnLocation();
            _pool.SpawnEnemy(spawn, Quaternion.identity);
        }
    }
    [Button]
    public void Spawn()
    {
        var spawn = GetSpawnLocation();
        _pool.SpawnEnemy(spawn, Quaternion.identity);
        //Instantiate(_enemyPrefab,spawn, Quaternion.identity);
    }

    [Button]
    void ShowSpawnPoint()
    {
        _spawns.Clear();
        for (int i = 0; i < _spawnPoints; i++)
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

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        if (_spawns.Count <= 0)
            return;

        foreach(var s in _spawns )
        {
            Gizmos.DrawSphere(s, .4f);
        }
    }
}
