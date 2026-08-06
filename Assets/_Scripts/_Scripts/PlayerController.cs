using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public Button scoreButton;
    public Button scoreAndPassButton;
    public TextMeshProUGUI totalScoreText;
    public TextMeshProUGUI turnScoreText;
    public TextMeshProUGUI selectedScoreText;
    public DiceManager diceManager;
    public int totalScore = 0;
    public int turnScore = 0;

    void Start()
    {
        scoreButton.onClick.AddListener(Score);
        scoreAndPassButton.onClick.AddListener(ScoreAndPass);
        UpdateUI();
        SetSelectedScore(0);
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
        StartCoroutine(DelayRoll());
    }

    IEnumerator DelayRoll()
    {
        yield return StartCoroutine(diceManager.RollDice());
        if (diceManager.IsBurst())
        {
            turnScore = 0;
            UIManager.Instance.ShowMessage("Burst");
            GameManager.Instance.NextPlayer();
            UpdateUI();
        }
    }

    public void ScoreAndPass()
    {
        int score = diceManager.ScoreDice();
        if (score == 0) return;
        turnScore += score;
        StartCoroutine(diceManager.DelayedReset());
        BankPoints();
        UpdateUI();
        if (totalScore >= GameManager.Instance.winScore)
        {
            GameManager.Instance.EndGame(this);
        }
        else
        {
            GameManager.Instance.NextPlayer();
        }
    }

    // Select dice to keep by their indices (0-5)
    public void Score()
    {
        int score = diceManager.ScoreDice();
        if (score == 0) return;
        turnScore += score;
        diceManager.ReRollIfAllSelected();
        Roll();
        UpdateUI();
    }

    // Bank the current turn score
    public void BankPoints()
    {
        totalScore += turnScore;
        turnScore = 0;
    }

    public void SetSelectedScore(int score)
    {
        if (selectedScoreText == null) return;
        if (score > 0)
        {
            selectedScoreText.text = score.ToString();
            selectedScoreText.gameObject.SetActive(true);
        }
        else
        {
            selectedScoreText.gameObject.SetActive(false);
        }
    }

    private void UpdateUI()
    {
        totalScoreText.text = totalScore.ToString();
        turnScoreText.text = turnScore.ToString();
    }
}