using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    [Header("Player Data")]
    private int hearts = 5;
    private int coins = 0;
    private int unlockedLevels = 1;
    
    [Header("Heart Regeneration")]
    private float heartRegenTime = 1200f;
    private float currentRegenTime;
    private const int MAX_HEARTS = 5;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadPlayerData();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Update()
    {
        if (hearts < MAX_HEARTS)
        {
            currentRegenTime -= Time.deltaTime;
            
            if (currentRegenTime <= 0)
            {
                hearts++;
                hearts = Mathf.Min(hearts, MAX_HEARTS);
                
                if (hearts < MAX_HEARTS)
                {
                    currentRegenTime = heartRegenTime;
                }
                else
                {
                    currentRegenTime = 0;
                }
                
                SavePlayerData();
            }
        }
        else
        {
            currentRegenTime = 0;
        }
    }
    
        public int GetHearts() => hearts;

    public void AddHearts(int amount)
    {
        hearts += amount;
        hearts = Mathf.Min(hearts, MAX_HEARTS);

                if (hearts >= MAX_HEARTS)
            currentRegenTime = 0;

        SavePlayerData();
    }
    
    public bool UseHeart()
    {
        if (hearts > 0)
        {
            hearts--;
            
                        if (hearts < MAX_HEARTS && currentRegenTime == 0)
            {
                currentRegenTime = heartRegenTime;
            }
            
            SavePlayerData();
            return true;
        }
        return false;
    }
    
    public float GetHeartRegenTime() => currentRegenTime;
    public bool IsHeartsFull() => hearts >= MAX_HEARTS;
    
        public int GetCoins() => coins;
    
    public void AddCoins(int amount)
    {
        coins += amount;
        SavePlayerData();
    }
    
    public bool SpendCoins(int amount)
    {
        if (coins >= amount)
        {
            coins -= amount;
            SavePlayerData();
            return true;
        }
        return false;
    }
    
        public int GetUnlockedLevels() => unlockedLevels;
    
    public void UnlockLevel(int level)
    {
        if (level > unlockedLevels)
        {
            unlockedLevels = level;
            SavePlayerData();
        }
    }
    
        public void SavePlayerData()
    {
        PlayerPrefs.SetInt("Hearts", hearts);
        PlayerPrefs.SetInt("Coins", coins);
        PlayerPrefs.SetInt("UnlockedLevels", unlockedLevels);
        PlayerPrefs.SetFloat("RegenTime", currentRegenTime);
        PlayerPrefs.SetString("LastSaveTime", System.DateTime.Now.ToBinary().ToString());
        PlayerPrefs.Save();
    }
    
    public void LoadPlayerData()
    {
        hearts = PlayerPrefs.GetInt("Hearts", 5);
        coins = PlayerPrefs.GetInt("Coins", 0);
        unlockedLevels = PlayerPrefs.GetInt("UnlockedLevels", 1);
        currentRegenTime = PlayerPrefs.GetFloat("RegenTime", 0);
        
                if (PlayerPrefs.HasKey("LastSaveTime"))
        {
            long lastSaveTimeBinary = long.Parse(PlayerPrefs.GetString("LastSaveTime"));
            System.DateTime lastSaveTime = System.DateTime.FromBinary(lastSaveTimeBinary);
            System.TimeSpan timePassed = System.DateTime.Now - lastSaveTime;
            
                        if (hearts < MAX_HEARTS)
            {
                float secondsPassed = (float)timePassed.TotalSeconds;
                int heartsToAdd = Mathf.FloorToInt(secondsPassed / heartRegenTime);
                
                if (heartsToAdd > 0)
                {
                    hearts += heartsToAdd;
                    hearts = Mathf.Min(hearts, MAX_HEARTS);
                    
                                        float remainingSeconds = secondsPassed % heartRegenTime;
                    currentRegenTime = heartRegenTime - remainingSeconds;
                }
                else
                {
                    currentRegenTime -= secondsPassed;
                    if (currentRegenTime < 0) currentRegenTime = 0;
                }
                
                if (hearts >= MAX_HEARTS)
                    currentRegenTime = 0;
            }
        }
        
        SavePlayerData();
    }

        public void LoadLevel(int levelNumber)
    {
        if (UseHeart())
        {
            PlayerPrefs.SetInt("CurrentLevel", levelNumber);
            UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
        }   
        else
        {
            Debug.Log("Kalp yok! Mağazaya yönlendir.");
        }
    }

    public void CompleteLevel(int levelNumber, int starCount)
    {
                if (levelNumber == unlockedLevels)
        {
            UnlockLevel(levelNumber + 1);
        }

                int oldStars = PlayerPrefs.GetInt($"Level_{levelNumber}_Stars", 0);
        if (starCount > oldStars)
        {
            PlayerPrefs.SetInt($"Level_{levelNumber}_Stars", starCount);
            PlayerPrefs.Save();
        }
    }
    
    public void ResetValues()
    {
        coins = 0;
        hearts = MAX_HEARTS;
        unlockedLevels = 1;
    }
}