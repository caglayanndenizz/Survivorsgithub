
using UnityEngine;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;


    Rigidbody2D rb;
    [SerializeField] private float moveSpeed;
    public Vector3 playerMoveDirection;
    [SerializeField] private Animator animator;

    public float playerMaxHealth;
    public float playerHealth;

    private bool isImmune;
    [SerializeField] private float immunityDuration;
    [SerializeField] private float immunityTimer;

    public int experience;
    public int currentLevel;
    public int maxLevel;
    public List<int> playerLevels;

    public  Weapon activeWeapon;

    
    private void Awake()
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

        for (int i = playerLevels.Count; i < maxLevel; i++)
        {
            playerLevels.Add(Mathf.CeilToInt(playerLevels[playerLevels.Count - 1] * 1.1f) + 15);
        }
        rb = GetComponent<Rigidbody2D>();
        playerHealth = playerMaxHealth;
        UIController.instance.UpdateHealthSlider();
        UIController.instance.UpdateExperienceSlider();
    }

    void Update()
    {
        float InputX = Input.GetAxisRaw("Horizontal");
        float InputY = Input.GetAxisRaw("Vertical");
        playerMoveDirection = new Vector3(InputX, InputY).normalized;

        animator.SetFloat("MoveX", InputX);
        animator.SetFloat("MoveY", InputY);

        if (playerMoveDirection == Vector3.zero)
        {
            animator.SetBool("moving", false);

        }
        else
        {
            animator.SetBool("moving", true);
        }
        
        if (immunityTimer > 0)
        {
            immunityTimer -=Time.deltaTime;
        }
        else
        {
            isImmune = false;
        }

    }
    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(playerMoveDirection.x * moveSpeed, playerMoveDirection.y * moveSpeed);
    }

    public void TakeDamage(float damage)
    {
        if (!isImmune)
        {
            isImmune = true;
            immunityTimer = immunityDuration;
            playerHealth -= damage;
            UIController.instance.UpdateHealthSlider();
            if (playerHealth <= 0)
            {
                gameObject.SetActive(false);
                GameManager.instance.GameOver();
            }
        }
        
    }

    public void GetExperience(int experienceToGet)
    {
        experience += experienceToGet;
        UIController.instance.UpdateExperienceSlider();
        if (experience >= playerLevels[currentLevel - 1])
        {
            LevelUp();
        }
    }


    public void LevelUp()
    {
        experience -= playerLevels[currentLevel - 1];
        currentLevel++;
        UIController.instance.UpdateExperienceSlider();
        UIController.instance.LevelUpPanelOpen();
        UIController.instance.levelUpButtons[0].ActivateButton(activeWeapon);
    }

   
}
