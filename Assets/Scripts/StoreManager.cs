using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class StoreManager : MonoBehaviour
{
    [Header("UI Elements")]
    public Button backButton;
    public TextMeshProUGUI coinsText;
    public Image heartIcon;
    public Image heartIcon10;
    
    [Header("Heart Packages")]
    public Button hearts5Button;
    public Button hearts10Button;
    
    void Start()
    {

        coinsText = GameObject.Find("CoinsText").GetComponent<TextMeshProUGUI>();
        UpdateUI();
        
        if (backButton != null)
            backButton.onClick.AddListener(BackToMenu);
            
        if (hearts5Button != null)
            hearts5Button.onClick.AddListener(() => BuyHearts(5, 100));

        if (hearts10Button != null)
            hearts10Button.onClick.AddListener(() => BuyHearts(10, 180));

        if (heartIcon != null)
        {
            StartCoroutine(AnimateHeartbeat());
        }
        if (heartIcon10 != null)
        {
            StartCoroutine(AnimateHeartbeat10());
        }
    }
    
    void UpdateUI()
    {
        if (coinsText != null)
            coinsText.text = "Coins: " + GameManager.Instance.GetCoins().ToString();
    }

    void BuyHearts(int amount, int price)
    {
        if (GameManager.Instance.SpendCoins(price))
        {
            GameManager.Instance.AddHearts(amount);
            AudioManager audioManager = FindObjectOfType<AudioManager>();
            if (audioManager != null)
            {
                audioManager.PlayClip(audioManager.winSound);
            }
            UpdateUI();
            Debug.Log($"✅ {amount} kalp satın alındı!");
        }
        else
        {
            Debug.Log("❌ Yetersiz coin!");
        }
    }

    private IEnumerator AnimateHeartbeat()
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
    private IEnumerator AnimateHeartbeat10()
    {
        if (heartIcon10 == null) yield break;
        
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
                heartIcon10.transform.localScale = Vector3.Lerp(startScale, endScale, t);
                yield return null;
            }
            
            elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                heartIcon10.transform.localScale = Vector3.Lerp(endScale, startScale, t);
                yield return null;
            }
            
            yield return new WaitForSeconds(1.2f);
        }
    }
    
    void BackToMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}