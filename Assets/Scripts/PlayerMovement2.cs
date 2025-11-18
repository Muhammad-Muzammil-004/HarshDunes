using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement2 : MonoBehaviour
{
    private PlayerControls controls;
    private Vector2 moveInput;
    public CharacterController controller;
    public Animator animator;

    [Header("Player Movement")]
    public float moveSpeed = 5f;
    public float gravity = -9.81f;
    public float jumpHeight = 2f;
    private Vector3 velocity;
    public bool isCrouching = false;
    public bool isJumping;
    public bool isMovingForward;

    [Header("Dash Settings")]
    public float dashDistance = 5f;
    public float dashDuration = 0.15f;     // time dash lasts
    public float dashCooldown = 1f;        // cooldown between dashes
    private bool isDashing = false;
    private bool canDash = true;

    [Header("References")]
    public Transform otherPlayer; // assign Player 2 in Inspector
    public float minDistance = 1.2f; // how close they can get before stopping


    private void Awake()
    {
        controls = new PlayerControls();

        controls.Player2.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        controls.Player2.Move.canceled += ctx => moveInput = Vector2.zero;

        controls.Player2.Jump.performed += ctx => Jump();
        controls.Player2.Crouch.performed += ctx => StartCrouch();
        controls.Player2.Crouch.canceled += ctx => StopCrouch();
        controls.Player2.Dash.performed += ctx => TryDash(); // new dash input
    }

    private void OnEnable() => controls.Player2.Enable();
    private void OnDisable() => controls.Player2.Disable();

    private void Update()
    {
        if (isDashing) return; // skip normal movement while dashing

        // Horizontal movement only (X-axis)
        Vector3 move = new Vector3(moveInput.x, 0, 0);

        // --- Prevent crossing each other ---
        if (otherPlayer != null)
        {
            float distance = Mathf.Abs(transform.position.x - otherPlayer.position.x);

            // Moving right and other player is on the right side
            if (move.x > 0 && transform.position.x < otherPlayer.position.x && distance < minDistance)
                move.x = 0;

            // Moving left and other player is on the left side
            if (move.x < 0 && transform.position.x > otherPlayer.position.x && distance < minDistance)
                move.x = 0;
        }

        controller.Move(move * moveSpeed * Time.deltaTime);

        // --- Animation logic ---
        if (move.x > 0)
        {
            animator.SetBool("WalkingForward", true);
            animator.SetBool("WalkingBackward", false);
        }
        else if (move.x < 0)
        {
            animator.SetBool("WalkingBackward", true);
            animator.SetBool("WalkingForward", false);
        }
        else
        {
            animator.SetBool("WalkingForward", false);
            animator.SetBool("WalkingBackward", false);
        }

        // --- Gravity ---
        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f; // keep grounded

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // Keep player on Z=0 plane
        Vector3 pos = transform.position;
        pos.z = 0.0f;
        transform.position = pos;
    }


    private void Jump()
    {
        if (controller.isGrounded && !isCrouching)
        {
            animator.SetTrigger("Jump");
            //velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    void OnJumpStart()
    {
        velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }

    private void StartCrouch()
    {
        if (controller.isGrounded)
        {
            isCrouching = true;
            controller.height = 1.0f;
            controller.center = new Vector3(0, 0.5f, 0);
        }
    }

    private void StopCrouch()
    {
        isCrouching = false;
        controller.height = 2.0f;
        controller.center = new Vector3(0, 1f, 0);
    }

    private void TryDash()
    {
        if (!canDash || isDashing) return;

        float direction = 0;

        // Dash direction: based on input, fallback to facing direction
        if (moveInput.x > 0)
            direction = 1;
        else if (moveInput.x < 0)
            direction = -1;
        else
            direction = transform.localScale.x >= 0 ? 1 : -1;

        StartCoroutine(Dash(direction));
    }

    private System.Collections.IEnumerator Dash(float direction)
    {
        isDashing = true;
        canDash = false;
        animator.SetTrigger("Dash");

        float startTime = Time.time;

        while (Time.time < startTime + dashDuration)
        {
            Vector3 dashMove = Vector3.right * direction * (dashDistance / dashDuration) * Time.deltaTime;

            if (otherPlayer != null)
            {
                float distance = Mathf.Abs(transform.position.x - otherPlayer.position.x);

                // Check if dash would move into the other player's space
                if (direction > 0 && transform.position.x < otherPlayer.position.x && distance < minDistance)
                    break;

                if (direction < 0 && transform.position.x > otherPlayer.position.x && distance < minDistance)
                    break;
            }

            controller.Move(dashMove);
            yield return null;
        }

        isDashing = false;
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }
}
