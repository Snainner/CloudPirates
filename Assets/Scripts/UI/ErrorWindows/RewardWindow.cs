using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RewardWindow : MonoBehaviour
{
    [SerializeField]
    RectTransform _scorePanel;
    [SerializeField]
    TextMeshProUGUI _scoreText;
    [SerializeField]
    TextMeshProUGUI _bonusText;
    [SerializeField]
    TextMeshProUGUI _rewardText;
    [SerializeField]
    Button _closeButton;

    private void OnEnable()
    {
        _closeButton.onClick.AddListener(OnClose);
    }

    private void OnDisable()
    {
        _closeButton.onClick.RemoveAllListeners();
    }

    void OnClose()
    {
        _scorePanel.gameObject.SetActive(false);
       // gameObject.SetActive(false);
        GameManager.Instance.ReleasePause();
    }
    public void Init(int score, string reward, float bonus)
    {
        _scoreText.text = "Windows Clicked: " + score;
        _bonusText.text = "Bonus Percentage: " + bonus.ToString("F1")+ "%";
        _scoreText.text = "Reward: " + reward;
    }
    //public void SetModText(string  bonus) => _bonusText.text = bonus;
    //public void SetScoreText(string scoreText) => _scoreText.text = scoreText;

}
