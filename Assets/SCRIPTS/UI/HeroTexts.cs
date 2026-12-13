// Every hero's on-screen words in ONE place (hero cards, HUD skill pop-up, "?" info, magic book).
// They used to live only in the scene, so a scene saved in the Editor could bring back old names
// ("Summon Bear"). HeroHUD.Awake and CharacterSelectManager.Start copy these over the scene's values.
public static class HeroTexts
{
    public class Hero
    {
        public string role, card;
        public string attackName, attackText, qName, qText, eName, eText;
        public string[][] keys;   // { key, what it does, what to expect } for the book's GABAY page
    }

    public static readonly Hero[] All =
    {
        new Hero
        {
            role = "Sword and shield warrior. Fights up close; every hit he takes makes him stronger (Tapang).",
            card = "Sword & shield warrior\n\nQ  Sugod\n\nE  Kalasag (Shield)",
            attackName = "Sword Swing", attackText = "Hold to keep swinging. Every 3rd swing is a heavy hit that knocks enemies back.",
            qName = "Sugod", qText = "Tap: dash forward, cutting every enemy you pass (can't be hurt). Hold: a free dodge dash.",
            eName = "Kalasag", eText = "Blocks all damage for 1.5 seconds. Raise it just before a hit: PERFECT BLOCK stuns enemies and sends shots back.",
            keys = new[]
            {
                new[] { "SPACE", "Sword swing (hold)", "Free. Every 3rd swing = heavy hit + knock-back." },
                new[] { "Q (TAP)", "Sugod - dash slash", "10 energy, every 1 s. Cuts every enemy you pass, no damage taken. A sword with its own skill replaces it." },
                new[] { "Q (HOLD)", "Free dodge dash", "No cost, every 1.2 s. Dashes the way you walk; you can't be hurt mid-dash." },
                new[] { "E", "Kalasag - shield", "5 energy, 1.5 s, then 2.5 s to recharge. Raise it right before a hit = PERFECT BLOCK." },
                new[] { "PASSIVE", "Tapang", "Each hit you take: +6% damage (max 5) for 6 s." },
            },
        },
        new Hero
        {
            role = "Long-range archer. Keep your distance: arrows that fly far hit harder (Mata ng Lawin).",
            card = "Ranged fighter\n\nQ  Twin Shot\n\nE  Lambat (Net)",
            attackName = "Bow", attackText = "Hold to keep shooting. Every 4th arrow is a golden arrow that pierces 3 enemies for x1.5 damage.",
            qName = "Twin Shot", qText = "Fires a fan of 3 arrows at once, then every shot is 2 lighter arrows for 4 seconds.",
            eName = "Lambat", eText = "Throws a fishing net: enemies under it are caught for a moment, then slowed for 3 seconds.",
            keys = new[]
            {
                new[] { "SPACE", "Shoot (hold)", "Free. Every 4th arrow is golden: pierces 3 enemies, x1.5 damage." },
                new[] { "Q", "Twin Shot", "10 energy. 3-arrow fan, then 4 s of double (lighter) arrows. A bow with its own skill replaces it." },
                new[] { "E", "Lambat - net", "5 energy, one net every 4 s. Catches enemies 0.6 s, then slows them 3 s." },
                new[] { "PASSIVE", "Mata ng Lawin", "Arrows that flew 5+ tiles: +25% damage, +10% crit. Stay far!" },
            },
        },
        new Hero
        {
            role = "Spirit healer: fire, Anito spirits of beaten monsters, and kills give her mana back.",
            card = "Spirit healer\n\nQ  Bulong ng Anito\n\nE  Tawag ng Anito",
            attackName = "Fire Bolt", attackText = "Bursts and hurts up to 3 enemies. Every 3rd bolt lets out 3 spirits that chase enemies.",
            qName = "Bulong ng Anito", qText = "Heals 20 HP over 3 seconds and cleanses burn, chill, slow, fear, poison and Marked for Death.",
            eName = "Tawag ng Anito", eText = "Calls your Anito, a spirit of a monster you beat. Press E again: it uses its ULTIMATE (costs mana).",
            keys = new[]
            {
                new[] { "SPACE", "Fire Bolt (hold)", "Free. Every 3rd bolt also sends 3 homing spirits." },
                new[] { "Q", "Bulong ng Anito", "10 mana, every 6 s. Heal over 3 s + cleanse. Not at full HP unless something to cleanse." },
                new[] { "E", "Tawag ng Anito", "5 / 8 / 10 mana (plant / Elite / Boss spirit). It fights with its own skills." },
                new[] { "E AGAIN", "Anito ULTIMATE", "10 / 12 / 15 mana, every 10 s. Boss spirits use the boss's ultimate." },
                new[] { "B", "Pick your Anito", "Magic book, ANITO page: beat Elites and Bosses to add spirits." },
                new[] { "PASSIVE", "Mana spirits", "Each kill sends a spirit that gives +3 mana (+10 from Elites)." },
            },
        },
    };

    public static Hero Of(int heroNumber) => heroNumber >= 1 && heroNumber <= All.Length ? All[heroNumber - 1] : null;

    // Keys every hero shares.
    public static readonly string[][] Common =
    {
        new[] { "W A S D", "Walk", "Attacks aim the way you walk." },
        new[] { "1 2 3 4", "Drink a potion", "1 HP, 2 Spirit (energy/mana), 3 Speed, 4 Lunas (both)." },
        new[] { "I", "Equipment cards", "What you wear. Belts + amulets refill energy/mana. STORAGE swaps gear in Camp / Shrine." },
        new[] { "B", "Magic book", "Heroes, gear library, sets, map, monsters, forge, Anito." },
        new[] { "Z X C", "Boss blessing card", "After each boss: +max HP, +max energy/mana, or faster walk (Bagani: +armor). Heals you full." },
        new[] { "Esc / P", "Pause", "Resume, magic book, controls, restart the stage, new run. Esc also closes any window." },
        new[] { "B R N", "When you die", "B retry the boss, R back to the stage's camp, N new run (camp gear kept)." },
        new[] { "Portal", "Stand on it", "Picks your next room after a room is cleared." },
        new[] { "Chest", "Walk into it", "1-2 per fight room, in the far corners: gear pair + gold." },
    };

    // Writes the code texts over the scene's HeroInfo entries.
    public static void Apply(HeroInfo[] heroes)
    {
        if (heroes == null) return;
        for (int i = 0; i < heroes.Length && i < All.Length; i++)
        {
            HeroInfo h = heroes[i];
            Hero t = All[i];
            if (h == null) continue;
            h.role = t.role;
            if (h.attack == null) h.attack = new SkillInfo();
            if (h.skillQ == null) h.skillQ = new SkillInfo();
            if (h.skillE == null) h.skillE = new SkillInfo();
            h.attack.skillName = t.attackName; h.attack.description = t.attackText;
            h.skillQ.skillName = t.qName; h.skillQ.description = t.qText;
            h.skillE.skillName = t.eName; h.skillE.description = t.eText;
        }
    }
}
