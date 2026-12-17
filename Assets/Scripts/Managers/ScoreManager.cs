using Unity.VisualScripting;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField]
    float _xpNeededMultiplier = 1.1f;
    public int TotalScore => _currentXp;
    int _displayScore;
    public int RequiredXP => _totalRequiredScore;
    public int CurrentLevel { get; private set; }
    
    int _currentXp;
    int _totalRequiredScore;
    int _deltaRequiredScore;
    
    public const int BaseXp = 100;


    private void Awake()
    {
        CurrentLevel = 0;
        _totalRequiredScore = Mathf.CeilToInt(LevelMultiplier(BaseXp, _xpNeededMultiplier, CurrentLevel));
    }
    //public bool LevelUp => _score % 100 == 0 && _score != 0 ? true : false;
    //ScoreEvent _scoreEvent = new ScoreEvent();

    private void OnEnable()
    {
        EventManager.AddListener<CaptureEvent>(e => OnCapture());
        
    }
    private void OnDisable()
    {
        EventManager.RemoveListener<CaptureEvent>(e => OnCapture());
    }
    void OnCapture()
    {
        if(!UIManager.Instance.IsUpgradeUIActive)
        {
            _currentXp++;
            _displayScore++;
        }
        //_scorePerc = ((float)_score / (float)_maxScore) * 100;

        
        if (_displayScore == _totalRequiredScore)
            LevelUp();
        
        EventManager.Broadcast(new ScoreEvent { Score = _displayScore});

        //Debug.Log($"Score Added {_score}");
    }
    void LevelUp()
    {
        CurrentLevel++;
        _totalRequiredScore = Mathf.CeilToInt(LevelMultiplier(BaseXp, _xpNeededMultiplier, CurrentLevel));
        _displayScore = 0;
        _deltaRequiredScore = _totalRequiredScore - _currentXp;
        
        //Debug.Log($"ScoreManager: RequiredXP: {_requiredXp}");
        
        EventManager.Broadcast(new LevelUpEvent { Level = CurrentLevel, RequiredScore = _totalRequiredScore });
    }
    public static float LevelMultiplier(int baseXP, float xpIncrease, int currentLevel)
    {
        return baseXP * xpIncrease * (currentLevel + 1);
    }


}
