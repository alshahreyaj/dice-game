using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "SampleScene";

    public void PlayGame()
    {
        PlayTwoPlayers();
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void PlayTwoPlayers()
    {
        if (string.IsNullOrEmpty(gameSceneName))
        {
            Debug.LogError("MainMenuController: Game scene name is not set.");
            return;
        }
        PlayerPrefs.SetInt("PlayVsAI", 0);
        PlayerPrefs.Save();
        if (GameManager.Instance != null) GameManager.Instance.gameOver = false;
        SceneManager.LoadScene(gameSceneName);
    }

    public void PlayVsAI()
    {
        if (string.IsNullOrEmpty(gameSceneName))
        {
            Debug.LogError("MainMenuController: Game scene name is not set.");
            return;
        }
        PlayerPrefs.SetInt("PlayVsAI", 1);
        PlayerPrefs.Save();
        if (GameManager.Instance != null) GameManager.Instance.gameOver = false;
        SceneManager.LoadScene(gameSceneName);
    }
}
