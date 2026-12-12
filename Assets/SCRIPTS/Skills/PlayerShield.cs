using UnityEngine;

public class PlayerShield : MonoBehaviour
{
    public PlayerEnergy energy;
    public float shieldEnergyCost = 30f;
    public float shieldDuration = 2f;

    // A visible shield object (shown/hidden), instead of tinting the character's own sprite.
    public GameObject shieldVisual;

    // Raising the shield shoves nearby enemies away.
    public float pushRadius = 2.5f;
    public float pushDistance = 1.5f;

    public bool IsShielded { get; private set; }

    public float TimeLeft => IsShielded ? shieldTimer : 0f;

    private float shieldTimer;
    private PlayerWalkAnimator walkAnimator;

    void Start()
    {
        walkAnimator = GetComponent<PlayerWalkAnimator>();

        if (shieldVisual != null)
        {
            shieldVisual.SetActive(false);
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;   // loading screen is up

        if (IsShielded)
        {
            shieldTimer -= Time.deltaTime;

            if (shieldTimer <= 0f)
            {
                DeactivateShield();
            }
        }

        if (Input.GetKeyDown(KeyCode.E) && !IsShielded && energy != null && energy.TrySpend(shieldEnergyCost))
        {
            ActivateShield();
        }
    }

    private void ActivateShield()
    {
        IsShielded = true;
        shieldTimer = shieldDuration;
        HeroHUD.SkillUsed(KeyCode.E);
        PushEnemiesAway();

        // Kalasag element: fire / ice / lightning / poison / earth burst around the hero.
        PlayerGear gear = GetComponent<PlayerGear>();
        if (gear != null) ElementFX.ShieldNova(this, gear.ElementOf(GearSlot.Shield));
        energy.SetRegenPaused(true);

        if (shieldVisual != null)
        {
            shieldVisual.SetActive(true);
        }

        if (walkAnimator != null)
        {
            walkAnimator.SetShieldLifted(true);
        }

        // Warrior sprite: hold the "Guard" pose while the shield is up.
        HeroSpriteAnimator heroSprite = GetComponentInChildren<HeroSpriteAnimator>();
        if (heroSprite != null) heroSprite.PlaySkill();
    }

    private void PushEnemiesAway()
    {
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, pushRadius))
        {
            if (!hit.CompareTag("Enemy")) continue;

            Vector3 away = hit.transform.position - transform.position;
            away.z = 0f;
            if (away.sqrMagnitude < 0.001f) away = Vector3.right;
            hit.transform.position += away.normalized * pushDistance;
        }
    }

    private void DeactivateShield()
    {
        IsShielded = false;
        energy.SetRegenPaused(false);

        if (shieldVisual != null)
        {
            shieldVisual.SetActive(false);
        }

        if (walkAnimator != null)
        {
            walkAnimator.SetShieldLifted(false);
        }
    }
}
