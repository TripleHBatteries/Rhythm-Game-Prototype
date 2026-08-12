using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttons : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject songSelection;

    void Start()
    {
        mainMenu.SetActive(true);
        songSelection.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Back();
        }
    }

    public void Begin()
    {
        mainMenu.SetActive(false);
        songSelection.SetActive(true);
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void StartMagicClock()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MagicClock");
    }

    public void StartApple()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Apple");
    }

    public void Back()
    {
        mainMenu.SetActive(true);
        songSelection.SetActive(false);
    }
}
