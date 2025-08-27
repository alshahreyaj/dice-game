using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public PlayerController player1;
    public PlayerController player2;
    public PlayerController currentPlayer;

    private void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); // optional
    }

    void Start()
    {
        currentPlayer = player2;
        NextPlayer();
    }

    public void NextPlayer()
    {
        currentPlayer.DisableButtons();
        currentPlayer = (currentPlayer == player1) ? player2 : player1;
        currentPlayer.EnableButtons();
        currentPlayer.Roll();        
    }

}