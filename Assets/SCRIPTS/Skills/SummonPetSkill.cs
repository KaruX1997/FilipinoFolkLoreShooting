using UnityEngine;

// Babaylan's pet special (E): summons a bear ally to fight alongside her. The bear has
// low health by design (see PetBear), so if it dies she can just spend mana to summon a
// fresh one rather than losing it for the whole run.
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
        if (currentPet != null) return;

        if (Input.GetKeyDown(KeyCode.E) && mana != null && petPrefab != null && mana.TrySpend(skillManaCost))
        {
            Summon();
        }
    }

    private void Summon()
    {
        Vector3 spawnPosition = transform.position + new Vector3(summonOffset, 0f, 0f);
        currentPet = Instantiate(petPrefab, spawnPosition, Quaternion.identity);

        HeroSpriteAnimator hero = GetComponentInChildren<HeroSpriteAnimator>();
        if (hero != null) hero.PlaySkill();
    }
}
