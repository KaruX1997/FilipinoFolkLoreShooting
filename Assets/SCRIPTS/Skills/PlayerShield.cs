using UnityEngine;

public class PlayerShield : MonoBehaviour
{
    public PlayerEnergy energy;
    public float shieldEnergyCost = 30f;
    public float shieldDuration = 2f;

    // A visible shield object (shown/hidden), instead of tinting the character's own sprite.
    public GameObject shieldVisual;

    public bool IsShielded { get; private set; }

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
        energy.SetRegenPaused(true);

        if (shieldVisual != null)
        {
            shieldVisual.SetActive(true);
        }

        if (walkAnimator != null)
        {
            walkAnimator.SetShieldLifted(true);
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
