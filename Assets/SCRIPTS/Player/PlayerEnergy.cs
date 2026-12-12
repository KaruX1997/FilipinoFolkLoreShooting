using UnityEngine;

public class PlayerEnergy : MonoBehaviour
{
    public float maxEnergy = 100f;
    public float currentEnergy;
    // 0 = energy never refills by itself; it comes from enemy drops and potions.
    public float energyRegenRate = 0f;

    // Given automatically on every kill. 0 = only the energy bolts enemies drop.
    public float killEnergyReward = 0f;

    private bool regenPaused;

    [HideInInspector] public float costMultiplier = 1f;   // < 1 with Gaan ng Balahibo (GearPowers)
    private float spentSinceRead;

    void Start()
    {
        currentEnergy = maxEnergy;
    }

    void Update()
    {
        if (!regenPaused && currentEnergy < maxEnergy)
        {
            currentEnergy = Mathf.Min(maxEnergy, currentEnergy + energyRegenRate * Time.deltaTime);
        }
    }

    public bool TrySpend(float amount)
    {
        amount *= costMultiplier;
        if (currentEnergy < amount) return false;

        currentEnergy -= amount;
        spentSinceRead += amount;
        return true;
    }

    // How much was spent since the last call (Puso ng Bulkan counts it).
    public float TakeSpent()
    {
        float spent = spentSinceRead;
        spentSinceRead = 0f;
        return spent;
    }

    // Called by EnemyHealth on every kill. Always applies, even mid-skill (unlike
    // passive regen), since it's an earned reward rather than a background trickle.
    public void GainEnergy(float amount)
    {
        currentEnergy = Mathf.Min(maxEnergy, currentEnergy + amount);
    }

    // Active-skill scripts call this while their effect is up, so energy
    // doesn't quietly refill mid-shield/mid-skill.
    public void SetRegenPaused(bool paused)
    {
        regenPaused = paused;
    }
}
