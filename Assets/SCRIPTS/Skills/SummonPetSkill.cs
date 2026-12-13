using UnityEngine;

// Babaylan's E: calls her chosen Anito (spirit of a monster she has beaten, picked on the magic book's ANITO
// page; she starts with a plant spirit). E again while it's out: the spirit casts its ULTIMATE (the boss's
// ultimate / the Elite's signature / its best skill cast big) for mana, 10 s cooldown; if another Anito is
// chosen in the book, E swaps to it instead (pays the call). If it dies she pays to call it again.
// The old bear (petPrefab) is only used if no Anito prefab can be found.
public class SummonPetSkill : MonoBehaviour
{
    public PlayerEnergy mana;
    public GameObject petPrefab;          // fallback only (the old placeholder bear)
    public float skillManaCost = 50f;     // fallback cost; Anito costs come from AnitoRoster.Cost
    public float summonOffset = 1f;

    public bool HasPet => AnitoAlly.Current != null || currentPet != null;
    public float CurrentCost
    {
        get
        {
            AnitoAlly ally = AnitoAlly.Current;
            if (ally != null && ally.kind == AnitoRoster.Chosen) return AnitoAlly.UltimateCost(ally.kind);   // E again = ultimate
            return AnitoRoster.Find(AnitoRoster.Chosen) != null ? AnitoRoster.Cost(AnitoRoster.Chosen) : skillManaCost;
        }
    }

    private GameObject currentPet;

    void Update()
    {
        if (Time.timeScale == 0f) return;   // loading screen / book is up
        if (!Input.GetKeyDown(KeyCode.E) || mana == null) return;

        AnitoAlly ally = AnitoAlly.Current;
        if (ally != null && ally.kind == AnitoRoster.Chosen)
        {
            // E again: the spirit uses its ULTIMATE (paid with her mana).
            if (ally.UltimateLeft > 0f) { HeroHUD.SkillBlocked(KeyCode.E, "ULTIMATE IN " + Mathf.CeilToInt(ally.UltimateLeft) + "s"); return; }
            int ultCost = AnitoAlly.UltimateCost(ally.kind);
            if (!mana.TrySpend(ultCost)) { HeroHUD.SkillBlocked(KeyCode.E, HeroHUD.Need(ultCost * mana.costMultiplier)); return; }
            HeroHUD.SkillUsed(KeyCode.E, ally.UltimateName);
            GameAudio.Play(Sfx.MonsterGrowl, 0.9f, 1.1f, 0f);
            GameAudio.Play(Sfx.Lightning, 0.6f, 1.1f, 0f);
            HeroSpriteAnimator caster = GetComponentInChildren<HeroSpriteAnimator>();
            if (caster != null) caster.PlaySkill();
            ally.CastUltimate();
            return;
        }
        if (currentPet != null && AnitoRoster.Find(AnitoRoster.Chosen) == null) { HeroHUD.SkillBlocked(KeyCode.E, "PET IS ALREADY OUT"); return; }

        float cost = CurrentCost;
        if (!mana.TrySpend(cost)) { HeroHUD.SkillBlocked(KeyCode.E, HeroHUD.Need(cost * mana.costMultiplier)); return; }
        if (ally != null) ally.Vanish();   // swap to the newly chosen spirit
        Summon();
    }

    private void Summon()
    {
        HeroHUD.SkillUsed(KeyCode.E, AnitoRoster.NameOf(AnitoRoster.Chosen));
        GameAudio.Play(Sfx.Teleport, 0.8f, 1.1f, 0f);
        GameAudio.Play(Sfx.MonsterGrowl, 0.5f, 1.4f, 0f);
        HeroSpriteAnimator hero = GetComponentInChildren<HeroSpriteAnimator>();
        if (hero != null) hero.PlaySkill();

        Vector3 spawnPosition = RoomArea.SafeSpot(transform.position + new Vector3(summonOffset, 0f, 0f));
        float power = PlayerStats.SkillPower(this);

        GameObject prefab = AnitoRoster.Find(AnitoRoster.Chosen);
        if (prefab != null)
        {
            AnitoAlly.Summon(prefab, AnitoRoster.Chosen, spawnPosition, transform, power);
            return;
        }

        // Fallback: the old bear.
        if (petPrefab == null) return;
        currentPet = Instantiate(petPrefab, spawnPosition, Quaternion.identity);
        PetBear bear = currentPet.GetComponent<PetBear>();
        if (bear != null)
        {
            bear.maxHealth = Mathf.RoundToInt(bear.maxHealth * power);
            bear.damage = Mathf.RoundToInt(bear.damage * power);
        }
    }
}
