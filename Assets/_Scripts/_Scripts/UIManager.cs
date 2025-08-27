using System.Collections;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI messageText;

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

    public void ShowMessage(string text, float duration = 3f)
    {
        StartCoroutine(ShowMessageRoutine(text, duration));
    }

    private IEnumerator ShowMessageRoutine(string text, float duration)
    {
        messageText.text = text;
        messageText.gameObject.SetActive(true);

        // Fully visible at start
        Color color = messageText.color;
        color.a = 1f;
        messageText.color = color;

        yield return new WaitForSeconds(duration);

        // Fade out over 1 second
        float fadeTime = 1f;
        for (float t = 0; t < fadeTime; t += Time.deltaTime)
        {
            color.a = Mathf.Lerp(1f, 0f, t / fadeTime);
            messageText.color = color;
            yield return null;
        }

        messageText.gameObject.SetActive(false);
    }

}
