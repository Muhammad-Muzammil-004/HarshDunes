//==============================================================
// HealthSystem
// HealthSystem.Instance.TakeDamage (float Damage);
// HealthSystem.Instance.HealDamage (float Heal);
// HealthSystem.Instance.UseMana (float Mana);
// HealthSystem.Instance.RestoreMana (float Mana);
// Attach to the Hero.
//==============================================================

using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System.Xml.Serialization;


public class HealthSystem : MonoBehaviour
{
    public static HealthSystem Instance;

    public Image currentHealthBar;
    public Image currentHealthGlobe;
    public Text healthText;
    public float hitPoint = 100f;
    public float maxHitPoint = 100f;

    public Image currentManaBar;
    public Image currentManaGlobe;
    public Text manaText;
    public float manaPoint = 100f;
    public float maxManaPoint = 100f;

    //==============================================================
    // Regenerate Health & Mana
    //==============================================================
    public bool statsCanChange = true; // Set to true to enable depletion/regen

    [Header("Stat Change Logic")]
    public float manaDepletionRate = 0.5f; // Amount of mana to lose per interval
    public float healthRegenRate = 1.0f; // Amount of health to gain per interval
    public float healthRegenManaThreshold = 80f; // Mana must be above this to regen health

    private float timeleft = 0.0f;  // Left time for current interval
    public float statUpdateInterval = 1f; // How often to apply depletion/regen

    public bool GodMode;

    public Animator animator;
    [SerializeField] GameObject hitVFX;
    [SerializeField] GameObject ragdoll;

    //==============================================================
    // Awake
    //==============================================================
    void Awake()
    {
        Instance = this;
    }

    //==============================================================
    // Start
    //==============================================================
    void Start()
    {
        UpdateGraphics();
        timeleft = statUpdateInterval;
    }

    //==============================================================
    // Update
    //==============================================================
    void Update()
    {
        if (statsCanChange)
            Regen();
    }

    //==============================================================
    // Regenerate Health & Mana (Now Deplete/Regen)
    //==============================================================
    private void Regen()
    {
        timeleft -= Time.deltaTime;

        if (timeleft <= 0.0) // Interval ended - update health & mana and start new interval
        {
            // Debug mode
            if (GodMode)
            {
                HealDamage(maxHitPoint);
                RestoreMana(maxManaPoint);
            }
            else
            {
                // --- NEW LOGIC ---

                // 1. Mana always depletes
                UseMana(manaDepletionRate);

                // 2. Health regenerates only if mana is high enough
                if (manaPoint > healthRegenManaThreshold)
                {
                    HealDamage(healthRegenRate);
                }
                // --- END NEW LOGIC ---
            }

            UpdateGraphics();

            timeleft = statUpdateInterval;
        }
    }

    //==============================================================
    // Health Logic
    //==============================================================
    private void UpdateHealthBar()
    {
        float ratio = hitPoint / maxHitPoint;
        if (currentHealthBar != null)
            currentHealthBar.rectTransform.localPosition = new Vector3(currentHealthBar.rectTransform.rect.width * ratio - currentHealthBar.rectTransform.rect.width, 0, 0);
        if (healthText != null)
            healthText.text = hitPoint.ToString("0") + "/" + maxHitPoint.ToString("0");
    }

    private void UpdateHealthGlobe()
    {
        float ratio = hitPoint / maxHitPoint;
        if (currentHealthGlobe != null)
            currentHealthGlobe.rectTransform.localPosition = new Vector3(0, currentHealthGlobe.rectTransform.rect.height * ratio - currentHealthGlobe.rectTransform.rect.height, 0);
        if (healthText != null)
            healthText.text = hitPoint.ToString("0") + "/" + maxHitPoint.ToString("0");
    }

    public void TakeDamage(float Damage)
    {
        hitPoint -= Damage;
        if (CameraShake.Instance != null)
            CameraShake.Instance.ShakeCamera(2f, 0.2f);

        if (animator != null)
            animator.SetTrigger("damage");

        if (hitPoint < 1)
        {
            hitPoint = 0;
            Die();
        }

        UpdateGraphics();
        //StartCoroutine(PlayerHurts());
    }

    public void HealDamage(float Heal)
    {
        hitPoint += Heal;
        if (hitPoint > maxHitPoint)
            hitPoint = maxHitPoint;

        UpdateGraphics();
    }
    public void SetMaxHealth(float max)
    {
        maxHitPoint += (int)(maxHitPoint * max / 100);

        UpdateGraphics();
    }

    //==============================================================
    // Mana Logic
    //==============================================================
    private void UpdateManaBar()
    {
        float ratio = manaPoint / maxManaPoint;
        if (currentManaBar != null)
            currentManaBar.rectTransform.localPosition = new Vector3(currentManaBar.rectTransform.rect.width * ratio - currentManaBar.rectTransform.rect.width, 0, 0);
        if (manaText != null)
            manaText.text = manaPoint.ToString("0") + "/" + maxManaPoint.ToString("0");
    }

    private void UpdateManaGlobe()
    {
        float ratio = manaPoint / maxManaPoint;
        if (currentManaGlobe != null)
            currentManaGlobe.rectTransform.localPosition = new Vector3(0, currentManaGlobe.rectTransform.rect.height * ratio - currentManaGlobe.rectTransform.rect.height, 0);
        if (manaText != null)
            manaText.text = manaPoint.ToString("0") + "/" + maxManaPoint.ToString("0");
    }

    public void UseMana(float Mana)
    {
        manaPoint -= Mana;
        if (manaPoint < 0) // Allow mana to go to zero
            manaPoint = 0;

        UpdateGraphics();
    }

    public void RestoreMana(float Mana)
    {
        manaPoint += Mana;
        if (manaPoint > maxManaPoint)
            manaPoint = maxManaPoint;

        UpdateGraphics();
    }
    public void SetMaxMana(float max)
    {
        maxManaPoint += (int)(maxManaPoint * max / 100);

        UpdateGraphics();
    }

    //==============================================================
    // Update all Bars & Globes UI graphics
    //==============================================================
    private void UpdateGraphics()
    {
        UpdateHealthBar();
        UpdateHealthGlobe();
        UpdateManaBar();
        UpdateManaGlobe();
    }

    //==============================================================
    // Coroutine Player Hurts
    //==============================================================
    IEnumerator PlayerHurts()
    {
        // Player gets hurt. Do stuff.. play anim, sound..

        if (PopupText.Instance != null)
            PopupText.Instance.Popup("Ouch!", 1f, 1f); // Demo stuff!

        if (hitPoint < 1) // Health is Zero!!
        {
            yield return StartCoroutine(PlayerDied()); // Hero is Dead
        }

        else
            yield return null;
    }

    //==============================================================
    // Hero is dead
    //==============================================================
    IEnumerator PlayerDied()
    {
        // Player is dead. Do stuff.. play anim, sound..
        if (PopupText.Instance != null)
            PopupText.Instance.Popup("You have died!", 1f, 1f); // Demo stuff!

        yield return null;
    }

    public void HitVFX(Vector3 hitPosition)
    {
        GameObject hit = Instantiate(hitVFX, hitPosition, Quaternion.identity);
        Destroy(hit, 3f);
    }

    public void Die()
    {
        if (ragdoll != null)
            Instantiate(ragdoll, transform.position, transform.rotation);

        Destroy(gameObject);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}