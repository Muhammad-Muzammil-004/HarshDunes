using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections; // Kept for consistency, though no coroutines are used here

public class PlayerAttack2 : MonoBehaviour
{
    [Header("References")]
    public Animator animator;
    private PlayerControls inputActions;

    [Header("Hurtboxes")]
    public GameObject leftHandHurtBox;
    public GameObject rightHandHurtBox;
    public GameObject leftFootHurtBox;
    public GameObject rightFootHurtBox;

    [Header("Combat Settings")]
    public int attackDamage = 5;
    public float inputBufferDuration = 0.25f; // 250ms
    public float comboResetTime = 1.2f;      // resets combo if idle
    public int maxComboStep = 3;
    // public float attackCooldown = 0.3f;  <-- REMOVED

    private int comboStep = 0;
    private bool canAttack = true;
    private float lastAttackTime = 0f;
    private float bufferedAttackTime = -1f;
    // private Coroutine resetComboCoroutine; <-- REMOVED

    void Awake()
    {
        inputActions = new PlayerControls();
    }

    void OnEnable()
    {
        inputActions.Player2.Attack.performed += OnAttack;
        inputActions.Player2.Enable();
    }

    void OnDisable()
    {
        inputActions.Player2.Attack.performed -= OnAttack;
        inputActions.Player2.Disable();
    }

    void Update()
    {
        // Buffered input support
        if (bufferedAttackTime > 0 && Time.time - bufferedAttackTime <= inputBufferDuration)
        {
            if (canAttack)
            {
                Attack();
                bufferedAttackTime = -1f;
            }
        }

        // Auto-reset combo if player waits too long
        // This is still useful! It resets if they stop mid-combo.
        if (comboStep > 0 && Time.time - lastAttackTime > comboResetTime)
        {
            ResetCombo();
        }
    }

    private void OnAttack(InputAction.CallbackContext context)
    {
        if (canAttack)
        {
            Attack();
        }
        else
        {
            // Buffer the input if we can't attack right now
            bufferedAttackTime = Time.time;
        }
    }

    private void Attack()
    {
        comboStep++;
        if (comboStep > maxComboStep)
            comboStep = 1;

        // Prevent new attacks until the animation says it's okay
        canAttack = false;
        lastAttackTime = Time.time;

        animator.SetInteger("ComboIndex", comboStep);
        animator.SetTrigger("Attack");

        // NO MORE COROUTINE!
        // We now rely on Animation Events to set canAttack = true
    }

    // This coroutine is no longer needed
    // private IEnumerator ReenableAttackAfterDelay()
    // {
    //     yield return new WaitForSeconds(attackCooldown);
    //     canAttack = true;
    // }

    // This helper is no longer needed
    // private void StopCoroutineSafe(Coroutine coroutine)
    // {
    //     if (coroutine != null)
    //         StopCoroutine(coroutine);
    // }

    // ========================================================
    // Animation Events (These are now CRITICAL)
    // ========================================================

    // Call this during the attack animation to open the "combo window"
    public void EnableNextAttackWindow() => canAttack = true;

    // Call this at the end of the "combo window" if you want it to be brief
    public void DisableNextAttackWindow() => canAttack = false;

    // Call this on the *last frame* of an attack if it's the end of a combo
    // OR if the combo window has closed.
    public void ResetCombo()
    {
        comboStep = 0;
        animator.SetInteger("ComboIndex", 0);
        canAttack = true; // Always allow starting a new attack
        bufferedAttackTime = -1f; // Clear buffer on reset
    }

    // ========================================================
    // Hurtboxes (These are perfect, use them as Animation Events!)
    // ========================================================
    public void EnableLeftHandHurtBox() { leftHandHurtBox.SetActive(true); SoundManager.instance.PlayWhooshSound(); }
    public void EnableRightHandHurtBox() { rightHandHurtBox.SetActive(true); SoundManager.instance.PlayWhooshSound(); }
    public void EnableLeftFootHurtBox() { leftFootHurtBox.SetActive(true); SoundManager.instance.PlayWhooshSound(); }
    public void EnableRightFootHurtBox() { rightFootHurtBox.SetActive(true); SoundManager.instance.PlayWhooshSound(); }
    public void DisableLeftHandHurtBox() => leftHandHurtBox.SetActive(false);
    public void DisableRightHandHurtBox() => rightHandHurtBox.SetActive(false);
    public void DisableLeftFootHurtBox() => leftFootHurtBox.SetActive(false);
    public void DisableRightFootHurtBox() => rightFootHurtBox.SetActive(false);
}