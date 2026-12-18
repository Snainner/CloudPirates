using NaughtyAttributes;
using System.Threading.Tasks;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    [SerializeField]
    UpgradeUI _upgradeUI;
    [SerializeField]
    public GameObject CreditCanvas;
    [SerializeField]
    ErrorSpawner _errorSpawner;
    [SerializeField]
    GameObject _scorePanel;
    [SerializeField]
    RewardWindow _rewardItem;
    UpgradeManager _playerUpgradeManger;
    public bool IsUpgradeUIActive { get {return _upgradeUI.IsActive; } }

    private void OnEnable()
    {
        EventManager.AddListener<ErrorWindowEvent>(OnErrorEvent);
    }
    private void OnDisable()
    {
        EventManager.RemoveListener<ErrorWindowEvent>(OnErrorEvent);
    }
    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);

        }
        if (Instance != this)
        {
            Destroy(Instance);
            return;
        }

        _playerUpgradeManger = GameManager.Instance.Player.Upgrader;
    }

    [Button]
    void TestErrorEvent()
    {
        EventManager.Broadcast(Events.ErrorWindowEvent);
    }
    async void OnErrorEvent(ErrorWindowEvent e)
    {
        TriggerErrorEvent();
    }
    async void TriggerErrorEvent()
    {
        GameManager.Instance.RequestPause();
        await _errorSpawner.SpawnEvent();

        int score = _errorSpawner.Score;
        if (score == 0)
            score = 1;

        float bonus = 5 + ((score - 1) / 19) * 25;
        string reward = GetReward(bonus);

        _scorePanel.SetActive(true);
        _rewardItem.Init(_errorSpawner.Score, reward, bonus);
    }
    string GetReward(float bonus)
    {
        var availableRewards = _playerUpgradeManger.PickRandomUpgrades();

        _playerUpgradeManger.AddBonusToUpgrade(0, bonus);
        _playerUpgradeManger.ApplyUpgrade(0);
        return availableRewards[0];
    }
    //Activate error spawner
    //Puase game when its activated but not pause the sspawner
    //After errorss open reward window with score and random reward
    //When it gets closed resume game




}
