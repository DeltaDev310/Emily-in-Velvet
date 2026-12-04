using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    public Animator animator;

    private float x;
    private float y;
    private bool moving;
    public bool canMove = true;

    private Vector2 inputDirection;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!canMove)
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("Moving", false);
            return;
        }

        // Get input from the player
        x = Input.GetAxisRaw("Horizontal");
        y = Input.GetAxisRaw("Vertical");

        inputDirection = new Vector2(x, y).normalized;
        AnimateMovement();
    }

    void FixedUpdate()
    {
        // Move the player
        rb.linearVelocity = canMove ? inputDirection * moveSpeed : Vector2.zero;
    }

    void AnimateMovement()
    {
        moving = inputDirection.sqrMagnitude > 0.01f;

        if (moving)
        {
            animator.SetFloat("X", x);
            animator.SetFloat("Y", y);
        }
        animator.SetBool("Moving", moving);
    }
}
