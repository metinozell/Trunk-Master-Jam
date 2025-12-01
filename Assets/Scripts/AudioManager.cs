using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Sound Effects")]
    public AudioClip slideSound;
    public AudioClip matchSound;
    public AudioClip winSound;
    public AudioClip loseSound;
    public AudioClip buttonSound;
    public AudioClip dockSound;
    
    [Header("Audio Source")]
    private AudioSource audioSource;

    [Header("Settings")]
    [Range(0f, 1f)] public float soundVolume;
    [Range(0f, 1f)] public float musicVolume;
    
    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        UpdateVolumeFromPrefs();
    }
    public void UpdateVolumeFromPrefs()
    {
        soundVolume = PlayerPrefs.GetFloat("SoundVolume", 1f);
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        audioSource.volume = soundVolume;
        audioSource.volume = musicVolume;
    }    
    public void PlayClip(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip, soundVolume);
        }
    }
    
    public void SetVolume(float volume)
    {
        soundVolume = Mathf.Clamp01(volume);
        audioSource.volume = soundVolume;
        PlayerPrefs.SetFloat("SoundVolume", soundVolume);
        PlayerPrefs.Save();
    }
    
    public void PlaySound(string soundName)
    {
        AudioClip clip = null;
        
        switch (soundName.ToLower())
        {
            case "slide": clip = slideSound; break;
            case "match": clip = matchSound; break;
            case "win": clip = winSound; break;
            case "lose": clip = loseSound; break;
            case "button": clip = buttonSound; break;
            case "dock": clip = dockSound; break;
        }
        
        PlayClip(clip);
    }
}