using UnityEngine;

public class Enemy : MonoBehaviour
{



    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Rigidbody2D rb;


    [SerializeField] private float moveSpeed;
    [SerializeField] private float damage;
    [SerializeField] private float health;
    [SerializeField] private int experienceToGive;
    [SerializeField] private float pushTime;

    private float pushCounter;
    private Vector3 direction;





    [SerializeField] private GameObject destroyEffect;


    void FixedUpdate()
    {
        if (PlayerController.instance.gameObject.activeSelf)
        {
            if (PlayerController.instance.transform.position.x > transform.position.x)
            {
                spriteRenderer.flipX = true;
            }
            else
            {
                spriteRenderer.flipX = false;
            }

            //push back
            if (pushCounter > 0)
            {
                pushCounter -= Time.deltaTime;
                if (moveSpeed > 0)
                {
                    moveSpeed = -moveSpeed;
                }
                if (pushCounter < 0)
                {
                    moveSpeed = Mathf.Abs(moveSpeed);
                }
            }

            //move towards the player
            direction = (PlayerController.instance.transform.position - transform.position).normalized;

            rb.linearVelocity = new Vector2(direction.x * moveSpeed, direction.y * moveSpeed);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
        //face the player
        
    }
    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController.instance.TakeDamage(damage);
            
        }
    }
    
    public void TakeDamage(float damage)
    {
        health -= damage;
        DamageNumberController.instance.CreateNumber(damage, transform.position);

        pushCounter = pushTime;
        if (health <= 0)
        {
            
            Destroy(gameObject);
            Instantiate(destroyEffect, transform.position, transform.rotation);
            PlayerController.instance.GetExperience(experienceToGive);
            AudioController.instance.ModifiedPlaySound(AudioController.instance.enemyDie);
        }
        
    }
}
