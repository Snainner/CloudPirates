using NaughtyAttributes;
using System;
using System.Collections;
using UnityEngine;

public enum GameState
{ Playing, Paused}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public PlayerManager Player { get; private set; }
   //public AdvancedPlaneController PlaneController { get; private set; }
    public ScoreManager ScoreManager{ get; private set; }

    EnemyManager _enemy;

    public GameState State { get; private set; } = GameState.Playing;

    public event Action<bool> PauseChanged;
    public bool IsPaused => State == GameState.Paused;
    int _pauseRequests;


    float _waveTimer = 3f;
    int _playerLevel = 0;

    private void OnEnable()
    {
        EventManager.AddListener<LevelUpEvent>(OnLevelUpEvent);
        PauseChanged += OnPauseChanged;
    }

    private void OnDisable()
    {
        EventManager.RemoveListener<LevelUpEvent>(OnLevelUpEvent);
        PauseChanged -= OnPauseChanged;
    }

    private void Awake()
    {
        
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(Instance);
            return;
        }

        Player = GameObject.FindWithTag("Player").GetComponent<PlayerManager>();
        if (Player == null)
            Debug.Log("<color=red><b>[GameManager]</b> Unable to find player by tag</color>");
        //PlaneController = Player.Plane;

        ScoreManager = GetComponent<ScoreManager>();
        if(ScoreManager == null)
        {
            Debug.Log("GameManager: Score manager not found on manager component");
        }

        _enemy = GetComponent<EnemyManager>();
    }
    public void RequestPause()
    {
        if (++_pauseRequests == 1)
            SetGameState(GameState.Paused);
    }
    public void ReleasePause()
    {
        if (_pauseRequests > 0 && --_pauseRequests == 0)
            SetGameState(GameState.Playing);
    }
    void SetGameState(GameState s)
    {
        State = s;
        PauseChanged?.Invoke(IsPaused);
    }
    [Button]
    void TogglePause()
    {
        if (State == GameState.Playing)
            RequestPause();
        else
            ReleasePause();

        //if (Time.timeScale > 0 || !IsPaused)
        //{
        //    Time.timeScale = 0;
        //    IsPaused = true;
        //}
        //else
        //{
        //    Time.timeScale = 1;
        //    IsPaused = false;
        //}
    }
    void OnPauseChanged(bool paused)
    {
        ChangeCursorState(paused);
    }
    void OnLevelUpEvent(LevelUpEvent e)
    {
        _playerLevel = e.Level;
        ActivateEnemyWave();
    }
    public void StartEnemyTimer()
    {
        StartCoroutine(ActivateEnemyTimer());   

    }
    
    async void ActivateEnemyWave()
    {
        await Awaitable.WaitForSecondsAsync(_waveTimer);
        await _enemy.SpawnWave(_playerLevel -1);

    }
    public IEnumerator ActivateEnemyTimer()
    {
        yield return new WaitForSeconds(_waveTimer);
        _enemy.SpawnWave(_playerLevel -1);
    }
    void ChangeCursorState(bool enable)
    {
        if (enable)
        {
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;
            return;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
