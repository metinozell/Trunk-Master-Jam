using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class LevelCard : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI levelNumberText;
    public TextMeshProUGUI levelSubtitleText;
    public Image iconImage;
    public Image thumbnailBackground;
    public GameObject[] stars;
    public Image progressBarFill;
    public Button playButton;
    public GameObject lockIcon;
    public Button cardButton;
    
    private int levelNumber;
    private bool isLocked;
    private CanvasGroup canvasGroup;
    private Vector3 originalScale;
    private Vector3 originalPosition;
    
    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
            
        originalScale = transform.localScale;
        originalPosition = transform.localPosition;
        
        if (cardButton == null)
        {
            cardButton = GetComponent<Button>();
            if (cardButton == null)
                cardButton = gameObject.AddComponent<Button>();
        }
    }
    
    public void Initialize(int level, Sprite iconSprite, Color bgColor, int starCount, float progress, bool locked)
    {
        levelNumber = level;
        isLocked = locked;
        
        levelNumberText.text = $"Level {level}";
        
        if (iconImage != null && iconSprite != null)
        {
            iconImage.sprite = iconSprite;
            iconImage.color = Color.white;
        }
        
        thumbnailBackground.color = bgColor;
        
        if (locked)
        {
            levelSubtitleText.text = "🔒 Locked";
            lockIcon.SetActive(true);
            playButton.gameObject.SetActive(false);
            canvasGroup.alpha = 0.6f;
            
            foreach (var star in stars)
                star.SetActive(false);
            
            progressBarFill.fillAmount = 0;
            cardButton.interactable = false;
        }
        else
        {
            levelSubtitleText.text = "✅ Ready To Play";
            lockIcon.SetActive(false);
            playButton.gameObject.SetActive(true);
            playButton.onClick.AddListener(PlayLevel);
            
            for (int i = 0; i < stars.Length; i++)
            {
                stars[i].SetActive(i < starCount);
            }
            
            progressBarFill.fillAmount = progress / 100f;
            cardButton.onClick.AddListener(OnCardClick);
            StartCoroutine(AnimateStars());
        }
    }
    
    void PlayLevel()
    {
        StartCoroutine(PlayButtonAnimation());
    }
    
    IEnumerator PlayButtonAnimation()
    {
        Vector3 originalScale = playButton.transform.localScale;
        
        float elapsed = 0f;
        float duration = 0.1f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            playButton.transform.localScale = Vector3.Lerp(originalScale, originalScale * 0.9f, t);
            yield return null;
        }
        
        elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            playButton.transform.localScale = Vector3.Lerp(originalScale * 0.9f, originalScale, t);
            yield return null;
        }
        
        GameManager.Instance.LoadLevel(levelNumber);
    }
    
    void OnCardClick()
    {
        if (!isLocked)
        {
            StartCoroutine(CardHoverAnimation());
        }
    }
    
    IEnumerator CardHoverAnimation()
    {
        float elapsed = 0f;
        float duration = 0.2f;
        Vector3 targetPos = originalPosition + Vector3.up * 10f;
        Vector3 targetScale = originalScale * 1.03f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = 1f - Mathf.Pow(1f - elapsed / duration, 3f);
            transform.localPosition = Vector3.Lerp(originalPosition, targetPos, t);
            transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
            yield return null;
        }
        
        elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.localPosition = Vector3.Lerp(targetPos, originalPosition, t);
            transform.localScale = Vector3.Lerp(targetScale, originalScale, t);
            yield return null;
        }
        
        transform.localPosition = originalPosition;
        transform.localScale = originalScale;
    }
    
    IEnumerator AnimateStars()
    {
        WaitForSeconds waitBetweenStars = new WaitForSeconds(0.2f);
        WaitForSeconds waitLoop = new WaitForSeconds(1.5f); 
        while (true)
        {
                        if (!gameObject.activeInHierarchy) 
            {
                yield return null;
                continue;
            }

            foreach (var star in stars)
            {
                if (star.activeSelf)
                {
                    StartCoroutine(StarTwinkle(star.transform));
                    yield return waitBetweenStars;
                }
            }
            yield return waitLoop;
        }
    }
    
    IEnumerator StarTwinkle(Transform star)
    {
        Vector3 originalScale = star.localScale;
        
        float elapsed = 0f;
        float duration = 0.25f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            star.localScale = Vector3.Lerp(originalScale, originalScale * 1.3f, t);
            star.Rotate(0, 0, 180f * Time.deltaTime);
            yield return null;
        }
        
        elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            star.localScale = Vector3.Lerp(originalScale * 1.3f, originalScale, t);
            star.Rotate(0, 0, 180f * Time.deltaTime);
            yield return null;
        }
        
        star.localScale = originalScale;
    }
}