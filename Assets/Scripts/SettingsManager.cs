using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsManager : MonoBehaviour
{
    [Header("UI")]
    public Button backButton;
    public Slider soundSlider;
    public Slider musicSlider;
    public Toggle vibrateToggle;
    public Button resetButton;
    public TextMeshProUGUI soundValueText;
    public TextMeshProUGUI musicValueText;

    public GameManager gameManager;
    
    void Start()
    {
        LoadSettings();
        
        if (backButton != null)
            backButton.onClick.AddListener(BackToMenu);

        if (soundSlider != null)
            soundSlider.onValueChanged.AddListener(OnSoundChanged);

        if (musicSlider != null)
            musicSlider.onValueChanged.AddListener(OnMusicChanged);
            
        if (resetButton != null)
            resetButton.onClick.AddListener(ResetProgress);
    }
    
    void LoadSettings()
    {
        float sound = PlayerPrefs.GetFloat("SoundVolume", 1f);
        if (soundSlider != null)
            soundSlider.value = sound;
        UpdateSoundText(sound);

        float music = PlayerPrefs.GetFloat("MusicVolume", 1f);
        if (musicSlider != null)
            musicSlider.value = music;
        UpdateSoundText(music);
    }
    
    void OnSoundChanged(float value)
    {
        AudioManager audioManager = FindObjectOfType<AudioManager>();
        if (audioManager != null)
            audioManager.SetVolume(value);
        UpdateSoundText(value);
    }

    void UpdateSoundText(float value)
    {
        if (soundValueText != null)
            soundValueText.text = $"Ses: {(value * 100):0}%";
    }
    
    void OnMusicChanged(float value)
    {
        AudioManager audioManager = FindObjectOfType<AudioManager>();
        if (audioManager != null)
            audioManager.SetVolume(value);
        UpdateMusicText(value);
    }
    
    void UpdateMusicText(float value)
    {
        if (musicValueText != null)
            musicValueText.text = $"Müzik: {(value * 100):0}%";
    }

    void ResetProgress()
    {
        PlayerPrefs.DeleteKey("Hearts");
        PlayerPrefs.DeleteKey("Coins");
        PlayerPrefs.DeleteKey("UnlockedLevels");
        PlayerPrefs.DeleteKey("CurrentLevel");
        PlayerPrefs.DeleteKey("RegenTime");
        PlayerPrefs.DeleteKey("LastSaveTime");
        GameManager.Instance.ResetValues();
        GameManager.Instance.SavePlayerData();
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");

        Debug.Log("🔄 Progress sıfırlandı!");
    }
    
    void BackToMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}