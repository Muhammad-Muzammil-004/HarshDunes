using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class PlayerDamage2 : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    private int currentHealth;

    [Header("UI References")]
    public TextMeshProUGUI healthText; // Assign your "XXXXXXXXXX" text object here

    [Header("References")]
    public Animator animator;
    public CharacterController controller;

    [Header("Hit Reaction")]
    public float hitPushForce = 2f;
    public float invincibleTime = 0.3f;
    public float hitStopTime = 0.08f;

    [Header("Comic Effect Settings")]
    public List<GameObject> comicEffects;
    public int hitsBeforeEffect = 3;
    public float effectCameraOffset = 0.2f;

    private bool isInvincible = false;
    private bool isDead = false;
    private int hitCounter = 0;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("HurtBoxP1"))
        {
            GameObject attacker = other.transform.root.gameObject;
            if (attacker == gameObject) return;
            Debug.Log("Trigger Entered");

            int damage = 5;
            SoundManager.instance.PlayHitSound();
            TakeDamage(damage, attacker, other.ClosestPoint(transform.position));
        }
    }

    public void TakeDamage(int damage, GameObject attacker, Vector3 hitPoint)
    {
        CinemachineShake.Instance.ShakeCamera(2f, 1.0f);
        if (isInvincible) return;

        currentHealth -= damage;
        hitCounter++;
        currentHealth = Mathf.Max(currentHealth, 0); // prevent going negative
        Debug.Log($"{gameObject.name} took {damage} damage! Remaining health: {currentHealth}");

        UpdateHealthUI();

        if (currentHealth > 0)
        {
            animator.SetTrigger("Hit");
            StartCoroutine(HitStopAndReaction(attacker.transform, hitPoint));
        }
        else
        {
            Die();
        }
    }

    private void UpdateHealthUI()
    {
        if (healthText == null) return;

        int xCount = Mathf.CeilToInt((float)currentHealth / 10f); // 100 HP = 10 Xs, 50 HP = 5 Xs, etc.
        healthText.text = new string('X', xCount);
    }

    private IEnumerator HitStopAndReaction(Transform attacker, Vector3 hitPoint)
    {
        isInvincible = true;

        float originalTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(hitStopTime);
        Time.timeScale = originalTimeScale;

        Vector3 pushDir = (transform.position - attacker.position).normalized;
        StartCoroutine(ApplyKnockback(pushDir));

        if (comicEffects != null && comicEffects.Count > 0 && hitCounter % hitsBeforeEffect == 0)
            SpawnComicEffect(hitPoint);

        yield return new WaitForSecondsRealtime(invincibleTime);
        isInvincible = false;
    }

    private void SpawnComicEffect(Vector3 hitPoint)
    {
        if (comicEffects == null || comicEffects.Count == 0) return;

        GameObject chosenEffect = comicEffects[Random.Range(0, comicEffects.Count)];
        if (!chosenEffect) return;

        Vector3 spawnPos = hitPoint;
        if (Camera.main != null)
        {
            Vector3 cameraDir = (Camera.main.transform.position - hitPoint).normalized;
            spawnPos -= cameraDir * effectCameraOffset;
        }

        GameObject effect = Instantiate(chosenEffect, spawnPos, Quaternion.identity);
        effect.transform.LookAt(Camera.main.transform);
    }

    private IEnumerator ApplyKnockback(Vector3 direction)
    {
        float knockbackTime = 0.15f;
        float timer = 0f;

        while (timer < knockbackTime)
        {
            controller.Move(direction * hitPushForce * Time.deltaTime);
            timer += Time.deltaTime;
            yield return null;
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;
        animator.SetTrigger("KO");
        GetComponent<PlayerAttack2>().enabled = false;
        GetComponent<PlayerMovement2>().enabled = false;
        GameManager.instance.PlayerWins("Player 1");
    }
}
