// using UnityEngine;

// public class TestPlayerController : MonoBehaviour
// {
//     public DiceManager diceManager;
//     public PlayerController playerController;

//     void Start()
//     {
//         // If not assigned in Inspector, try to find them in the scene
//         if (diceManager == null)
//             diceManager = FindObjectOfType<DiceManager>();
//         if (playerController == null)
//             playerController = FindObjectOfType<PlayerController>();

//         if (diceManager == null || playerController == null)
//         {
//             Debug.LogError("DiceManager or PlayerController not found in the scene.");
//             return;
//         }

//         // Assign DiceManager to PlayerController if not already set
//         if (playerController.diceManager == null)
//             playerController.diceManager = diceManager;

//         for (int i = 0; i < 10; i++)
//         {
//             Debug.Log("--- TEST: PlayerController ---");
//             playerController.Roll();
//             playerController.SelectDice(new int[] { 0, 1, 2 });
//             playerController.BankPoints();
//             Debug.Log("--- END TEST ---");
//         }
//     }
// } 