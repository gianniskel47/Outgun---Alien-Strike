using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.Audio;

public class PlayerMovement : MonoBehaviour
{
    PlayerControls controls;
    float direction = 0;
    public float speed = 400;
    bool isFacingRight = true;

    public float jumpForce = 5;
    bool isGrounded;
    public Transform groundCheck;
    public LayerMask groundLayer;

    public Rigidbody2D playerRB;
    AnimationController animationController;
    PlayerSfxController playerSfxController;

    bool wasGrounded = true;

    private void Awake()
    {
        animationController = GetComponentInChildren<AnimationController>();
        playerSfxController = GetComponentInChildren<PlayerSfxController>();

        controls = new PlayerControls();
        controls.Enable();

        controls.BasicControls.Move.performed += ctx =>
        {
            direction = ctx.ReadValue<float>();
        };

        controls.BasicControls.Move.canceled += ctx =>
        {
            direction = 0;
        };

        controls.BasicControls.Jump.performed += ctx => Jump();
    }

    void FixedUpdate()
    {
        wasGrounded = isGrounded;
        // Ground check
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);

        // Detect jump and land sounds
        if (!wasGrounded && isGrounded) // just landed
        {
            playerSfxController.PlayLandSound();
        }
        else if (wasGrounded && !isGrounded) // just jumped
        {
            playerSfxController.PlayJumpSound();
        }

        // Movement
        playerRB.linearVelocity = new Vector2(direction * speed, playerRB.linearVelocity.y);

        // Flip player if needed
        if ((isFacingRight && direction < 0) || (!isFacingRight && direction > 0))
        {
            Flip();
        }

        animationController.UpdateAnimatorParams(playerRB.linearVelocity.x, playerRB.linearVelocity.y, isGrounded);
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        transform.localScale = new Vector2(transform.localScale.x * -1, transform.localScale.y);
    }

    void Jump()
    {
        if (isGrounded)
        {
            playerRB.linearVelocity = new Vector2(playerRB.linearVelocity.x, jumpForce);
        }
    }
}
