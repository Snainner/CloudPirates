using TMPro;
using UnityEngine;

public class ScoreEffects : MonoBehaviour
{
    void ScorePresentEffect(TextMeshProUGUI scoreText)
    {
        Tweens.TextPop(scoreText.transform);
    }
}
