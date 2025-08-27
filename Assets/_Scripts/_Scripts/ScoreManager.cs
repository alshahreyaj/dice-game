using System;
using System.Collections.Generic;
using System.Linq;

public static class ScoreManager
{
    public static int CalculateScore(List<int> diceValues)
    {
        if (diceValues == null || diceValues.Count == 0)
            return 0;

        int[] counts = new int[7]; // 1-6
        foreach (var value in diceValues)
        {
            if (value < 1 || value > 6) throw new ArgumentException("Dice values must be between 1 and 6.");
            counts[value]++;
        }

        int score = 0;
        int diceUsed = 0;

        // Straights
        if (IsStraight(counts, diceValues.Count, out int straightScore))
        {
            score = straightScore;
            return score;
        }

        // Of-a-kind
        for (int i = 1; i <= 6; i++)
        {
            if (counts[i] >= 3)
            {
                int baseScore = (i == 1) ? 1000 : i * 100;
                int multiplier = 1 << (counts[i] - 3); // doubles each extra die
                score += baseScore * multiplier;
                diceUsed += counts[i];
                counts[i] = 0;
            }
        }

        // Singles (1s and 5s)
        diceUsed += counts[1];
        score += counts[1] * 100;
        counts[1] = 0;

        diceUsed += counts[5];
        score += counts[5] * 50;
        counts[5] = 0;

        // If any dice left that can't score, total score is 0
        if (diceUsed != diceValues.Count)
            return 0;

        return score;
    }

    // ✅ New method to check if any subset can score
    public static bool HasScoringOpportunity(List<int> diceValues)
    {
        if (diceValues == null || diceValues.Count == 0)
            return false;

        int[] counts = new int[7];
        foreach (var value in diceValues)
        {
            if (value < 1 || value > 6) throw new ArgumentException("Dice values must be between 1 and 6.");
            counts[value]++;
        }

        // Straights (1-5, 2-6, 1-6)
        if (IsStraight(counts, 5, out _) || IsStraight(counts, 6, out _))
            return true;

        // 3-of-a-kind or more
        if (Enumerable.Range(1, 6).Any(i => counts[i] >= 3))
            return true;

        // Single 1s or 5s
        if (counts[1] > 0 || counts[5] > 0)
            return true;

        return false;
    }

    private static bool IsStraight(int[] counts, int length, out int score)
    {
        score = 0;
        if (length == 6 && counts.Skip(1).All(c => c == 1))
        {
            score = 1500;
            return true;
        }
        if (Enumerable.Range(1, 5).All(i => counts[i] >= 1))
        {
            score = 500;
            if (length > 5)
            {
                if (counts[1] > 1) score = 600;
                else if (counts[5] > 1) score = 550;
                else return false;
            }
            return true;
        }
        if (length == 5 && Enumerable.Range(2, 5).All(i => counts[i] == 1))
        {
            score = 750;
            if (length > 5)
            {
                if (counts[5] > 1) score = 800;
                else return false;
            }
            return true;
        }
        return false;
    }
}
