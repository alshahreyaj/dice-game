using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AIController : MonoBehaviour
{
    [SerializeField] private int bankThreshold = 500; // bank when turn score reaches this
    [SerializeField] private float decisionDelay = 0.25f; // small delay for readability

    public IEnumerator TakeTurn(PlayerController pc)
    {
        if (pc == null || pc.diceManager == null)
            yield break;

        var dm = pc.diceManager;
        pc.DisableButtons();

        // Initial roll
        pc.Roll();
        yield return WaitForRoll(dm, 2f);
        if (GameManager.Instance.gameOver || GameManager.Instance.currentPlayer != pc)
            yield break; // burst or game state changed during roll

        int safety = 0;
        while (safety++ < 12)
        {
            yield return new WaitForSeconds(decisionDelay);

            // Make a selection based on current dice
            MakeBestSelection(dm);

            // If nothing selected (no valid scoring subset), pass to avoid stall
            int selectionScore = GetCurrentSelectionScore(dm);
            if (selectionScore == 0)
            {
                if (GameManager.Instance.gameOver || GameManager.Instance.currentPlayer != pc)
                    yield break;

                bool anyRolling = false;
                foreach (var d in dm.diceList)
                {
                    if (!d.isScored && !d.isRolled)
                    {
                        anyRolling = true;
                        break;
                    }
                }
                if (anyRolling)
                {
                    yield return WaitForRoll(dm, 2f);
                    if (GameManager.Instance.gameOver || GameManager.Instance.currentPlayer != pc)
                        yield break;
                    continue;
                }

                var availValues = new List<int>();
                foreach (var d in dm.diceList)
                {
                    if (!d.isScored && d.isRolled) availValues.Add(d.value);
                }
                if (!ScoreManager.HasScoringOpportunity(availValues))
                {
                    yield break;
                }

                yield return new WaitForSeconds(decisionDelay);
                continue;
            }

            // If banking now is optimal (considering this selection), bank with this selection
            if (ShouldBankNow(pc, dm, selectionScore))
            {
                pc.ScoreAndPass();
                yield break;
            }

            // Score selection; PlayerController handles re-roll if needed
            pc.Score();

            // If all dice were scored, PlayerController may reset and roll again
            // Wait for next roll to complete or for a short delay
            yield return WaitForRoll(dm, 2f);
            if (GameManager.Instance.gameOver || GameManager.Instance.currentPlayer != pc)
                yield break; // turn changed (burst or endgame)

            // Decide to bank if we reached threshold (no pending selection here)
            if (ShouldBankNow(pc, dm, 0))
            {
                pc.ScoreAndPass();
                yield break;
            }

            // If burst happened, PlayerController already passed turn
            if (GameManager.Instance.gameOver || GameManager.Instance.currentPlayer != pc)
                yield break;
        }

        // Fallback: bank to avoid infinite loop
        pc.ScoreAndPass();
    }

    private IEnumerator WaitForRoll(DiceManager dm, float timeout)
    {
        float t = 0f;
        bool started = false;
        while (t < timeout)
        {
            bool anyUnrolled = false;
            bool allRolled = true;
            foreach (var d in dm.diceList)
            {
                if (!d.isScored)
                {
                    if (!d.isRolled)
                    {
                        anyUnrolled = true;
                        allRolled = false;
                    }
                }
            }
            if (!started)
            {
                if (anyUnrolled) started = true;
            }
            else
            {
                if (allRolled) yield break;
            }
            t += Time.deltaTime;
            yield return null;
        }
    }

    private int GetCurrentSelectionScore(DiceManager dm)
    {
        var selectedValues = new List<int>();
        foreach (var d in dm.diceList)
        {
            if (d.isSelected) selectedValues.Add(d.value);
        }
        return ScoreManager.CalculateScore(selectedValues);
    }

    private void MakeBestSelection(DiceManager dm)
    {
        // Clear any existing selection first to rebuild deterministically
        foreach (var d in dm.diceList)
        {
            if (d.isSelected && d.isRolled) d.SelectDice(); // toggle off only if can be toggled
        }

        // Work with available dice (rolled and not yet scored)
        var available = dm.diceList.Where(d => d.isRolled && !d.isScored).ToList();
        if (available.Count == 0) return;

        // Exhaustive search across all subsets to find best scoring selection
        int n = available.Count;
        int bestMask = 0;
        int bestScore = 0;
        int bestCount = int.MaxValue; // prefer fewer dice when score ties
        for (int mask = 1; mask < (1 << n); mask++)
        {
            var values = new List<int>();
            int count = 0;
            for (int i = 0; i < n; i++)
            {
                if ((mask & (1 << i)) != 0)
                {
                    values.Add(available[i].value);
                    count++;
                }
            }
            int score = ScoreManager.CalculateScore(values);
            if (score > 0)
            {
                if (score > bestScore || (score == bestScore && count < bestCount))
                {
                    bestScore = score;
                    bestMask = mask;
                    bestCount = count;
                }
            }
        }

        if (bestMask == 0) return; // nothing valid
        for (int i = 0; i < n; i++)
        {
            if ((bestMask & (1 << i)) != 0)
            {
                var die = available[i];
                if (!die.isSelected) die.SelectDice();
            }
        }
    }

    private bool ShouldBankNow(PlayerController pc, DiceManager dm, int pendingSelectionScore)
    {
        // Clinch win if possible
        if (pc.totalScore + pc.turnScore + pendingSelectionScore >= GameManager.Instance.winScore)
            return true;

        // Dynamic threshold based on remaining dice (rolled and not yet scored)
        int diceRemaining = dm.diceList.Count(d => d.isRolled && !d.isScored);
        // Adjust threshold: riskier with more dice (higher threshold), safer with fewer dice
        int dynamicThreshold = bankThreshold + (diceRemaining - 3) * 100; // 6->+300, 1->-200
        int effectiveTurnScore = pc.turnScore + pendingSelectionScore;
        if (effectiveTurnScore >= Mathf.Max(300, dynamicThreshold))
            return true;

        return false;
    }
}
