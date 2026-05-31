using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Game Data")]
    public int money = 0;
    public int bestScore;
    public TextMeshProUGUI bestScoreText;
    public TextMeshProUGUI gameOverBestScoreText;
    public TextMeshProUGUI gameOverMoneyText;

    void Start()
    {
        bestScore = PlayerPrefs.GetInt("BestScore", 0);
        UpdateBestScoreUI();
    }

    private void Awake()
    {
        instance = this;
    }

    public void AddMoney(int amount)
    {
        money += amount;

        if (money > bestScore)
        {
            bestScore = money;

            PlayerPrefs.SetInt(
                "BestScore",
                bestScore
            );

            PlayerPrefs.Save();
        }

        UpdateBestScoreUI();
    }

    public void CheckBestScore()
    {
        if (money > bestScore)
        {
            bestScore = money;

            PlayerPrefs.SetInt(
                "BestScore",
                bestScore
            );

            PlayerPrefs.Save();

            Debug.Log(
                "BEST SCORE BARU : "
                + bestScore
            );
        }
        UpdateBestScoreUI();

    }

    public void UpdateBestScoreUI()
    {
        if (bestScoreText != null)
        {
            bestScoreText.text =
                "Best : " + bestScore;
        }
    }

    public void ShowGameOverScore()
    {
        if (gameOverMoneyText != null)
        {
            gameOverMoneyText.text =
                "Money : " + money;
        }

        if (gameOverBestScoreText != null)
        {
            gameOverBestScoreText.text =
                "Best Score : " + bestScore;
        }
    }
}
