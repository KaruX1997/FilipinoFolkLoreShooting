using UnityEngine;

// ONE place for the run's difficulty curve (balance pass 2026-12-13). The hero grows by about x2 over
// the 12 stages (blessing cards, stat potions, gear, sets, forge), so the enemies grow at the same pace:
//   boss HP      600 -> ~2200   (+12.5% a stage; ~20-35 s fights, so every boss shows its ultimates)
//   elite HP     300 -> ~1050   (+12% a stage; ~6-15 s)
//   monster hits x1.0 -> x1.88  (+8% a stage; skills, auras and contact damage of every monster)
// Normal monsters keep their prefab HP x the stage's enemyHealthMultiplier (1.0 -> 1.9, in the scene).
// The prefab maxHealth of bosses / elites is ignored: change the numbers HERE.
// Tougher pass (user 2026-12-14: more monsters, more HP in higher stages, bosses died too fast):
//   normal monster HP also x MonsterHPStage (x1.0 at stage 1 -> x1.66 at 12, on top of the scene curve)
//   fight rooms +2 monsters at stages 1-3, +3 at 4-6, +4 at 7-9, +5 at 10-12; Elite rooms +1..+3 from stage 4
//   boss HP 700 -> ~2800, bosses hit x1.15 (contact, skills, aura); elites 330 -> ~1150
public static class Balance
{
    public const float BossBaseHP = 700f, BossGrowth = 1.135f;
    public const float EliteBaseHP = 330f, EliteGrowth = 1.12f;
    public const float BossDamageBoost = 1.15f;
    public const float MonsterHPPerStage = 0.06f;
    public const float MonsterDamagePerStage = 0.08f;
    public const float MonsterHPBoost = 1.3f;     // normal monsters: prefab HP x stage multiplier x this
    public const int ExtraMobsPerFightRoom = 2;   // stage 1-3 (see ExtraMobs)

    public static int ExtraMobs(int stage) => ExtraMobsPerFightRoom + Mathf.Max(0, stage - 1) / 3;
    public static int ExtraEliteMobs(int stage) => stage < 4 ? 0 : 1 + (stage - 4) / 4;
    public static float MonsterHPStage(int stage) => 1f + MonsterHPPerStage * Mathf.Max(0, stage - 1);

    // Bosses hit a bit harder than the curve: contact damage, skill damage and aura.
    public static void BoostDamage(GameObject enemy, float factor)
    {
        if (enemy == null) return;
        EnemyDamage damage = enemy.GetComponent<EnemyDamage>();
        if (damage != null) damage.damage = Mathf.Max(1, Mathf.RoundToInt(damage.damage * factor));
        MonsterSkills skills = enemy.GetComponent<MonsterSkills>();
        if (skills == null) return;
        if (skills.skills != null)
            foreach (MonsterSkill s in skills.skills)
                if (s != null && s.damage > 0) s.damage = Mathf.Max(1, Mathf.RoundToInt(s.damage * factor));
        if (skills.auraDamage > 0) skills.auraDamage = Mathf.Max(1, Mathf.RoundToInt(skills.auraDamage * factor));
    }

    public static int BossHP(int stage) => Round10(BossBaseHP * Mathf.Pow(BossGrowth, Mathf.Max(0, stage - 1)));
    public static int EliteHP(int stage) => Round10(EliteBaseHP * Mathf.Pow(EliteGrowth, Mathf.Max(0, stage - 1)));
    public static float MonsterDamage(int stage) => 1f + MonsterDamagePerStage * Mathf.Max(0, stage - 1);

    private static int Round10(float v) => Mathf.RoundToInt(v / 10f) * 10;

    public static void SetHealth(GameObject enemy, int hp)
    {
        EnemyHealth health = enemy != null ? enemy.GetComponent<EnemyHealth>() : null;
        if (health == null) return;
        health.maxHealth = hp;
        health.currentHealth = hp;
    }
}
