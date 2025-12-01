using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement; 

public class InGameManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI levelNumberText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI movesText;
    public Button pauseButton;
    public Button restartButton;
    public TextMeshProUGUI timerText;
    
    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject winPanel;
    public GameObject failPanel;
    
    [Header("Game Settings")]
    public int matchCount = 3;
    public int targetScore = 1000;
    public bool isTimerRunning = false;
    
    [Header("Dock Management")]
    public List<Transform> dockPositions;
    private List<Transform> dockContents;
    
    [Header("Game Stats")]
    private int currentScore = 0;
    private int currentMoves = 0;
    private float currentTimer;
    private int currentLevel;
    private int totalSuitcasesToClear; 
    [Header("Level Data")]
    private int maxMovesAllowed; 
    [Header("Audio")]
    private AudioManager audioManager;
    
    [Header("References")]
    private LevelManager levelManager;
    
    void Start()
    {
        ResumeGame();
    }
    
    void Update()
    {
        if (Time.timeScale > 0f) 
        {
            HandleInput();

            if (isTimerRunning)
            {
                currentTimer -= Time.deltaTime;
                
                                                
                if (currentTimer < 0) currentTimer = 0f;

                int minutes = Mathf.FloorToInt(currentTimer / 60);
                int seconds = Mathf.FloorToInt(currentTimer % 60);
                
                                if (timerText != null)
                {
                    timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
                }

                if (currentTimer <= 0)
                {
                    isTimerRunning = false;
                    Fail(); 
                }
            }
        }
    }
    
    public void StartGameOnLevelLoaded()
    {
        levelManager = FindObjectOfType<LevelManager>();
        audioManager = FindObjectOfType<AudioManager>();
        LevelSettings settings = FindObjectOfType<LevelSettings>();
        if (settings != null)
        {
            currentTimer = settings.timeLimitSeconds;
            maxMovesAllowed = settings.moveLimit;
            isTimerRunning = true;
        }
        else
        {
            maxMovesAllowed = 30;
            currentTimer = 60f;
            
        }
        isTimerRunning = true;
        dockContents = new List<Transform>();
        if (dockPositions != null)
        {
            for(int i = 0; i < dockPositions.Count; i++)
            {
                dockContents.Add(null);
            }
        }
        totalSuitcasesToClear = FindObjectsOfType<SuitcaseManager>().Length; 
        
        currentLevel = PlayerPrefs.GetInt("CurrentLevel", 1);
        currentMoves = 0;
        currentScore = 0;
        
        UpdateUI();
        
        if (pausePanel != null) pausePanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
        if (failPanel != null) failPanel.SetActive(false);
        
        if (pauseButton != null) pauseButton.onClick.AddListener(PauseGame);
        if (restartButton != null) restartButton.onClick.AddListener(RestartLevel);
        
        Debug.Log($"Oyun başladı: Level {currentLevel}. Hedef: {totalSuitcasesToClear} bavul.");
    }

    void HandleInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 worldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(worldPosition, Vector2.zero);
            
            if (hit.collider != null && hit.collider.CompareTag("Suitcase"))
            {
                SuitcaseManager suitcase = hit.collider.GetComponent<SuitcaseManager>();
                
                if (suitcase != null && !suitcase.IsBlocked())
                {
                    Vector3 targetDockPosition = FindEmptyDockSlotPosition(suitcase.transform);
                    
                    if (targetDockPosition != Vector3.zero)
                    {
                        suitcase.MoveTo(targetDockPosition); 
                        OnMoveMade(); 
                    }
                }
            }
        }
    }
    
    private Vector3 FindEmptyDockSlotPosition(Transform suitcaseTransform)
    {
        if (dockContents == null || dockPositions == null) return Vector3.zero;

        for (int i = 0; i < dockContents.Count; i++)
        {
            if (dockContents[i] == null)
            {
                dockContents[i] = suitcaseTransform;
                return dockPositions[i].position;
            }
        }
        Debug.LogWarning("Dock Dolu. Yer bulunamadı.");
        return Vector3.zero;
    }

    public void CheckAndDestroyMatches(string color)
    {
        List<SuitcaseManager> matchingSuitcases = new List<SuitcaseManager>();
        List<int> matchingIndices = new List<int>();

        if (dockContents == null) return;
        
        for (int i = 0; i < dockContents.Count; i++)
        {
            Transform dockedItem = dockContents[i];
            
            if (dockedItem != null)
            {
                SuitcaseManager suitcase = dockedItem.GetComponent<SuitcaseManager>();
                
                if (suitcase != null && suitcase.GetColor() == color && !suitcase.IsMoving())
                {
                    matchingSuitcases.Add(suitcase);
                    matchingIndices.Add(i);
                }
            }
        }
        
        if (matchingSuitcases.Count >= matchCount)
        {
            Debug.Log($"🎉 Match bulundu! {color} x{matchingSuitcases.Count}");
            
            for (int i = matchingIndices.Count - 1; i >= 0; i--)
            {
                int index = matchingIndices[i];
                
                dockContents[index] = null; 
                totalSuitcasesToClear--; 
                
                matchingSuitcases[i].StartDestructionSequence(); 
            }
            
            AddScore(matchingSuitcases.Count * 100);
            
            if (audioManager != null)
            {
                audioManager.PlayClip(audioManager.matchSound); 
            }
            
            CheckWinCondition(); 
        }
    }

    public void OnMoveMade()
    {
        currentMoves++;
        UpdateUI();
        CheckWinCondition(); 
    }
    
    public void AddScore(int points)
    {
        currentScore += points;
        UpdateUI();
    }
    
    public void CheckWinCondition()
    {
        if (totalSuitcasesToClear <= 0) 
        {
            Win();
        }
        else if (currentMoves >= maxMovesAllowed)
        {
            Fail();
        }
    }

    public void Win()
    {
        Debug.Log("🏆 Kazandınız!");
        Time.timeScale = 0f; 
        if (audioManager != null) audioManager.PlayClip(audioManager.winSound);

        if (winPanel != null)
        {
            winPanel.SetActive(true);
            TextMeshProUGUI winScoreText = winPanel.GetComponentInChildren<TextMeshProUGUI>();
            if (winScoreText != null)
            {
                winScoreText.text = $"Score: {currentScore}";
            }
        }
            }
        void Fail()
    {
        Debug.Log("❌ Kaybettiniz!");
        Time.timeScale = 0f; 
        if (audioManager != null) audioManager.PlayClip(audioManager.loseSound);
        if (failPanel != null)
        {
            failPanel.SetActive(true);
        }
    }
    
    public void PauseGame()
    {
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
        if (audioManager != null) audioManager.PlayClip(audioManager.buttonSound);
    }
    
    public void ResumeGame()
    {
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (audioManager != null) audioManager.PlayClip(audioManager.buttonSound);
    }
    
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        if (levelManager != null)
        {
            levelManager.RestartLevel();
        }
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        if (levelManager != null)
        {
            levelManager.BackToMenu();
        }
    }

    public void UpdateUI()
    {
        if (levelNumberText != null) levelNumberText.text = $"Level {currentLevel}";
        if (scoreText != null) scoreText.text = $"Score: {currentScore}";
        if (movesText != null) movesText.text = $"Moves: {currentMoves}/{maxMovesAllowed}"; 
    }

    public int GetCurrentMoves() => currentMoves;
    public int GetCurrentScore() => currentScore;
    public int GetCurrentLevel() => currentLevel;
}