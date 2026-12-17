using NaughtyAttributes;
using System.Threading.Tasks;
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
    private void Awake()
    {
        _player = GameObject.FindWithTag("Player");
        _playPanel.SetActive(false);

        _rect = gameObject.GetComponent<RectTransform>();
    }
    private void OnEnable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        

        _playButton.onClick.AddListener(PlayBtn);
        _creditsButton.onClick.AddListener(CreditBtn);
        _player.gameObject.SetActive(false);
    }
    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.Locked;

        Cursor.visible = false;
        _playButton.onClick.RemoveListener(PlayBtn);
        _creditsButton.onClick.RemoveListener(CreditBtn);
        _player.gameObject.SetActive(true);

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
    async Task ErrorIntro()
    {
        await _errorSpawner.SpawnWindowsAsync(1f, 20f, _rect, true);
        _playPanel.SetActive(true);
    }
}
