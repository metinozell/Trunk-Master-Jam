using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Top Bar References")]
    public TextMeshProUGUI heartCountText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI coinCountText;
    public Button heartAddButton;
    public Button coinAddButton;
    public Button settingsButton;
    public Image heartIcon;
    
    [Header("Level Container")]
    public Transform levelContainer;
    public GameObject levelCardPrefab;
    public ScrollRect scrollRect;
    
    [Header("Bottom Navigation")]
    public Button storeButton;
    public Button homeButton;
    public Button inventoryButton;
    
    [Header("Game Data")]
    public int totalLevels = 30;
    
    [Header("Level Icons")]
    public Sprite[] levelIconSprites;
    
    void Start()
    {
        InitializeUI();
        GenerateLevels();
        StartCoroutine(UpdateUILoop());
    }
    
    void InitializeUI()
    {
                if (heartAddButton != null)
            heartAddButton.onClick.AddListener(() => OpenStore("hearts"));
        else
            Debug.LogWarning("heartAddButton atanmamış!");
            
        if (coinAddButton != null)
            coinAddButton.onClick.AddListener(() => OpenStore("coins"));
        else
            Debug.LogWarning("coinAddButton atanmamış!");
            
        if (settingsButton != null)
            settingsButton.onClick.AddListener(OpenSettings);
        else
            Debug.LogWarning("settingsButton atanmamış!");
        
                if (storeButton != null)
            storeButton.onClick.AddListener(() => Navigate("store"));
        else
            Debug.LogWarning("storeButton atanmamış!");
            
        if (homeButton != null)
            homeButton.onClick.AddListener(() => Navigate("home"));
        else
            Debug.LogWarning("homeButton atanmamış!");
            
        if (inventoryButton != null)
            inventoryButton.onClick.AddListener(() => Navigate("inventory"));
        else
            Debug.LogWarning("inventoryButton atanmamış!");
        
        UpdateHeartDisplay();
        UpdateCoinDisplay();
        UpdateTimerDisplay();
        
                if (heartIcon != null)
            StartCoroutine(AnimateHeartbeat());
    }
    
    void GenerateLevels()
    {
        Color[] colors = {
            new Color(1f, 0.42f, 0.62f),
            new Color(0.31f, 0.76f, 0.97f),
            new Color(1f, 0.72f, 0.3f),
            new Color(0.3f, 0.69f, 0.31f),
            new Color(0.73f, 0.41f, 0.78f),
            new Color(1f, 0.84f, 0f)
        };
        
        int unlockedLevels = GameManager.Instance.GetUnlockedLevels();
        
        for (int i = 1; i <= totalLevels; i++)
        {
            GameObject card = Instantiate(levelCardPrefab, levelContainer);
            LevelCard levelCard = card.GetComponent<LevelCard>();
            
            bool isLocked = i > unlockedLevels;
            int stars = isLocked ? 0 : Random.Range(1, 4);
            float progress = isLocked ? 0 : Random.Range(0f, 100f);
            
            Sprite iconSprite = null;
            if (levelIconSprites != null && levelIconSprites.Length > 0)
            {
                iconSprite = levelIconSprites[(i - 1) % levelIconSprites.Length];
            }
            
            levelCard.Initialize(
                i, 
                iconSprite,
                colors[(i - 1) % colors.Length],
                stars,
                progress,
                isLocked
            );
        }
    }
    
    IEnumerator UpdateUILoop()
    {
        while (true)
        {
            UpdateHeartDisplay();
            UpdateCoinDisplay();
            UpdateTimerDisplay();
            yield return new WaitForSeconds(0.5f);
        }
    }
    
    void UpdateTimerDisplay()
    {
        if (!GameManager.Instance.IsHeartsFull())
        {
            float timeRemaining = GameManager.Instance.GetHeartRegenTime();
            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.FloorToInt(timeRemaining % 60f);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
            
                        if (timeRemaining < 60f && timeRemaining > 0)
            {
                float alpha = Mathf.PingPong(Time.time * 3f, 1f);
                timerText.color = Color.Lerp(Color.white, new Color(1f, 0.24f, 0.44f), alpha);
            }
            else
            {
                timerText.color = Color.white;
            }
        }
        else
        {
            timerText.text = "FULL";
            timerText.color = new Color(0.3f, 0.85f, 0.3f);         }
    }
    
    void UpdateHeartDisplay()
    {
        heartCountText.text = GameManager.Instance.GetHearts().ToString();
    }
    
    void UpdateCoinDisplay()
    {
        coinCountText.text = GameManager.Instance.GetCoins().ToString("N0");
    }
    
    IEnumerator AnimateHeartbeat()
    {
        if (heartIcon == null) yield break;
        
        while (true)
        {
            float elapsed = 0f;
            float duration = 0.15f;
            Vector3 startScale = Vector3.one;
            Vector3 endScale = Vector3.one * 1.15f;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                heartIcon.transform.localScale = Vector3.Lerp(startScale, endScale, t);
                yield return null;
            }
            
            elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                heartIcon.transform.localScale = Vector3.Lerp(endScale, startScale, t);
                yield return null;
            }
            
            yield return new WaitForSeconds(1.2f);
        }
    }
    
    public void OpenStore(string type)
    {
        Button clickedButton = type == "hearts" ? heartAddButton : coinAddButton;
        StartCoroutine(ButtonClickAnimation(clickedButton.transform));
        
                StartCoroutine(LoadStoreAfterDelay(type));
    }
    
    IEnumerator LoadStoreAfterDelay(string type)
    {
        yield return new WaitForSeconds(0.3f);
        PlayerPrefs.SetString("StoreType", type);
        UnityEngine.SceneManagement.SceneManager.LoadScene("StoreScene");
        
    }
    
    public void OpenSettings()
    {
        StartCoroutine(ButtonClickAnimation(settingsButton.transform));
        StartCoroutine(LoadSettingsAfterDelay());
    }
    
    IEnumerator LoadSettingsAfterDelay()
    {
        yield return new WaitForSeconds(0.3f);
        UnityEngine.SceneManagement.SceneManager.LoadScene("SettingsScene");
    }
    
    public void Navigate(string page)
    {
        Button clickedButton = null;
        if (page == "store") clickedButton = storeButton;
        else if (page == "home") clickedButton = homeButton;
        else if (page == "inventory") clickedButton = inventoryButton;
        
        if (clickedButton != null)
            StartCoroutine(ButtonClickAnimation(clickedButton.transform));
        
        StartCoroutine(NavigateAfterDelay(page));
    }
    
    IEnumerator NavigateAfterDelay(string sceneName)
    {
        yield return new WaitForSeconds(0.3f);
    }
    
    IEnumerator ButtonClickAnimation(Transform button)
    {
        Vector3 originalScale = button.localScale;
        
        float elapsed = 0f;
        float duration = 0.1f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            button.localScale = Vector3.Lerp(originalScale, originalScale * 0.85f, t);
            yield return null;
        }
        
        elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            button.localScale = Vector3.Lerp(originalScale * 0.85f, originalScale, t);
            yield return null;
        }
        
        button.localScale = originalScale;
    }
}