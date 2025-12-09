using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

public class MainUIHandler : MonoBehaviour
{
    public GameObject MainMenuCanvas;
    public GameObject selectLevelCanvas;
    public GameObject tutorialCanvas;

    void Start()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem));
            eventSystem.AddComponent<InputSystemUIInputModule>(); // if using the New Input System
        }

        MainMenuCanvas.SetActive(true);
        selectLevelCanvas.SetActive(false);
        tutorialCanvas.SetActive(false);
    }


    public void OnStartPressed()
    {
        SceneManager.LoadScene("Level1Scene"); // exact name of your game scene
    
    }

    public void OnLevel1Pressed()
    {
        SceneManager.LoadScene("Level1Scene"); // Level1 loads
    }

    public void OnLevel2Pressed()                                                  
    {
        SceneManager.LoadScene("Level2Scene"); // Level2 loads
    }

    public void selectLevelPressed()
    {
        MainMenuCanvas.SetActive(false);
        selectLevelCanvas.SetActive(true);
        tutorialCanvas.SetActive(false);

    }

    public void onBackPresseed()
    {
        MainMenuCanvas.SetActive(true);
        selectLevelCanvas.SetActive(false);
        tutorialCanvas.SetActive(false);

    }

    public void onTutorialPressed()
    {
        MainMenuCanvas.SetActive(false);
        selectLevelCanvas.SetActive(false);
        tutorialCanvas.SetActive(true);

    }

    public void onSettingPressed()
    {
        MainMenuCanvas.SetActive(false);
        selectLevelCanvas.SetActive(false);
        tutorialCanvas.SetActive(false);
    }

}
