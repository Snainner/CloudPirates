using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    //[SerializeField]
    //GameObject _rootPanel;
    //[SerializeField]
    GameObject _player;
    RectTransform _rect;

    [SerializeField]
    ErrorSpawner _errorSpawner;
    [SerializeField]
    GameObject _playPanel;
    [SerializeField]
    Button _playButton;
    [SerializeField]
    GameObject _CreditsPanel;
    [SerializeField]
    Button _creditsButton;

    ErrorSpawner _spawner;
    private void OnEnable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;


        _playButton.onClick.AddListener(PlayBtn);
        _creditsButton.onClick.AddListener(CreditBtn);
        //_player.SetActive(false);
        PlayIntro();

    }
    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.Locked;

        Cursor.visible = false;
        _playButton.onClick.RemoveListener(PlayBtn);
        _creditsButton.onClick.RemoveListener(CreditBtn);
        //_player.SetActive(true);

    }

    private void Awake()
    {
        //_player = GameManager.Instance.Player.gameObject;
        _playPanel.SetActive(false);
        _spawner = GetComponent<ErrorSpawner>();
        _rect = gameObject.GetComponent<RectTransform>();
    }

    async void PlayIntro()
    {
        await TryStartIntro();
    }

    async Awaitable TryStartIntro()
    {
        await Awaitable.EndOfFrameAsync();
        if (_spawner != null)
        {
            await ErrorIntro();
            _playPanel.SetActive(true);
        }
        else
        {
            await Awaitable.WaitForSecondsAsync(.1f);
            await ErrorIntro();
            _playPanel.SetActive(true);
        }
    }
    void PlayBtn()
    {
        gameObject.SetActive(false);
        GameManager.Instance.StartEnemyTimer();

    }

    void CreditBtn()
    {
        gameObject.SetActive(false);
        _CreditsPanel.SetActive(true);

       
    }
    [Button]
    async Awaitable ErrorIntro()
    {
        await _errorSpawner.SpawnWindowsAsync(.3f, 5f, _rect, true);
        await Awaitable.WaitForSecondsAsync(.1f);
        _playPanel.SetActive(true);
    }
}
