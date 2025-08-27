using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public Button scoreButton;
    public Button scoreAndPassButton;
    public TextMeshProUGUI totalScoreText;
    public TextMeshProUGUI turnScoreText;
    public DiceManager diceManager;
    public int totalScore = 0;
    public int turnScore = 0;

    void Start()
    {
        scoreButton.onClick.AddListener(Score);
        scoreAndPassButton.onClick.AddListener(ScoreAndPass);
        UpdateUI();
    }

    public void DisableButtons()
    {
        scoreButton.interactable = false;
        scoreAndPassButton.interactable = false;
    }

    public void EnableButtons()
    {
        scoreButton.interactable = true;
        scoreAndPassButton.interactable = true;
    }

    // Roll all dice (except selected ones)
    public void Roll()
    {
        if (diceManager == null)
        {
            Debug.LogError("DiceManager reference not set!");
            return;
        }
        diceManager.RollDice();
        if (diceManager.IsBurst())
        {
            GameManager.Instance.NextPlayer();
        }
    }

    public void ScoreAndPass()
    {
        turnScore += diceManager.ScoreDice();
        diceManager.ResetDice();
        BankPoints();
        UpdateUI();
        GameManager.Instance.NextPlayer();
    }

    // Select dice to keep by their indices (0-5)
    public void Score()
    {
        turnScore += diceManager.ScoreDice();
        diceManager.ReRollIfAllSelected();
        if (diceManager.IsBurst())
        {
            turnScore = 0;
            GameManager.Instance.NextPlayer();
        }
        UpdateUI();
    }

    // Bank the current turn score
    public void BankPoints()
    {
        totalScore += turnScore;
        turnScore = 0;
    }

    private void UpdateUI()
    {
        totalScoreText.text = totalScore.ToString();
        turnScoreText.text = turnScore.ToString();
    }
} 