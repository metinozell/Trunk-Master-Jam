using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class LoadingManager : MonoBehaviour
{
    public Slider loadingSlider;
    public Button continueButton;     
        private AsyncOperation loadingOperation; 

    void Start()
    {
                if (continueButton != null)
            continueButton.gameObject.SetActive(false);
    }

        public void UpdateProgress(float progress)
    {
        if (loadingSlider != null)
        {
            loadingSlider.value = progress;
        }
    }

        public void AllowSceneActivation(AsyncOperation operation)
    {
        loadingOperation = operation;
        
                if (loadingSlider != null)
            loadingSlider.value = 1f;

                if (continueButton != null)
        {
            continueButton.gameObject.SetActive(true);
            continueButton.onClick.AddListener(OnContinueClicked);
        }
        else
        {
                        OnContinueClicked(); 
        }
    }
    
        private void OnContinueClicked()
    {
        if (loadingOperation != null)
        {
            loadingOperation.allowSceneActivation = true;         }
    }
}