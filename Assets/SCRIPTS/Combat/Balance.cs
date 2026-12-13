using UnityEngine;

// ONE place for the run's difficulty curve (balance pass 2026-12-13). The hero grows by about x2 over
// the 12 stages (blessing cards, stat potions, gear, sets, forge), so the enemies grow at the same pace:
//   boss HP      600 -> ~2200   (+12.5% a stage; ~20-35 s fights, so every boss shows its ultimates)
//   elite HP     300 -> ~1050   (+12% a stage; ~6-15 s)
//   monster hits x1.0 -> x1.88  (+8% a stage; skills, auras and contact damage of every monster)
// Normal monsters keep their prefab HP x the stage's enemyHealthMultiplier (1.0 -> 1.9, in the scene).
// The prefab maxHealth of bosses / elites is ignored: change the numbers HERE.
public static class Balance
{
    public const float BossBaseHP = 600f, BossGrowth = 1.125f;
    public const float EliteBaseHP = 300f, EliteGrowth = 1.12f;
    public const float MonsterDamagePerStage = 0.08f;
    public const float MonsterHPBoost = 1.3f;     // normal monsters: prefab HP x stage multiplier x this
    public const int ExtraMobsPerFightRoom = 2;   // more monsters now that rooms are 30x15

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
