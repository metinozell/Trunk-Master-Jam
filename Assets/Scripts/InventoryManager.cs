using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public Button backButton;
    
    void Start()
    {
        if (backButton != null)
            backButton.onClick.AddListener(BackToMenu);
    }
    
    void BackToMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}
