using UnityEngine;

// Room hazards (spikes, lava, poison water, geysers, darts...) hit the hero harder in later stages:
// x1.0 on stage 1, +12% per stage (x2.3 on stage 12). Gear doesn't grow with the stage any more, but the
// heroes' potions and HP buffs do, so traps used to become harmless. Monsters' hazard damage is unchanged.
public static class HazardPower
{
    public const float PerStage = 0.12f;

    public static float Multiplier => 1f + PerStage * (Mathf.Max(1, ElementChart.CurrentStage) - 1);

    public static int Scale(int baseDamage) => Mathf.Max(1, Mathf.RoundToInt(baseDamage * Multiplier));
}
