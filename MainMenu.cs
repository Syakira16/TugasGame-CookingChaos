using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject mainPanel;
    public GameObject settingPanel;

    public void PlayGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("SampleScene");
    }

    public void OpenTutorial()
    {
        SceneManager.LoadScene("TutorialScene");
    }

    public void OpenSetting()
    {
        mainPanel.SetActive(false);
        settingPanel.SetActive(true);
    }

    public void BackToMenu()
    {
        settingPanel.SetActive(false);
        mainPanel.SetActive(true);
    }


    public void QuitGame()
    {
        Application.Quit();
    }
}
