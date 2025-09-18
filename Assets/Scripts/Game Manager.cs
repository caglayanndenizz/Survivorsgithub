using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public float gameTime;
    public bool gameActive;



    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this);
        }
        else
        {
            instance = this;
        }
    }

    void Start()
    {
        gameActive = true;
    }

    void Update()
    {
        if (gameActive)
        {
            gameTime += Time.deltaTime; //game time is equal to real time.
            UIController.instance.UpdateTimer(gameTime); //It updates the timer in every second.
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
            {
                Pause();
            }
        }

    }

    public void GameOver()
    {
        gameActive = false;
        UIController.instance.gameOverPanel.SetActive(true); //activates game over panel.
        StartCoroutine(ShowGameOverScreen());
    }
    IEnumerator ShowGameOverScreen()
    {
        yield return new WaitForSeconds(1.5f);
        AudioController.instance.PlaySound(AudioController.instance.gameOver);
    }

    public void Restart()
    {
        SceneManager.LoadScene("Game");

    }

    public void Pause()
    {
       if (UIController.instance.pausePanel.activeSelf == false && UIController.instance.gameOverPanel.activeSelf == false) // If both pause panel and the game over panel is deactive
                                                                    
       {
            UIController.instance.pausePanel.SetActive(true); // It activates the pause panel.
            Time.timeScale = 0f; // This code block does the actual pausing.
            AudioController.instance.PlaySound(AudioController.instance.pause);
            
       }
       else
       {
            UIController.instance.pausePanel.SetActive(false); // It deactivates the pause panel.
            Time.timeScale = 1f; // The game continues on its normal speed.
            AudioController.instance.PlaySound(AudioController.instance.unpause);


        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene("Main Menu");
        Time.timeScale = 1f;
    }
}
