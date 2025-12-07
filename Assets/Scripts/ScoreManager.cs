using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
  int score=0;
  public TextMeshProUGUI scoreText;
    
    public void AddScore(int amount = 1)
    {
        score+=amount;
        scoreText.text=score.ToString();
    }

    public void ResetScore()
    {
        score=0;
        scoreText.text="0";
    }
}
