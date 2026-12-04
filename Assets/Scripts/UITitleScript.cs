using UnityEngine;
using UnityEngine.SceneManagement;

public class UITittleScript : MonoBehaviour
{
    public GameObject CreditsPanel;
    public GameObject ControlsPanel;
    
    public void StartGame()
    {
        SceneManager.LoadScene(1);
        Time.timeScale = 1;
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void GoToTitleScreen()
    {
        SceneManager.LoadScene(0);
    }

    public void OpenCredits()
    {
        CreditsPanel.SetActive(true);
    }

    public void CloseCredits()
    {
        CreditsPanel.SetActive(false);
    }

    public void OpenControls()
    {
        ControlsPanel.SetActive(true);
    }

    public void CloseControls()
    {
        ControlsPanel.SetActive(false);
    }
}
