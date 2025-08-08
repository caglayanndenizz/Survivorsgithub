using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField] private float moveSpeed;
    public Vector3 playerMoveDirection;
    [SerializeField] private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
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
        

    }
    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(playerMoveDirection.x * moveSpeed, playerMoveDirection.y * moveSpeed);
    }
}
