using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class UIController : MonoBehaviour
{
    public static UIController instance;
    [SerializeField] private Slider playerHealthSlider;
    [SerializeField] private TMP_Text healthText;

    [SerializeField] private Slider playerExperienceSlider;
    [SerializeField] private TMP_Text experienceText;


    public GameObject gameOverPanel;
    public GameObject pausePanel;
    public GameObject levelUpPanel;
    [SerializeField] private TMP_Text timerText;

    public LevelUpButton[] levelUpButtons;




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

    public void UpdateHealthSlider()
    {
        playerHealthSlider.maxValue = PlayerController.instance.playerMaxHealth;
        playerHealthSlider.value = PlayerController.instance.playerHealth;
        healthText.text = playerHealthSlider.value + " / " + playerHealthSlider.maxValue;
    }

    public void UpdateExperienceSlider()
    {
        playerExperienceSlider.maxValue = PlayerController.instance.playerLevels[PlayerController.instance.currentLevel - 1];
        playerExperienceSlider.value = PlayerController.instance.experience;
        experienceText.text = playerExperienceSlider.value + " / " + playerExperienceSlider.maxValue;

       
    }

    public void UpdateTimer(float timer)
    {
        float min = Mathf.FloorToInt(timer / 60f); // mathf.floortoint == rounds the integer to its base line. 3.7 ----> 4 etc.
        float sec = Mathf.FloorToInt(timer % 60f);   // if 60 secs has passed the code divides that number by 60 and types how many minutes has passed and if that number has 61 seconds
                                                       // have passed than the code types the remainder as seconds.


        timerText.text = min + ":" + sec.ToString("00"); // .ToString method is used when we try to convert numeral values in " " string writing.
    }


    public void LevelUpPanelOpen()
    {
        levelUpPanel.SetActive(true);
        Time.timeScale = 0f;
    }
    public void LevelUpPanelClose()
    {
        levelUpPanel.SetActive(false);
        Time.timeScale = 1f;
    }
}
