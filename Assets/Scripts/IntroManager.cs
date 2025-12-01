using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class IntroManager : MonoBehaviour
{
    public Slider loadingBar;
    public TextMeshProUGUI loadingText;
    public float minLoadingTime = 2f;

    void Start()
    {
        StartCoroutine(LoadMainMenu());
    }

    IEnumerator LoadMainMenu()
    {
        float elapsed = 0f;
        while (elapsed < minLoadingTime)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / minLoadingTime;

            if (loadingBar != null)
                loadingBar.value = progress;

            if (loadingText != null)
                loadingText.text = $"Loading... {(progress * 99):0}%";

            yield return null;
        }
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}
