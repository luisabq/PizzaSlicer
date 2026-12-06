using UnityEngine;
using TMPro;

public class MainMenuHighScoreUI : MonoBehaviour
{
    private const string HighScoreKey = "DeliveryHighScore";

    [SerializeField] private TextMeshProUGUI highScoreText;
   

    private void Start()
    {
        RefreshHighScore();
    }

    public void RefreshHighScore()
    {
        if (highScoreText == null) return;

        int savedHighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        highScoreText.text = "Best: " +savedHighScore;
    }

}