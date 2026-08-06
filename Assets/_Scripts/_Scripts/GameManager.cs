using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public PlayerController player1;
    public PlayerController player2;
    public PlayerController currentPlayer;
    [SerializeField] public int winScore = 5000;
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    public bool gameOver = false;
    [SerializeField] private GameObject endGameMenu; // assign panel in scene (keep disabled initially)
    [Header("AI Settings")]
    public bool playVsAI = false;
    [SerializeField] private AIController aiController;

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
        // Read mode selection from menu
        playVsAI = PlayerPrefs.GetInt("PlayVsAI", 0) == 1;
        if (playVsAI) TryBindAI();
        currentPlayer = player2;
        NextPlayer();
    }

    public void NextPlayer()
    {
        if (gameOver) return;
        currentPlayer.DisableButtons();
        currentPlayer = (currentPlayer == player1) ? player2 : player1;
        // If AI mode and it's player2's turn, let AI drive the turn
        if (playVsAI && currentPlayer == player2)
        {
            TryBindAI();
            if (aiController != null)
            {
                StartCoroutine(aiController.TakeTurn(currentPlayer));
            }
            else
            {
                // Fallback to human if AI not available
                currentPlayer.EnableButtons();
                currentPlayer.Roll();
            }
        }
        else
        {
            currentPlayer.EnableButtons();
            currentPlayer.Roll();
        }
    }

    public void EndGame(PlayerController winner)
    {
        if (gameOver) return;
        gameOver = true;
        if (player1 != null) player1.DisableButtons();
        if (player2 != null) player2.DisableButtons();
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowMessage($"{winner.name} Wins!");
        }
        // Show end game menu/panel
        if (endGameMenu == null) TryBindEndGameMenu();
        if (endGameMenu != null) endGameMenu.SetActive(true);
    }

    public void ReplayGame()
    {
        gameOver = false;
        if (endGameMenu == null) TryBindEndGameMenu();
        if (endGameMenu != null) endGameMenu.SetActive(false);
        Scene active = SceneManager.GetActiveScene();
        SceneManager.LoadScene(active.name);
    }

    public void LoadMainMenu()
    {
        if (string.IsNullOrEmpty(mainMenuSceneName)) return;
        gameOver = false;
        if (endGameMenu == null) TryBindEndGameMenu();
        if (endGameMenu != null) endGameMenu.SetActive(false);
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // void OnEnable()
    // {
    //     SceneManager.sceneLoaded += OnSceneLoaded;
    // }

    // void OnDisable()
    // {
    //     SceneManager.sceneLoaded -= OnSceneLoaded;
    // }

    // private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    // {
    //     // Skip auto-start in main menu
    //     if (!string.IsNullOrEmpty(mainMenuSceneName) && scene.name == mainMenuSceneName)
    //     {
    //         // Make sure any cached reference is not shown
    //         if (endGameMenu == null) TryBindEndGameMenu();
    //         if (endGameMenu != null) endGameMenu.SetActive(false);
    //         return;
    //     }

    //     // Try to (re)bind players in the new scene
    //     var players = Object.FindObjectsOfType<PlayerController>();
    //     if (players != null && players.Length >= 2)
    //     {
    //         player1 = players[0];
    //         player2 = players[1];
    //         currentPlayer = player2;
    //         gameOver = false;
    //         // Ensure end game menu stays hidden at start of gameplay
    //         if (endGameMenu == null) TryBindEndGameMenu();
    //         if (endGameMenu != null) endGameMenu.SetActive(false);
    //         NextPlayer();
    //     }
    // }

    private void TryBindEndGameMenu()
    {
        if (endGameMenu != null) return;
        // Prefer tag binding if user tags the panel as "EndGameMenu"
        var tagged = GameObject.FindGameObjectWithTag("EndGameMenu");
        if (tagged != null)
        {
            endGameMenu = tagged;
            return;
        }
        // Fallback by name
        var named = GameObject.Find("EndGameMenu");
        if (named != null)
        {
            endGameMenu = named;
        }
    }

    private void TryBindAI()
    {
        if (aiController == null)
        {
            aiController = GetComponent<AIController>();
            if (aiController == null)
            {
                aiController = FindObjectOfType<AIController>();
                if (aiController == null)
                {
                    aiController = gameObject.AddComponent<AIController>();
                }
            }
        }
    }
}