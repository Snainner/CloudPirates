using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RewardWindow : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI _modifierText;
    [SerializeField]
    TextMeshProUGUI _scoreText;
    [SerializeField]
    Button _closeButton;

    private void OnEnable()
    {
        _closeButton.onClick.AddListener(() => gameObject.SetActive(false));
    }

    private void OnDisable()
    {
        _closeButton.onClick.RemoveAllListeners();
    }

    public void SetModText(string  modifierText) => _modifierText.text = modifierText;
    public void SetScoreText(string scoreText) => _scoreText.text = scoreText;

}
