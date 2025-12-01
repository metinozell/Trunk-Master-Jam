using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; using TMPro;

public class HomeManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI heartText;
    public GameObject settingsPanel;
    public Transform mapContent;
    public GameObject levelButtonPrefab;
    public ScrollRect levelScrollRect;

    [Header("Settings UI")]
    public Toggle soundToggle;
    public Toggle musicToggle;

    void Start()
    {
        UpdateUI();
        GenerateMap();
        if (soundToggle != null)
            soundToggle.isOn = (PlayerPrefs.GetInt("SoundOn", 1) == 1);
        if (musicToggle != null)
            musicToggle.isOn = (PlayerPrefs.GetInt("MusicOn", 1) == 1);
    }
    void UpdateUI()
    {
        int coins = GameManager.Instance.GetCoins(); 
        coinText.text = coins.ToString();
        
        int hearts = GameManager.Instance.GetHearts();
        heartText.text = hearts.ToString();
    }

    void GenerateMap()
    {
        int unlockedLevels = GameManager.Instance.GetUnlockedLevels();
        foreach (Transform child in mapContent)
        {
            Destroy(child.gameObject);
        }

        for (int i = 1; i <= 20; i++)
        {
            GameObject btnObj = Instantiate(levelButtonPrefab, mapContent);
            LevelCard cardScript = btnObj.GetComponent<LevelCard>();

            if (cardScript != null)
            {
                bool isLocked = i > unlockedLevels;
                int stars = PlayerPrefs.GetInt($"Level_{i}_Stars", 0);
                float progress = 0;
                cardScript.Initialize(i, null, Color.white, stars, progress, isLocked);
            }
            else
            {
                Debug.LogError("Prefabın üzerinde LevelCard scripti yok!");
            }
        }
        SnapToCurrentLevel();
    }

    public void ToggleSettings(bool isOpen)
    {
        if(settingsPanel != null) settingsPanel.SetActive(isOpen);
    }

    public void SetSoundState(bool isOpen)
    {
        PlayerPrefs.SetInt("SoundOn", isOpen ? 1 : 0);
        PlayerPrefs.Save();
            }

    public void SetMusicState(bool isOpen)
    {
        PlayerPrefs.SetInt("MusicOn", isOpen ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void LoadLevel()
    {
        int currentLvl = PlayerPrefs.GetInt("SavedLevel", 1);
        GameManager.Instance.LoadLevel(currentLvl);
    }

    public void SnapToCurrentLevel()
    {
        int targetLevel = GameManager.Instance.GetUnlockedLevels();

        if (targetLevel <= 0) targetLevel = 1;
        int totalLevels = 20;
        if (mapContent.childCount == 0 || levelScrollRect == null) return;
        int targetIndex = targetLevel - 1;
        float normalizedPosition = 1f - ((float)targetIndex / (float)(totalLevels - 1));
        float finalScrollPos = Mathf.Clamp01(normalizedPosition);
        levelScrollRect.verticalNormalizedPosition = finalScrollPos;

        Debug.Log($"Harita Level {targetLevel} ({finalScrollPos:F2}) pozisyonuna kaydırıldı.");
    }
}