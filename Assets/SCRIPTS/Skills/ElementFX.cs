using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// The elemental powers of shields (Kalasag, on E) and staffs (Tungkod, on Babaylan's fire bolt),
// built from the same effect sprites as the weapon skills (WeaponSkill.Effects).
// Shields: pure damage + splash, no stun / knock-back. Staffs: a small elemental splash on every hit.
public static class ElementFX
{
    private static SkillEffects FX => WeaponSkill.Effects;

    public static string PowerName(GearSlot slot, Element element) =>
        (slot == GearSlot.Shield ? "E: Kalasag ng " : "Bolt: Tungkod ng ") + GearItem.ElementWord(element);

    public static string PowerText(GearSlot slot, Element element)
    {
        if (slot == GearSlot.Shield)
        {
            switch (element)
            {
                case Element.Fire: return "Raising the shield bursts into flames: damage + burn around you.";
                case Element.Ice: return "Raising the shield sends out a frost ring: damage + slow.";
                case Element.Lightning: return "Raising the shield calls thunder on up to 4 enemies near you.";
                case Element.Poison: return "Raising the shield leaves a poison cloud: damage over time.";
                case Element.Earth: return "Raising the shield makes rocks burst up around you: damage.";
                default: return "Raising the shield releases a " + GearItem.ElementWord(element) + " blast around you: " + EffectText(element) + ".";
            }
        }
        else
        {
            switch (element)
            {
                case Element.Fire: return "Fire bolts set enemies on fire.";
                case Element.Ice: return "Bolts turn to ice: enemies hit are slowed.";
                case Element.Lightning: return "Bolts jump to 1 more enemy as lightning.";
                case Element.Poison: return "Bolts poison enemies (damage over time).";
                default: return "Bolts carry " + GearItem.ElementWord(element) + ": " + EffectText(element) + ".";
            }
        }
    }

    // What an element does to an enemy it touches (for the item texts).
    public static string EffectText(Element element)
    {
        switch (element)
        {
            case Element.Fire: return "burns";
            case Element.Ice: return "slows";
            case Element.Lightning: return "thunder from the sky";
            case Element.Poison: return "poisons";
            case Element.Water: return "splashes and heals you a little";
            case Element.Wind: return "cutting wind";
            case Element.Earth: return "rock spikes";
            case Element.Light: return "holy light";
            case Element.Dark: return "curses (cursed enemies take +25% damage)";
            case Element.Death: return "reaps normal enemies below 15% HP";
            case Element.Blood: return "drinks life: heals you a little";
            case Element.Spirit: return "can release spirits that chase enemies";
            default: return "";
        }
    }

    // ------------------------------------------------------------------ Kalasag (shield, on E)

    public static void ShieldNova(MonoBehaviour host, Element element)
    {
        if (element == Element.None || host == null) return;
        GameAudio.PlayElement(element, 0.75f);
        Vector3 center = host.transform.position;
        float damage = 20f * PlayerStats.SkillPower(host);
        const float radius = 2.6f;
        Color color = GearItem.ElementColor(element);
        SkillEffects fx = FX;

        switch (element)
        {
            case Element.Fire:
                EffectPlayer.Play(fx?.fireBurst, center, 0f, 2f, 20f);
                EffectPlayer.Play(fx?.pixelBoomBig, center, 0f, 2.4f, 18f);
                for (int i = 0; i < 8; i++)
                {
                    Vector3 spot = center + Around(i, 8, radius * 0.8f);
                    host.StartCoroutine(Later(0.04f * i, () => EffectPlayer.Play(Pick(fx?.flames1, fx?.flames2, fx?.flames3), spot, 0f, 1.6f, 16f)));
                }
                CameraFollow.Shake(0.2f, 0.25f);
                break;
            case Element.Ice:
                EffectPlayer.Play(fx?.iceRing, center, 0f, 2.2f, 20f);
                EffectPlayer.Play(fx?.iceBurst, center, 0f, 1.6f, 22f);
                EffectPlayer.Play(fx?.splash, center, 0f, 2.4f, 18f, color: new Color(0.75f, 0.95f, 1f, 1f));
                ScreenFlash.Flash(new Color(0.6f, 0.9f, 1f, 0.25f), 0.25f);
                break;
            case Element.Lightning:
                ScreenFlash.Flash(new Color(0.8f, 0.7f, 1f, 0.3f), 0.15f);
                EffectPlayer.Play(fx?.shockBurst, center, 0f, 1.6f, 24f);
                break;
            case Element.Poison:
                EffectPlayer.Play(fx?.poisonBurst, center, 0f, 2f, 18f);
                host.StartCoroutine(Later(0.15f, () => EffectPlayer.Play(fx?.poisonBurst2, center, 0f, 2.2f, 16f)));
                break;
            case Element.Earth:
                EffectPlayer.Play(fx?.dust2, center, 0f, 3f, 16f);
                EffectPlayer.Play(fx?.earthBurst, center, 0f, 1.8f, 20f);
                for (int i = 0; i < 6; i++)
                {
                    Vector3 spot = center + Around(i, 6, radius * 0.7f) + new Vector3(0f, 0.5f, 0f);
                    host.StartCoroutine(Later(0.05f * i, () => EffectPlayer.Play(fx?.rockSpikes, spot, 0f, 0.4f, 16f)));
                }
                CameraFollow.Shake(0.25f, 0.3f);
                break;
            default:
                BurstVisual(element, center, radius * 0.9f, host);
                CameraFollow.Shake(0.15f, 0.2f);
                break;
        }

        int strikes = 0;
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(center, radius))
        {
            if (!hit.CompareTag("Enemy")) continue;
            EnemyHealth health = hit.GetComponent<EnemyHealth>();
            if (health == null || health.currentHealth <= 0) continue;

            if (element == Element.Lightning)
            {
                if (strikes >= 4) continue;
                Vector3 spot = hit.transform.position;
                host.StartCoroutine(Later(0.1f * strikes, () => SkyBolt(spot, 0.8f, strikes)));
                strikes++;
            }

            health.TakeDamage(Mathf.RoundToInt(damage), false, element);
            if (health.currentHealth <= 0) continue;
            EnemyStatus status = EnemyStatus.On(hit.gameObject);
            int tick = Mathf.Max(1, Mathf.RoundToInt(4f * PlayerStats.SkillPower(host)));
            if (element == Element.Fire) status.Burn(tick, 3f);
            else if (element == Element.Poison) status.Poison(tick, 4f, 1f);
            else if (element == Element.Ice) status.Chill(2.5f, 0.6f);
            else Touch(element, health, damage, host);
        }
    }

    // ------------------------------------------------------------------ Tungkod (staff, on each bolt hit)

    public static void StaffHit(Element element, Vector3 point, Collider2D enemy, int damage, MonoBehaviour host)
    {
        if (element == Element.None) return;
        SkillEffects fx = FX;
        int tick = Mathf.Max(1, damage / 3);
        EnemyStatus status = enemy != null && enemy.GetComponent<EnemyHealth>()?.currentHealth > 0 ? EnemyStatus.On(enemy.gameObject) : null;

        switch (element)
        {
            case Element.Fire:
                EffectPlayer.Play(Pick(fx?.flames1, fx?.flames2, fx?.flames3), point + new Vector3(0f, 0.3f, 0f), 0f, 1.2f, 16f);
                EffectPlayer.Play(fx?.pixelBoom, point, 0f, 0.9f, 20f);
                status?.Burn(tick, 2.5f);
                break;
            case Element.Ice:
                EffectPlayer.Play(fx?.iceBurst, point, 0f, 0.7f, 24f);
                EffectPlayer.Play(fx?.splash, point, 0f, 1f, 20f, color: new Color(0.75f, 0.95f, 1f, 1f));
                status?.Chill(2f, 0.6f);
                break;
            case Element.Poison:
                EffectPlayer.Play(fx?.poisonBurst, point, 0f, 0.8f, 20f);
                status?.Poison(tick, 3f, 1f);
                break;
            case Element.Water:
                // River staff: a splash that soaks (slows) and gives the healer a sip of life.
                BurstVisual(Element.Water, point, 0.6f, host);
                status?.Chill(1.2f, 0.8f);
                PlayerHealth healer = host != null ? host.GetComponent<PlayerHealth>() : null;
                if (healer != null && Time.time - lastBloodHeal > 0.5f) { lastBloodHeal = Time.time; healer.Heal(1); }
                break;
            case Element.Wind:
                // Wind staff: a gust that pushes the enemy away from the healer.
                BurstVisual(Element.Wind, point, 0.6f, host);
                if (host != null) status?.Knock(host.transform.position, 0.7f, false);
                break;
            case Element.Earth:
                // Earth staff: rocks jolt the enemy up off its feet.
                BurstVisual(Element.Earth, point, 0.6f, host);
                if (host != null) status?.Knock(host.transform.position, 0.3f, true);
                break;
            case Element.Lightning:
                EffectPlayer.Play(fx?.thunderImpact, point, 0f, 0.9f, 18f);
                if (host == null) break;
                // Jumps to one more enemy nearby.
                Collider2D next = null;
                float best = 3f;
                foreach (Collider2D hit in Physics2D.OverlapCircleAll(point, 3f))
                {
                    if (!hit.CompareTag("Enemy") || hit == enemy) continue;
                    float distance = Vector2.Distance(point, hit.transform.position);
                    if (distance < best) { best = distance; next = hit; }
                }
                if (next == null) break;
                Vector3 to = next.transform.position;
                Vector3 gap = to - point;
                EffectPlayer.Play(fx?.thunderThin, (point + to) / 2f, Mathf.Atan2(gap.y, gap.x) * Mathf.Rad2Deg - 90f, gap.magnitude / 3.3f, 20f,
                                  color: GearItem.ElementColor(Element.Lightning));
                EnemyHealth other = next.GetComponent<EnemyHealth>();
                if (other != null && other.currentHealth > 0) other.TakeDamage(Mathf.Max(1, damage / 2), false, Element.Lightning);
                break;
            default:
                BurstVisual(element, point, 0.9f, host);
                Touch(element, enemy != null ? enemy.GetComponent<EnemyHealth>() : null, damage, host);
                break;
        }
    }

    // ------------------------------------------------------------------ element burst
    // (the "Bisa" set bonus and some belt/amulet powers): a flashy blast of one element at a spot.

    public static void Burst(Element element, Vector3 point, float damage, float radius, MonoBehaviour host)
    {
        GameAudio.PlayElement(element, 0.55f);
        BurstVisual(element, point, radius, host);
        FieldReactions.Area(element, point, radius);

        if (element == Element.Water && host != null)
        {
            PlayerHealth hero = host.GetComponent<PlayerHealth>();
            if (hero != null) hero.Heal(2);
        }

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(point, radius))
        {
            if (!hit.CompareTag("Enemy")) continue;
            EnemyHealth health = hit.GetComponent<EnemyHealth>();
            if (health == null || health.currentHealth <= 0) continue;
            health.TakeDamage(Mathf.Max(1, Mathf.RoundToInt(damage)), false, element);
            Touch(element, health, damage, host);
        }
    }

    // Just the look of an element blast.
    public static void BurstVisual(Element element, Vector3 point, float radius, MonoBehaviour host)
    {
        SkillEffects fx = FX;
        Color color = GearItem.ElementColor(element);
        switch (element)
        {
            case Element.Fire:
                EffectPlayer.Play(fx?.fireBurst2, point, 0f, radius * 0.6f, 22f);
                EffectPlayer.Play(fx?.pixelBoom, point, 0f, radius * 0.8f, 20f);
                EffectPlayer.Play(Pick(fx?.flames1, fx?.flames2, fx?.flames3), point + new Vector3(0f, 0.3f, 0f), 0f, radius, 16f);
                break;
            case Element.Ice:
                EffectPlayer.Play(fx?.iceRing, point, 0f, radius * 0.7f, 22f);
                EffectPlayer.Play(fx?.iceBurst, point, 0f, radius * 0.45f, 24f);
                break;
            case Element.Lightning:
                SkyBolt(point, 0.8f, Random.Range(0, 4));
                break;
            case Element.Poison:
                EffectPlayer.Play(fx?.poisonBurst2, point, 0f, radius * 0.6f, 18f);
                break;
            case Element.Water:
                EffectPlayer.Play(fx?.splash, point, 0f, radius, 20f, color: color);
                EffectPlayer.Play(fx?.waterSlash, point, Random.Range(0f, 360f), radius * 0.5f, 26f);
                break;
            case Element.Wind:
                EffectPlayer.Play(fx?.windSlash, point, Random.Range(0f, 360f), radius * 0.55f, 26f);
                EffectPlayer.Play(fx?.dust, point, 0f, radius * 1.2f, 18f, color: color);
                break;
            case Element.Earth:
                EffectPlayer.Play(fx?.dust2, point, 0f, radius * 1.3f, 16f);
                for (int i = 0; i < 3; i++)
                    EffectPlayer.Play(fx?.rockSpikes, point + Around(i, 3, radius * 0.45f) + new Vector3(0f, 0.4f, 0f), 0f, 0.3f, 16f);
                CameraFollow.Shake(0.12f, 0.15f);
                break;
            case Element.Light:
                EffectPlayer.Play(fx?.ultimateSlash, point, Random.Range(0f, 360f), radius * 0.45f, 26f);
                EffectPlayer.Play(fx?.iceRing, point, 0f, radius * 0.7f, 22f, color: color);
                for (int i = 0; i < 4; i++)
                    EffectPlayer.Play(fx?.sparkle, point + (Vector3)(Random.insideUnitCircle * radius * 0.6f), Random.Range(0f, 90f), 0.4f, 5f, color: color);
                break;
            case Element.Dark:
                // A purple-black implosion with crackling shadow arcs.
                EffectPlayer.Play(fx?.iceRing, point, 0f, radius * 0.8f, 18f, color: new Color(0.35f, 0.1f, 0.6f, 1f));
                EffectPlayer.Play(fx?.poisonBurst2, point, 0f, radius * 0.6f, 16f, color: new Color(0.45f, 0.2f, 0.8f, 1f));
                for (int i = 0; i < 3; i++)
                    EffectPlayer.Play(fx?.thunderThin, point + Around(i, 3, radius * 0.3f), i * 120f, radius * 0.25f, 22f, color: color);
                break;
            case Element.Death:
                // Pale grave-light rising + bone dust.
                EffectPlayer.Play(fx?.spiritRise, point, 0f, radius * 0.9f, 18f, color: new Color(0.8f, 0.95f, 0.75f, 1f));
                EffectPlayer.Play(fx?.dust2, point, 0f, radius * 1.2f, 14f, color: new Color(0.75f, 0.75f, 0.7f, 1f));
                EffectPlayer.Play(fx?.windSlash, point, Random.Range(0f, 360f), radius * 0.45f, 24f, color: new Color(0.6f, 0.75f, 0.6f, 1f));
                break;
            case Element.Blood:
                // A red splash and a crimson slash ring.
                EffectPlayer.Play(fx?.splash, point, 0f, radius * 1.1f, 20f, color: color);
                EffectPlayer.Play(fx?.fireBurst2, point, 0f, radius * 0.5f, 22f, color: new Color(0.85f, 0.1f, 0.15f, 1f));
                EffectPlayer.Play(fx?.fireSlash, point, Random.Range(0f, 360f), radius * 0.45f, 26f, color: new Color(1f, 0.25f, 0.3f, 1f));
                break;
            case Element.Spirit:
                // Glowing teal ring rising with sparkles.
                EffectPlayer.Play(fx?.spiritRise, point, 0f, radius * 0.9f, 18f, color: color);
                EffectPlayer.Play(fx?.iceRing, point, 0f, radius * 0.6f, 22f, color: new Color(0.6f, 1f, 1f, 1f));
                for (int i = 0; i < 4; i++)
                    EffectPlayer.Play(fx?.sparkle, point + (Vector3)(Random.insideUnitCircle * radius * 0.6f), Random.Range(0f, 90f), 0.35f, 5f, color: color);
                break;
        }
    }

    // The side effect of an element on one enemy that was just hit (used by every element source).
    public static void Touch(Element element, EnemyHealth target, float damage, MonoBehaviour host)
    {
        if (target == null) return;
        int tick = Mathf.Max(1, Mathf.RoundToInt(damage / 4f));
        bool alive = target.currentHealth > 0;
        EnemyStatus status = alive ? EnemyStatus.On(target.gameObject) : null;

        switch (element)
        {
            case Element.Fire: status?.Burn(tick, 2f); break;
            case Element.Poison: status?.Poison(tick, 3f, 1f); break;
            case Element.Ice: status?.Chill(1.5f, 0.6f); break;
            case Element.Dark: status?.Curse(3f); break;
            case Element.Death:
                // Reaps weak enemies (not bosses) below 15% HP.
                if (alive && !target.IsBoss && target.currentHealth < target.maxHealth * 0.15f)
                {
                    EffectPlayer.Play(FX?.spiritRise, target.transform.position, 0f, 1.2f, 18f, color: new Color(0.8f, 0.95f, 0.75f, 1f));
                    target.TakeDamage(target.currentHealth, true);
                }
                break;
            case Element.Blood:
                // Drinks a little life back.
                PlayerHealth hero = host != null ? host.GetComponent<PlayerHealth>() : null;
                if (hero != null && Time.time - lastBloodHeal > 0.2f)
                {
                    lastBloodHeal = Time.time;
                    hero.Heal(Mathf.Max(1, Mathf.RoundToInt(damage * 0.05f)));
                }
                break;
            case Element.Spirit:
                if (Random.value < 0.35f) SpiritWisp.Send(target.transform.position + Vector3.up * 0.5f, damage * 0.5f, GearItem.ElementColor(Element.Spirit));
                break;
        }
    }

    private static float lastBloodHeal;

    // ------------------------------------------------------------------ shared

    // A thunderbolt from the sky (same look as the lightning bow).
    public static void SkyBolt(Vector3 ground, float size, int colorIndex)
    {
        SkillEffects fx = FX;
        Color[] colors = { Color.white, new Color(0.55f, 0.9f, 1f, 1f), new Color(0.85f, 0.6f, 1f, 1f), new Color(1f, 0.95f, 0.5f, 1f) };
        Color color = colors[Mathf.Abs(colorIndex) % colors.Length];
        Vector3 sky = ground + new Vector3(0f, 3.3f * size - 0.3f, 0f);
        EffectPlayer.Play(fx?.thunderStrike, sky, 0f, size * 2f, 22f);
        EffectPlayer.Play(fx?.thunderBolt, sky, 0f, size * 2f, 18f, color: color);
        EffectPlayer.Play(fx?.thunderImpact, ground, 0f, size * 1.6f, 16f);
        CameraFollow.Shake(0.12f, 0.15f);
    }

    public static Sprite[] Pick(params Sprite[][] options)
    {
        List<Sprite[]> usable = new List<Sprite[]>();
        foreach (Sprite[] option in options) if (option != null && option.Length > 0) usable.Add(option);
        return usable.Count > 0 ? usable[Random.Range(0, usable.Count)] : null;
    }

    private static Vector3 Around(int i, int count, float distance)
    {
        float angle = i * Mathf.PI * 2f / count;
        return new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * distance;
    }

    private static IEnumerator Later(float seconds, System.Action action)
    {
        yield return new WaitForSeconds(seconds);
        action();
    }
}
