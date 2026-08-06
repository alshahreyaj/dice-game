using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class DiceManager : MonoBehaviour
{
    public List<Dice> diceList = new List<Dice>();
    public List<Transform> dicePositions = new List<Transform>();
    public List<Transform> scoredDicePositions = new List<Transform>();

    // Private
    private System.Random rng = new System.Random();
    private List<Dice> selectedDices = new List<Dice>();
    private int scoredDiceCount = 0;

    // Rolls all 6 dice and stores their values (1-6)
    public IEnumerator RollDice()
    {
        for (int i = 0; i < 6; i++)
        {
            if (!diceList[i].isScored)
            {
                diceList[i].isRolled = false;
            }
        }
        yield return new WaitForSeconds(1f);
        for (int i = 0; i < 6; i++)
        {
            if (!diceList[i].isScored)
            {
                int value = rng.Next(1, 7); // 1 to 6 inclusive
                diceList[i].UpdateDiceFace(value);
                diceList[i].isRolled = true;
                diceList[i].SetDicePosition(dicePositions[i].position, true);
            }
        }
    }


    public int ScoreDice()
    {
        int selectedDicesScore = GetSelectedDiceValues();
        if (selectedDicesScore == 0) return 0;
        foreach (Dice dice in selectedDices)
        {
            dice.isScored = true;
            dice.isSelected = false;
            dice.isRolled = false;
            dice.GetComponent<Renderer>().material.color = Color.white;
            dice.SetDicePosition(scoredDicePositions[scoredDiceCount++].position, true);
        }
        selectedDices.Clear();
        GameManager.Instance.currentPlayer.SetSelectedScore(0);
        return selectedDicesScore;
    }

    public void ReRollIfAllSelected()
    {
        if (scoredDiceCount == 6) 
        {
            ResetDice();
        }
    }

    // Test the dice rolling in Start
    void Start()
    {
        foreach (Dice dice in diceList)
        {
            dice.diceManager = this;
        }
        ResetDice();
    }

    public void SelectDice(Dice dice)
    {
        selectedDices.Add(dice);
        int score = GetSelectedDiceValues();
        GameManager.Instance.currentPlayer.SetSelectedScore(score);
    }


    public void UnselectDice(Dice dice)
    {
        selectedDices.Remove(dice);
        int score = GetSelectedDiceValues();
        GameManager.Instance.currentPlayer.SetSelectedScore(score);
    }

    private int GetSelectedDiceValues()
    {
        List<int> selectedValues = new List<int>();
        foreach (Dice dice in selectedDices)
        {
            selectedValues.Add(dice.value);
        }
        int score = ScoreManager.CalculateScore(selectedValues);
        return score;
    }

    public IEnumerator DelayedReset()
    {
        yield return new WaitForSeconds(0.5f);
        ResetDice();
    }

    public void ResetDice()
    {
        scoredDiceCount = 0;
        selectedDices.Clear();
        int counter = 0;
        foreach (Dice dice in diceList)
        {
            dice.ResetDice();
            dice.SetDicePosition(scoredDicePositions[counter++].position, true);
        }
        GameManager.Instance.currentPlayer.SetSelectedScore(0);
    }

    public bool IsBurst()
    {
        List<int> values = new List<int>();
        foreach (Dice dice in diceList)
        {
            if (!dice.isScored) values.Add(dice.value);
        }
        if (ScoreManager.HasScoringOpportunity(values))
        {
            return false;
        }
        StartCoroutine(DelayedReset());
        return true;
    }
} 