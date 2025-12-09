using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;

public class InGameUIHandler : MonoBehaviour
{
    public GameObject PauseMenuCanvas;
    public GameObject WinMenuCanvas;
    public GameObject InGameCanvas;

    public GameObject redCanvas;
    public GameObject blueCanvas;

    [SerializeField]
    private TextMeshProUGUI _collectInt;
    [SerializeField]
    private TextMeshProUGUI _collectInt2;

    private PlayerHandler _playerHandler;


    private void Start()
    {
        StartCoroutine(WaitForPlayer());

        redCanvas.SetActive(true);
        blueCanvas.SetActive(false);
    }

    private IEnumerator WaitForPlayer()
    {
        while (_playerHandler == null)
        {
            _playerHandler = FindFirstObjectByType<PlayerHandler>();
            yield return null; // wait 1 frame
        }

        redCanvas.SetActive(true);
        blueCanvas.SetActive(false);
    }

    public void onPausePressed()
    {
        PauseMenuCanvas.SetActive(true);
        WinMenuCanvas.SetActive(false);
        InGameCanvas.SetActive(false);

        _playerHandler.enabled = false;
    }

    public void onContinuePressed()
    {
        WinMenuCanvas.SetActive(false);
        PauseMenuCanvas.SetActive(false);
        InGameCanvas.SetActive(true);

        _playerHandler.enabled = true;
    }

    public void gameOver()
    {
        PauseMenuCanvas.SetActive(false);
        WinMenuCanvas.SetActive(true);
        InGameCanvas.SetActive(false);

    }

    public void selectLevelPressed()
    {
        PauseMenuCanvas.SetActive(false);
        WinMenuCanvas.SetActive(false);
        InGameCanvas.SetActive(false);

    }

    public void onBackPresseed()
    {
        PauseMenuCanvas.SetActive(false);
        WinMenuCanvas.SetActive(true);
        InGameCanvas.SetActive(false);

    }

    public void onSwapPresseed()
    {
        _playerHandler.colorSwap();

        if(_playerHandler.getColor() == 0)
        {
            redCanvas.SetActive(true);
            blueCanvas.SetActive(false);
        }
        else
        {
            redCanvas.SetActive(false);
            blueCanvas.SetActive(true);
        }

    }


    public void mainMenu()
    {
        SceneManager.LoadScene("MainScene");
    }


    private void Update()
    {
        if (_playerHandler != null && _collectInt != null && _collectInt2 != null)
        {
            int collected = _playerHandler.getCollected();
            _collectInt.text = collected.ToString();
            _collectInt2.text = collected.ToString();
        }
    }

}
