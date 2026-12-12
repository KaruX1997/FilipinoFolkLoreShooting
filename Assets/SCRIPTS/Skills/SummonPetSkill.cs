using UnityEngine;

// Babaylan's pet special (E): summons a bear ally to fight alongside her. The bear is
// a tank (see PetBear); if it dies she spends mana to summon a fresh one.
public class SummonPetSkill : MonoBehaviour
{
    public PlayerEnergy mana;
    public GameObject petPrefab;
    public float skillManaCost = 40f;
    public float summonOffset = 1f;

    public bool HasPet => currentPet != null;

    private GameObject currentPet;

    void Update()
    {
        if (Time.timeScale == 0f) return;   // loading screen is up

        if (currentPet != null) return;

        if (Input.GetKeyDown(KeyCode.E) && mana != null && petPrefab != null && mana.TrySpend(skillManaCost))
        {
            Summon();
        }
    }

    private void Summon()
    {
        HeroHUD.SkillUsed(KeyCode.E);

        Vector3 spawnPosition = transform.position + new Vector3(summonOffset, 0f, 0f);
        currentPet = Instantiate(petPrefab, spawnPosition, Quaternion.identity);

        // INT makes the pet tougher and hit harder.
        PetBear bear = currentPet.GetComponent<PetBear>();
        if (bear != null)
        {
            float power = PlayerStats.SkillPower(this);
            bear.maxHealth = Mathf.RoundToInt(bear.maxHealth * power);
            bear.damage = Mathf.RoundToInt(bear.damage * power);
        }

        HeroSpriteAnimator hero = GetComponentInChildren<HeroSpriteAnimator>();
        if (hero != null) hero.PlaySkill();
    }
}
