using UnityEngine;

public class AnimationController : MonoBehaviour
{
    [SerializeField] PlayerSfxController playerSfxController;

    Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void UpdateAnimatorParams(float velocityX, float velocityY, bool isGrounded)
    {
        animator.SetFloat("xVelocity", Mathf.Abs(velocityX));
        animator.SetFloat("yVelocity", velocityY);
        animator.SetBool("isJumping", !isGrounded);
    }

    // animation event on walking
    public void WalkSound()
    {
        playerSfxController.PlayFootstep();
    }
}
