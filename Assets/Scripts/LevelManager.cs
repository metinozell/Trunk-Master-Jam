using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    private string levelPathPrefix = "Levels/Level_";
    private int currentLevelNumber;
    
    void Start()
    {
        int levelToLoad = PlayerPrefs.GetInt("CurrentLevel", 1);
        SpawnCurrentLevel(levelToLoad);
    }

    void SpawnCurrentLevel(int levelNumber)
    {
        Debug.Log($"Level yükleniyor: {levelNumber}");
        currentLevelNumber = levelNumber;
        Debug.Log($"currentLevelNumber atandı: {currentLevelNumber}");
        string fullPath = "Levels/Level_" + levelNumber.ToString("00"); 

        GameObject levelPrefab = Resources.Load<GameObject>(fullPath);

        if (levelPrefab != null)
        {
            Debug.Log("Level Prefab'ı başarıyla bulundu. Şimdi Instantiate ediliyor.");
                        Instantiate(levelPrefab, transform.position, Quaternion.identity, transform);             Debug.Log($"Level {levelNumber} başarıyla yüklendi.");
        }
        else
        {
                        Debug.LogError($"Level yüklenemedi: {fullPath}. Lütfen Resources/Levels yolunu kontrol edin.");
        }
        InGameManager inGameManager = FindObjectOfType<InGameManager>();
        if (inGameManager != null)
        {
            inGameManager.StartGameOnLevelLoaded();
        }
    }

        public void CompleteLevel()
    {
        Debug.Log($"CompleteLevel çağrıldı. currentLevelNumber: {currentLevelNumber}");
        Debug.Log($"🎉 Seviye {currentLevelNumber} tamamlandı!");
        int unlockedLevels = GameManager.Instance.GetUnlockedLevels();
        if (currentLevelNumber >= unlockedLevels)
        {
            GameManager.Instance.UnlockLevel(currentLevelNumber + 1);
        }
        GameManager.Instance.AddCoins(100);
        NextLevel();
    }
    public void NextLevel()
    {
        int nextLevel = currentLevelNumber + 1;
        string nextLevelPath = levelPathPrefix + nextLevel.ToString("00");
        GameObject nextLevelPrefab = Resources.Load<GameObject>(nextLevelPath);

        if (nextLevelPrefab != null)
        {
            PlayerPrefs.SetInt("CurrentLevel", nextLevel);
            PlayerPrefs.Save();
            UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
        }
        else
        {
            Debug.Log("🏆 Tüm seviyeler tamamlandı!");
            BackToMenu();
        }
    }    
    public void RestartLevel()
    {
        Debug.Log($"🔄 Seviye {currentLevelNumber} yeniden başlatılıyor...");
        if (GameManager.Instance.UseHeart())
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
        }
        else
        {
            Debug.Log("❌ Kalp yok! Mağazaya yönlendir.");
            BackToMenu();
        }
    }
    public void BackToMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey("Hearts");
        PlayerPrefs.DeleteKey("Coins");
        PlayerPrefs.DeleteKey("UnlockedLevels");
        PlayerPrefs.DeleteKey("CurrentLevel");
        PlayerPrefs.DeleteKey("RegenTime");
        PlayerPrefs.DeleteKey("LastSaveTime");
        PlayerPrefs.Save();
        Debug.Log("🔄 Tüm ilerleme sıfırlandı!");
        GameManager.Instance.ResetValues();
    }
    public void FailLevel()
    {
        Debug.Log($"❌ Seviye {currentLevelNumber} başarısız!");
                BackToMenu();
    }
    public void PauseGame()
    {
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
            }
    public int GetCurrentLevel()
    {
        return currentLevelNumber;
    }
}