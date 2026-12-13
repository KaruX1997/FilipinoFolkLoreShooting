using System.Collections.Generic;
using UnityEngine;

// The passive power of a belt (Sinturon) or amulet (Anting-anting). Run by Player/GearPowers.
public enum GearPower
{
    None,
    // belts
    BakasNgApoy, LamigNaHakbang, Kislap, LasonSaDugo, BilisNgHangin, BatongBalat, Agos, Sinag,
    // amulets
    PusoNgBulkan, LuhaNgBuwan, MataNgBagyo, NgipinNgSawa, HiningaNgDagat, GaanNgBalahibo, UgatNgLupa, PangalawangBuhay,
    // dark / death / blood / spirit
    AninoNgGabi, ButoNgNinuno, UhawNgAswang, GabayNgAnito,                   // belts
    MataNgDilim, HiningaNgKamatayan, PusongAswang, BasbasNgDiwata           // amulets
}

// Which numbers an item can roll. The exact values are random (shown as "?" in the library).
public enum StatKind { Damage, AttackSpeed, Armor, Block, Crit, EnergyRegen, HpRegen, MoveSpeed, Str, Int, Dex }

// One item that exists in the game: fixed name, element, skill/power and the KINDS of stats it rolls.
public class CatalogEntry
{
    public int id;
    public string name;
    public int hero;              // 1 Bagani, 2 Pintados, 3 Babaylan, 0 = anyone
    public GearSlot slot;
    public string kind;           // Kampilan, Pana, Tungkod, Kalasag, Sinturon, Anting-anting ...
    public Element element;
    public WeaponSpecial special;
    public GearPower power;
    public StatKind[] stats;
    public int icon;              // index into its GearIcons list
    public string lore;           // one line of flavour

    public Sprite Icon(GearIcons icons)
    {
        Sprite[] list = GearCatalog.IconList(slot, hero, icons);
        return list != null && list.Length > 0 ? list[icon % list.Length] : null;
    }
}

// Every weapon, shield, belt and amulet that can drop, with no rarity: each one is equally strong,
// but different. The magic book's library lists them all.
public static class GearCatalog
{
    public static readonly List<CatalogEntry> All = new List<CatalogEntry>();

    // Matching elements on your gear ("Bisa"): 2 = +15% damage, 3+ = elemental bursts on hits.
    public const float SetDamageBonus = 15f;

    // 2 worn items of one element also give a stat (on top of the +15% damage):
    // attack elements STR, quick elements DEX, magic elements INT, sturdy elements armor.
    public const int SetStatPoints = 3;
    public const float SetArmorPct = 8f;
    public static StatKind SetStat(Element e)
    {
        switch (e)
        {
            case Element.Fire: case Element.Blood: case Element.Lightning: return StatKind.Str;
            case Element.Wind: case Element.Poison: case Element.Light: return StatKind.Dex;
            case Element.Spirit: case Element.Dark: case Element.Death: return StatKind.Int;
            default: return StatKind.Armor;   // Ice, Earth, Water
        }
    }
    public static string SetStatText(Element e)
    {
        switch (SetStat(e))
        {
            case StatKind.Str: return "+" + SetStatPoints + " STR";
            case StatKind.Dex: return "+" + SetStatPoints + " DEX";
            case StatKind.Int: return "+" + SetStatPoints + " INT";
            default: return "+" + Mathf.RoundToInt(SetArmorPct) + "% armor";
        }
    }

    static GearCatalog()
    {
        // ---------------------------------------------------------------- Bagani: swords (Q slash)
        Add(1, GearSlot.Weapon, "Kampilan ni Apolaki", "Kampilan", WeaponSpecial.FireSlash, 3, "The sun god's blade, still warm.", StatKind.Damage, StatKind.Str);
        Add(1, GearSlot.Weapon, "Kalis ng Bulkang Mayon", "Kalis", WeaponSpecial.FireSlash, 17, "Forged in the perfect cone.", StatKind.Damage, StatKind.Crit);
        Add(1, GearSlot.Weapon, "Barong ni Magwayen", "Barong", WeaponSpecial.WaterSlash, 25, "The sea goddess's ferry blade.", StatKind.Damage, StatKind.HpRegen);
        Add(1, GearSlot.Weapon, "Talibong ng Agos", "Talibong", WeaponSpecial.WaterSlash, 40, "Cuts like a river current.", StatKind.Damage, StatKind.Armor);
        Add(1, GearSlot.Weapon, "Kampilan ni Kabunian", "Kampilan", WeaponSpecial.LightningSlash, 8, "Thunder answers every swing.", StatKind.Damage, StatKind.Str, StatKind.Crit);
        Add(1, GearSlot.Weapon, "Panabas ng Bagyo", "Panabas", WeaponSpecial.LightningSlash, 52, "A storm on a long handle.", StatKind.Damage, StatKind.AttackSpeed);
        Add(1, GearSlot.Weapon, "Sundang ng Sawa", "Sundang", WeaponSpecial.PoisonSlash, 31, "Its edge drips green.", StatKind.Damage, StatKind.Crit);
        Add(1, GearSlot.Weapon, "Bolo ng Mangkukulam", "Bolo", WeaponSpecial.PoisonSlash, 60, "Cursed by a witch's pot.", StatKind.Damage, StatKind.EnergyRegen);
        Add(1, GearSlot.Weapon, "Pinuti ni Amihan", "Pinuti", WeaponSpecial.WindSlash, 12, "Light as the northeast wind.", StatKind.Damage, StatKind.AttackSpeed, StatKind.MoveSpeed);
        Add(1, GearSlot.Weapon, "Kalis ng Habagat", "Kalis", WeaponSpecial.WindSlash, 45, "The monsoon in steel.", StatKind.Damage, StatKind.Dex);
        Add(1, GearSlot.Weapon, "Kampilan ni Bathala", "Kampilan", WeaponSpecial.UltimateSlash, 66, "The creator's own sword.", StatKind.Damage, StatKind.Str, StatKind.Int);
        Add(1, GearSlot.Weapon, "Barong ng Liwanag ni Mayari", "Barong", WeaponSpecial.UltimateSlash, 20, "Moonlight, sharpened.", StatKind.Damage, StatKind.Crit, StatKind.HpRegen);

        // ---------------------------------------------------------------- Pintados: bows (Q arrow)
        Add(2, GearSlot.Weapon, "Pana ni Apolaki", "Pana", WeaponSpecial.FireArrow, 2, "Each arrow a sunrise.", StatKind.Damage, StatKind.AttackSpeed);
        Add(2, GearSlot.Weapon, "Busog ng Sarimanok", "Busog", WeaponSpecial.FireArrow, 9, "Painted with the bird's colours.", StatKind.Damage, StatKind.Crit);
        Add(2, GearSlot.Weapon, "Pana ni Mayari", "Pana", WeaponSpecial.FrostArrow, 15, "Cold as the moon's one eye.", StatKind.Damage, StatKind.Dex);
        Add(2, GearSlot.Weapon, "Busog ng Hamog", "Busog", WeaponSpecial.FrostArrow, 22, "Strung with morning mist.", StatKind.Damage, StatKind.MoveSpeed);
        Add(2, GearSlot.Weapon, "Pana ng Mangkukulam", "Pana", WeaponSpecial.PoisonArrow, 27, "Its arrows were dipped twice.", StatKind.Damage, StatKind.Crit, StatKind.Dex);
        Add(2, GearSlot.Weapon, "Busog ng Ahas-Gubat", "Busog", WeaponSpecial.PoisonArrow, 33, "Bends like a forest snake.", StatKind.Damage, StatKind.EnergyRegen);
        Add(2, GearSlot.Weapon, "Pana ni Anitun Tabu", "Pana", WeaponSpecial.LightningArrow, 37, "The storm goddess's bow.", StatKind.Damage, StatKind.AttackSpeed, StatKind.Crit);
        Add(2, GearSlot.Weapon, "Busog ng Kulog", "Busog", WeaponSpecial.LightningArrow, 40, "You hear it before you see it.", StatKind.Damage, StatKind.Int);
        Add(2, GearSlot.Weapon, "Pana ng Bundok Apo", "Pana", WeaponSpecial.EarthArrow, 5, "Carved from the highest peak.", StatKind.Damage, StatKind.HpRegen);
        Add(2, GearSlot.Weapon, "Busog ni Bernardo Carpio", "Busog", WeaponSpecial.EarthArrow, 12, "Only a giant could string it.", StatKind.Damage, StatKind.Str);

        // ---------------------------------------------------------------- Babaylan: staffs (bolt element)
        Add(3, GearSlot.Weapon, "Tungkod ng Bulkan", "Tungkod", Element.Fire, 0, "Its tip never cools.", StatKind.Damage, StatKind.Int);
        Add(3, GearSlot.Weapon, "Baston ni Apolaki", "Baston", Element.Fire, 5, "Blessed at noon.", StatKind.Damage, StatKind.Crit);
        Add(3, GearSlot.Weapon, "Tungkod ni Mayari", "Tungkod", Element.Ice, 1, "Moon-silver and frost.", StatKind.Damage, StatKind.Int, StatKind.EnergyRegen);
        Add(3, GearSlot.Weapon, "Baston ng Hamog", "Baston", Element.Ice, 6, "Mist curls around it.", StatKind.Damage, StatKind.MoveSpeed);
        Add(3, GearSlot.Weapon, "Tungkod ng Kulog", "Tungkod", Element.Lightning, 2, "Crackles in the rain.", StatKind.Damage, StatKind.AttackSpeed);
        Add(3, GearSlot.Weapon, "Baston ni Anitun Tabu", "Baston", Element.Lightning, 7, "Calls the wind and the rain.", StatKind.Damage, StatKind.Int, StatKind.Crit);
        Add(3, GearSlot.Weapon, "Tungkod ng Mangkukulam", "Tungkod", Element.Poison, 3, "Stirred a thousand potions.", StatKind.Damage, StatKind.Int);
        Add(3, GearSlot.Weapon, "Baston ng Sigbin", "Baston", Element.Poison, 8, "Smells of the night beast.", StatKind.Damage, StatKind.HpRegen);

        // ---------------------------------------------------------------- Bagani: shields (E burst)
        Add(1, GearSlot.Shield, "Kalasag ng Bulkan", "Kalasag", Element.Fire, 2, "Lava hardened into wood.", StatKind.Armor, StatKind.Block);
        Add(1, GearSlot.Shield, "Taming ni Apolaki", "Taming", Element.Fire, 9, "Shines like the sun.", StatKind.Armor, StatKind.Str);
        Add(1, GearSlot.Shield, "Kalasag ng Hamog", "Kalasag", Element.Ice, 14, "Frost forms on its face.", StatKind.Armor, StatKind.HpRegen);
        Add(1, GearSlot.Shield, "Taming ni Mayari", "Taming", Element.Ice, 18, "A shard of the moon.", StatKind.Block, StatKind.Int);
        Add(1, GearSlot.Shield, "Kalasag ng Kulog", "Kalasag", Element.Lightning, 22, "Hums before a storm.", StatKind.Armor, StatKind.Crit);
        Add(1, GearSlot.Shield, "Taming ni Kabunian", "Taming", Element.Lightning, 26, "The sky god's guard.", StatKind.Block, StatKind.AttackSpeed);
        Add(1, GearSlot.Shield, "Kalasag ng Sawa", "Kalasag", Element.Poison, 29, "Snake-scale hide.", StatKind.Armor, StatKind.Block);
        Add(1, GearSlot.Shield, "Taming ng Aswang", "Taming", Element.Poison, 32, "Taken from a monster's lair.", StatKind.Block, StatKind.EnergyRegen);
        Add(1, GearSlot.Shield, "Kalasag ng Balete", "Kalasag", Element.Earth, 5, "Cut from the haunted tree.", StatKind.Armor, StatKind.Block, StatKind.HpRegen);
        Add(1, GearSlot.Shield, "Taming ni Bernardo Carpio", "Taming", Element.Earth, 35, "Holds the mountains apart.", StatKind.Armor, StatKind.Str);

        // ---------------------------------------------------------------- belts (anyone): a power each
        Add(0, GearSlot.Belt, "Sinturon ng Baga", "Sinturon", Element.Fire, GearPower.BakasNgApoy, 3, "Embers fall where you walk.", StatKind.Crit, StatKind.Str);
        Add(0, GearSlot.Belt, "Bigkis ng Hamog", "Bigkis", Element.Ice, GearPower.LamigNaHakbang, 9, "Cold mist around your feet.", StatKind.MoveSpeed, StatKind.Dex);
        Add(0, GearSlot.Belt, "Sinturon ng Kulog", "Sinturon", Element.Lightning, GearPower.Kislap, 15, "The buckle sparks.", StatKind.Crit, StatKind.AttackSpeed);
        Add(0, GearSlot.Belt, "Bigkis ng Sawa", "Bigkis", Element.Poison, GearPower.LasonSaDugo, 21, "A snake that bites back.", StatKind.Crit, StatKind.Dex);
        Add(0, GearSlot.Belt, "Sinturon ni Amihan", "Sinturon", Element.Wind, GearPower.BilisNgHangin, 27, "Your feet barely touch the ground.", StatKind.MoveSpeed, StatKind.AttackSpeed);
        Add(0, GearSlot.Belt, "Bigkis ng Bundok", "Bigkis", Element.Earth, GearPower.BatongBalat, 33, "Heavy as a stone.", StatKind.Armor, StatKind.HpRegen);
        Add(0, GearSlot.Belt, "Sinturon ni Magwayen", "Sinturon", Element.Water, GearPower.Agos, 39, "Woven from sea grass.", StatKind.HpRegen, StatKind.Int);
        Add(0, GearSlot.Belt, "Bigkis ng Bahaghari", "Bigkis", Element.Light, GearPower.Sinag, 45, "All seven colours.", StatKind.Crit, StatKind.Damage);

        // ---------------------------------------------------------------- amulets (anyone): a power each
        Add(0, GearSlot.Amulet, "Mutya ng Bulkan", "Mutya", Element.Fire, GearPower.PusoNgBulkan, 5, "A pearl with fire inside.", StatKind.Int, StatKind.EnergyRegen);
        Add(0, GearSlot.Amulet, "Anting-anting ng Buwan", "Anting-anting", Element.Ice, GearPower.LuhaNgBuwan, 6, "A tear of the moon.", StatKind.Armor, StatKind.Int);
        Add(0, GearSlot.Amulet, "Agimat ng Bagyo", "Agimat", Element.Lightning, GearPower.MataNgBagyo, 12, "It watches for you.", StatKind.Int, StatKind.Crit);
        Add(0, GearSlot.Amulet, "Mutya ng Sawa", "Mutya", Element.Poison, GearPower.NgipinNgSawa, 3, "The snake king's fang.", StatKind.Damage, StatKind.Dex);
        Add(0, GearSlot.Amulet, "Perlas ng Dagat", "Perlas", Element.Water, GearPower.HiningaNgDagat, 1, "Breathes like the tide.", StatKind.EnergyRegen, StatKind.HpRegen);
        Add(0, GearSlot.Amulet, "Balahibo ng Sarimanok", "Balahibo", Element.Wind, GearPower.GaanNgBalahibo, 8, "A feather of the legend bird.", StatKind.Int, StatKind.MoveSpeed);
        Add(0, GearSlot.Amulet, "Ugat ng Balete", "Ugat", Element.Earth, GearPower.UgatNgLupa, 7, "A root that still grows.", StatKind.HpRegen, StatKind.Armor);
        Add(0, GearSlot.Amulet, "Agimat ni Bathala", "Agimat", Element.Light, GearPower.PangalawangBuhay, 0, "The strongest charm of all.", StatKind.Str, StatKind.Int, StatKind.Dex);

        // ================================================================ wave 2: Light, Dark, Death, Blood, Spirit + more

        // ---------------------------------------------------------------- Bagani: swords
        Add(1, GearSlot.Weapon, "Kalis ng Hatinggabi", "Kalis", WeaponSpecial.DarkSlash, 0, "Forged at midnight, cooled in shadow.", StatKind.Damage, StatKind.Crit);
        Add(1, GearSlot.Weapon, "Kampilan ni Sitan", "Kampilan", WeaponSpecial.DarkSlash, 5, "The underworld lord's own blade.", StatKind.Damage, StatKind.Str);
        Add(1, GearSlot.Weapon, "Talibong ni Sidapa", "Talibong", WeaponSpecial.DeathSlash, 10, "The death god measures lives with it.", StatKind.Damage, StatKind.Crit);
        Add(1, GearSlot.Weapon, "Panabas ng Libingan", "Panabas", WeaponSpecial.DeathSlash, 15, "Dug up from an old grave.", StatKind.Damage, StatKind.Armor);
        Add(1, GearSlot.Weapon, "Barong ng Aswang", "Barong", WeaponSpecial.BloodSlash, 22, "It is always thirsty.", StatKind.Damage, StatKind.HpRegen);
        Add(1, GearSlot.Weapon, "Sundang ng Manananggal", "Sundang", WeaponSpecial.BloodSlash, 28, "Cuts like a night wing.", StatKind.Damage, StatKind.AttackSpeed);
        Add(1, GearSlot.Weapon, "Pinuti ng Anito", "Pinuti", WeaponSpecial.SpiritSlash, 35, "Ancestor spirits ride its edge.", StatKind.Damage, StatKind.Int);
        Add(1, GearSlot.Weapon, "Kalis ng Diwata", "Kalis", WeaponSpecial.SpiritSlash, 38, "A gift from the forest fairy.", StatKind.Damage, StatKind.EnergyRegen);
        Add(1, GearSlot.Weapon, "Bolo ng Tikbalang", "Bolo", WeaponSpecial.WindSlash, 48, "Fast as the horse-demon.", StatKind.Damage, StatKind.MoveSpeed);
        Add(1, GearSlot.Weapon, "Kampilan ng Bakunawa", "Kampilan", WeaponSpecial.WaterSlash, 55, "Made from the moon-eater's scale.", StatKind.Damage, StatKind.Str, StatKind.HpRegen);
        Add(1, GearSlot.Weapon, "Panabas ni Lam-ang", "Panabas", WeaponSpecial.FireSlash, 63, "The hero who spoke at birth.", StatKind.Damage, StatKind.Str, StatKind.AttackSpeed);
        Add(1, GearSlot.Weapon, "Sundang ng Kulog", "Sundang", WeaponSpecial.LightningSlash, 68, "Short, fast, loud.", StatKind.Damage, StatKind.Dex);

        // ---------------------------------------------------------------- Pintados: bows
        Add(2, GearSlot.Weapon, "Pana ng Bukang-liwayway", "Pana", WeaponSpecial.LightArrow, 0, "Dawn, in an arrow.", StatKind.Damage, StatKind.Crit);
        Add(2, GearSlot.Weapon, "Busog ng Araw", "Busog", WeaponSpecial.LightArrow, 7, "Strung with sunlight.", StatKind.Damage, StatKind.AttackSpeed);
        Add(2, GearSlot.Weapon, "Pana ni Sitan", "Pana", WeaponSpecial.DarkArrow, 18, "Its arrows leave no shadow.", StatKind.Damage, StatKind.Crit);
        Add(2, GearSlot.Weapon, "Busog ng Anino", "Busog", WeaponSpecial.DarkArrow, 24, "Moves when you don't look.", StatKind.Damage, StatKind.MoveSpeed);
        Add(2, GearSlot.Weapon, "Pana ni Sidapa", "Pana", WeaponSpecial.DeathArrow, 30, "Every arrow has a name on it.", StatKind.Damage, StatKind.Dex);
        Add(2, GearSlot.Weapon, "Busog ng Kalansay", "Busog", WeaponSpecial.DeathArrow, 35, "Made of bone and grave-string.", StatKind.Damage, StatKind.Armor);
        Add(2, GearSlot.Weapon, "Pana ng Aswang", "Pana", WeaponSpecial.BloodArrow, 42, "The arrows come back red.", StatKind.Damage, StatKind.HpRegen);
        Add(2, GearSlot.Weapon, "Busog ng Tiyanak", "Busog", WeaponSpecial.BloodArrow, 1, "Small, cruel and quick.", StatKind.Damage, StatKind.AttackSpeed);
        Add(2, GearSlot.Weapon, "Pana ng Diwata", "Pana", WeaponSpecial.SpiritArrow, 20, "Fairy lights follow the arrow.", StatKind.Damage, StatKind.Int);
        Add(2, GearSlot.Weapon, "Busog ng Kaluluwa", "Busog", WeaponSpecial.SpiritArrow, 28, "Souls guide every shot.", StatKind.Damage, StatKind.EnergyRegen);

        // ---------------------------------------------------------------- Babaylan: staffs
        Add(3, GearSlot.Weapon, "Tungkod ng Bathala", "Tungkod", Element.Light, 9, "The creator's walking stick.", StatKind.Damage, StatKind.Int, StatKind.HpRegen);
        Add(3, GearSlot.Weapon, "Baston ng Tala", "Baston", Element.Light, 4, "A fallen star on a stick.", StatKind.Damage, StatKind.Crit);
        Add(3, GearSlot.Weapon, "Tungkod ni Sitan", "Tungkod", Element.Dark, 0, "Whispers in the dark.", StatKind.Damage, StatKind.Int);
        Add(3, GearSlot.Weapon, "Baston ng Hatinggabi", "Baston", Element.Dark, 5, "Heavier at midnight.", StatKind.Damage, StatKind.AttackSpeed);
        Add(3, GearSlot.Weapon, "Tungkod ni Sidapa", "Tungkod", Element.Death, 1, "Marks who will die tonight.", StatKind.Damage, StatKind.Int, StatKind.Crit);
        Add(3, GearSlot.Weapon, "Baston ng Kalansay", "Baston", Element.Death, 6, "A spine that still twitches.", StatKind.Damage, StatKind.Armor);
        Add(3, GearSlot.Weapon, "Tungkod ng Aswang", "Tungkod", Element.Blood, 2, "Dark red, and warm.", StatKind.Damage, StatKind.HpRegen);
        Add(3, GearSlot.Weapon, "Baston ng Manananggal", "Baston", Element.Blood, 7, "Flies off at night.", StatKind.Damage, StatKind.MoveSpeed);
        Add(3, GearSlot.Weapon, "Tungkod ng Anito", "Tungkod", Element.Spirit, 3, "Carved with ancestor faces.", StatKind.Damage, StatKind.Int, StatKind.EnergyRegen);
        Add(3, GearSlot.Weapon, "Baston ng Diwata", "Baston", Element.Spirit, 8, "Glows near old trees.", StatKind.Damage, StatKind.Dex);

        // ---------------------------------------------------------------- Bagani: shields
        Add(1, GearSlot.Shield, "Kalasag ng Araw", "Kalasag", Element.Light, 0, "Blinds whoever strikes it.", StatKind.Armor, StatKind.Block);
        Add(1, GearSlot.Shield, "Taming ng Anino", "Taming", Element.Dark, 7, "Swallows light.", StatKind.Block, StatKind.Crit);
        Add(1, GearSlot.Shield, "Kalasag ng Kalansay", "Kalasag", Element.Death, 11, "A ribcage, made into a wall.", StatKind.Armor, StatKind.HpRegen);
        Add(1, GearSlot.Shield, "Kalasag ng Dugo", "Kalasag", Element.Blood, 16, "Painted in old battles.", StatKind.Armor, StatKind.Str);
        Add(1, GearSlot.Shield, "Taming ng Anito", "Taming", Element.Spirit, 20, "The ancestors stand behind it.", StatKind.Block, StatKind.Int);
        Add(1, GearSlot.Shield, "Kalasag ng Bakunawa", "Kalasag", Element.Water, 24, "A scale of the sea dragon.", StatKind.Armor, StatKind.Block);
        Add(1, GearSlot.Shield, "Taming ng Habagat", "Taming", Element.Wind, 30, "The monsoon bends around it.", StatKind.Block, StatKind.MoveSpeed);

        // ---------------------------------------------------------------- belts
        Add(0, GearSlot.Belt, "Bigkis ng Anino", "Bigkis", Element.Dark, GearPower.AninoNgGabi, 0, "Your shadow moves first.", StatKind.Crit, StatKind.Dex);
        Add(0, GearSlot.Belt, "Sinturon ng Kalansay", "Sinturon", Element.Death, GearPower.ButoNgNinuno, 6, "Rattles with old bones.", StatKind.Armor, StatKind.Str);
        Add(0, GearSlot.Belt, "Sinturon ng Aswang", "Sinturon", Element.Blood, GearPower.UhawNgAswang, 12, "Smells of iron.", StatKind.Damage, StatKind.HpRegen);
        Add(0, GearSlot.Belt, "Bigkis ng Anito", "Bigkis", Element.Spirit, GearPower.GabayNgAnito, 18, "A guardian is tied to it.", StatKind.Int, StatKind.EnergyRegen);
        Add(0, GearSlot.Belt, "Sinturon ng Bulalakaw", "Sinturon", Element.Fire, GearPower.BakasNgApoy, 24, "A shooting star's tail.", StatKind.MoveSpeed, StatKind.Crit);
        Add(0, GearSlot.Belt, "Bigkis ni Anitun Tabu", "Bigkis", Element.Lightning, GearPower.Kislap, 30, "The storm goddess's sash.", StatKind.AttackSpeed, StatKind.Dex);
        Add(0, GearSlot.Belt, "Sinturon ng Tala", "Sinturon", Element.Light, GearPower.Sinag, 36, "Stars sewn in a line.", StatKind.Crit, StatKind.Int);
        Add(0, GearSlot.Belt, "Bigkis ng Ilog", "Bigkis", Element.Water, GearPower.Agos, 42, "Flows like a river.", StatKind.HpRegen, StatKind.MoveSpeed);

        // ---------------------------------------------------------------- amulets
        Add(0, GearSlot.Amulet, "Mata ni Sitan", "Mata", Element.Dark, GearPower.MataNgDilim, 12, "It blinks when no one looks.", StatKind.Damage, StatKind.Int);
        Add(0, GearSlot.Amulet, "Agimat ni Sidapa", "Agimat", Element.Death, GearPower.HiningaNgKamatayan, 11, "Cold to the touch.", StatKind.Crit, StatKind.Str);
        Add(0, GearSlot.Amulet, "Mutya ng Aswang", "Mutya", Element.Blood, GearPower.PusongAswang, 9, "A black pearl that beats.", StatKind.Str, StatKind.HpRegen);
        Add(0, GearSlot.Amulet, "Anting-anting ng Diwata", "Anting-anting", Element.Spirit, GearPower.BasbasNgDiwata, 10, "A fairy's promise.", StatKind.Int, StatKind.Armor);
        Add(0, GearSlot.Amulet, "Perlas ng Bakunawa", "Perlas", Element.Water, GearPower.HiningaNgDagat, 6, "The moon the serpent swallowed.", StatKind.EnergyRegen, StatKind.Int);
        Add(0, GearSlot.Amulet, "Balahibo ng Adarna", "Balahibo", Element.Wind, GearPower.GaanNgBalahibo, 8, "From the bird whose song heals.", StatKind.Dex, StatKind.MoveSpeed);
        Add(0, GearSlot.Amulet, "Mutya ng Banahaw", "Mutya", Element.Earth, GearPower.UgatNgLupa, 7, "From the holy mountain.", StatKind.Armor, StatKind.HpRegen);
        Add(0, GearSlot.Amulet, "Agimat ng Kulog", "Agimat", Element.Lightning, GearPower.MataNgBagyo, 4, "It hums before a storm.", StatKind.AttackSpeed, StatKind.Crit);

        // ---------------------------------------------------------------- element chart gaps
        // (so every hero has a weapon for every stage weakness; added at the end so saved ids stay the same)
        Add(1, GearSlot.Weapon, "Kampilan ng Amihan", "Kampilan", WeaponSpecial.IceSlash, 42, "The cold north wind, given an edge.", StatKind.Damage, StatKind.Str);
        Add(1, GearSlot.Weapon, "Bolo ng Bundok", "Bolo", WeaponSpecial.EarthSlash, 57, "Heavy as the mountain that made it.", StatKind.Damage, StatKind.Armor);
        Add(2, GearSlot.Weapon, "Pana ng Dagat", "Pana", WeaponSpecial.WaterArrow, 10, "Strung with the sea goddess's hair.", StatKind.Damage, StatKind.HpRegen);
        Add(2, GearSlot.Weapon, "Busog ng Habagat", "Busog", WeaponSpecial.WindArrow, 31, "The monsoon carries every arrow.", StatKind.Damage, StatKind.AttackSpeed, StatKind.Dex);
        Add(3, GearSlot.Weapon, "Tungkod ng Ilog", "Tungkod", Element.Water, 4, "River water runs up its length.", StatKind.Damage, StatKind.Int, StatKind.HpRegen);
        Add(3, GearSlot.Weapon, "Baston ng Hangin", "Baston", Element.Wind, 9, "It sways even when the air is still.", StatKind.Damage, StatKind.AttackSpeed);
        Add(3, GearSlot.Weapon, "Tungkod ng Lupa", "Tungkod", Element.Earth, 3, "Cut from the root of a balete.", StatKind.Damage, StatKind.Int, StatKind.Armor);
    }

    private static void Add(int hero, GearSlot slot, string name, string kind, WeaponSpecial special, int icon, string lore, params StatKind[] stats)
    {
        All.Add(new CatalogEntry { id = All.Count, hero = hero, slot = slot, name = name, kind = kind, special = special,
                                   element = WeaponSkill.SpecialElement(special), icon = icon, lore = lore, stats = stats });
    }

    private static void Add(int hero, GearSlot slot, string name, string kind, Element element, int icon, string lore, params StatKind[] stats)
    {
        All.Add(new CatalogEntry { id = All.Count, hero = hero, slot = slot, name = name, kind = kind, element = element,
                                   icon = icon, lore = lore, stats = stats });
    }

    private static void Add(int hero, GearSlot slot, string name, string kind, Element element, GearPower power, int icon, string lore, params StatKind[] stats)
    {
        All.Add(new CatalogEntry { id = All.Count, hero = hero, slot = slot, name = name, kind = kind, element = element,
                                   power = power, icon = icon, lore = lore, stats = stats });
    }

    // Items you have picked up at least once (any run). Saved on this computer (PlayerPrefs),
    // so the magic book's library fills up over many runs.
    public static bool IsDiscovered(int id) => id >= 0 && PlayerPrefs.GetInt("gear_found_" + id, 0) == 1;

    public static void Discover(int id)
    {
        if (id < 0 || IsDiscovered(id)) return;
        PlayerPrefs.SetInt("gear_found_" + id, 1);
        PlayerPrefs.Save();
    }

    public static Sprite[] IconList(GearSlot slot, int hero, GearIcons icons)
    {
        if (icons == null) return null;
        switch (slot)
        {
            case GearSlot.Weapon: return hero == 1 ? icons.swords : hero == 2 ? icons.bows : icons.staffs;
            case GearSlot.Shield: return icons.shields;
            case GearSlot.Belt: return icons.belts;
            default: return icons.amulets;
        }
    }

    // Items this hero can find.
    public static List<CatalogEntry> ForHero(int hero)
    {
        List<CatalogEntry> list = new List<CatalogEntry>();
        foreach (CatalogEntry entry in All) if (entry.hero == 0 || entry.hero == hero) list.Add(entry);
        return list;
    }

    // ---------------------------------------------------------------- stats

    // "16" / "1.6" / "1": the number an item has for one of its stats.
    public static string StatValue(GearItem item, StatKind kind, float multiplier = 1f)
    {
        switch (kind)
        {
            case StatKind.Damage: return Mathf.RoundToInt(item.damagePct * multiplier).ToString();
            case StatKind.AttackSpeed: return Mathf.RoundToInt(item.attackSpeedPct * multiplier).ToString();
            case StatKind.Armor: return Mathf.RoundToInt(item.armorPct * multiplier).ToString();
            case StatKind.Block: return Mathf.RoundToInt(item.blockPct * multiplier).ToString();
            case StatKind.Crit: return Mathf.RoundToInt(item.critPct * multiplier).ToString();
            case StatKind.EnergyRegen: return (item.energyRegen * multiplier).ToString("0.#");
            case StatKind.HpRegen: return (item.hpRegen * multiplier).ToString("0.#");
            case StatKind.MoveSpeed: return Mathf.RoundToInt(item.moveSpeedPct * multiplier).ToString();
            case StatKind.Str: return Mathf.RoundToInt(item.str * multiplier).ToString();
            case StatKind.Int: return Mathf.RoundToInt(item.intel * multiplier).ToString();
            default: return Mathf.RoundToInt(item.dex * multiplier).ToString();
        }
    }

    public static string StatName(StatKind kind)
    {
        switch (kind)
        {
            case StatKind.Damage: return "% lakas ng atake (damage)";
            case StatKind.AttackSpeed: return "% bilis ng atake (attack speed)";
            case StatKind.Armor: return "% baluti (armor)";
            case StatKind.Block: return "% salag (block)";
            case StatKind.Crit: return "% sapol (critical hit)";
            case StatKind.EnergyRegen: return " lakas/mana bawat segundo";
            case StatKind.HpRegen: return " HP bawat segundo";
            case StatKind.MoveSpeed: return "% bilis ng lakad (move speed)";
            case StatKind.Str: return " STR";
            case StatKind.Int: return " INT";
            default: return " DEX";
        }
    }

    // Value per point of item power (k): numbers grow by stage and have a ±15% spread.
    public static void Apply(GearItem item, StatKind kind, float k)
    {
        int points = Mathf.Max(1, Mathf.RoundToInt(k * 0.7f));
        switch (kind)
        {
            case StatKind.Damage: item.damagePct = 10f * k; break;
            case StatKind.AttackSpeed: item.attackSpeedPct = 5f * k; break;
            case StatKind.Armor: item.armorPct = 5f * k; break;
            case StatKind.Block: item.blockPct = 4f * k; break;
            case StatKind.Crit: item.critPct = 5f * k; break;
            case StatKind.EnergyRegen: item.energyRegen = 0.5f * k; break;
            case StatKind.HpRegen: item.hpRegen = 0.5f * k; break;
            case StatKind.MoveSpeed: item.moveSpeedPct = 4f * k; break;
            case StatKind.Str: item.str = points; break;
            case StatKind.Int: item.intel = points; break;
            case StatKind.Dex: item.dex = points; break;
        }
    }

    // ---------------------------------------------------------------- belt / amulet powers

    public static string PowerName(GearPower power)
    {
        switch (power)
        {
            case GearPower.BakasNgApoy: return "Bakas ng Apoy";
            case GearPower.LamigNaHakbang: return "Lamig na Hakbang";
            case GearPower.Kislap: return "Kislap";
            case GearPower.LasonSaDugo: return "Lason sa Dugo";
            case GearPower.BilisNgHangin: return "Bilis ng Hangin";
            case GearPower.BatongBalat: return "Batong Balat";
            case GearPower.Agos: return "Agos";
            case GearPower.Sinag: return "Sinag";
            case GearPower.PusoNgBulkan: return "Puso ng Bulkan";
            case GearPower.LuhaNgBuwan: return "Luha ng Buwan";
            case GearPower.MataNgBagyo: return "Mata ng Bagyo";
            case GearPower.NgipinNgSawa: return "Ngipin ng Sawa";
            case GearPower.HiningaNgDagat: return "Hininga ng Dagat";
            case GearPower.GaanNgBalahibo: return "Gaan ng Balahibo";
            case GearPower.UgatNgLupa: return "Ugat ng Lupa";
            case GearPower.PangalawangBuhay: return "Pangalawang Buhay";
            case GearPower.AninoNgGabi: return "Anino ng Gabi";
            case GearPower.ButoNgNinuno: return "Buto ng Ninuno";
            case GearPower.UhawNgAswang: return "Uhaw ng Aswang";
            case GearPower.GabayNgAnito: return "Gabay ng Anito";
            case GearPower.MataNgDilim: return "Mata ng Dilim";
            case GearPower.HiningaNgKamatayan: return "Hininga ng Kamatayan";
            case GearPower.PusongAswang: return "Pusong Aswang";
            case GearPower.BasbasNgDiwata: return "Basbas ng Diwata";
            default: return "";
        }
    }

    public static string PowerText(GearPower power)
    {
        switch (power)
        {
            case GearPower.BakasNgApoy: return "Walking leaves a trail of fire that burns enemies.";
            case GearPower.LamigNaHakbang: return "Enemies close to you are chilled (slowed).";
            case GearPower.Kislap: return "Every 6th hit calls thunder from the sky on the target.";
            case GearPower.LasonSaDugo: return "Critical hits poison the enemy.";
            case GearPower.BilisNgHangin: return "Each kill: +30% move speed for 2 s.";
            case GearPower.BatongBalat: return "When hit, rock spikes burst around you (every 2 s).";
            case GearPower.Agos: return "Each kill heals 3 HP.";
            case GearPower.Sinag: return "Critical hits burst into golden light, hurting enemies nearby.";
            case GearPower.PusoNgBulkan: return "Every 60 energy/mana you spend: a fire blast around you.";
            case GearPower.LuhaNgBuwan: return "Below 30% HP: frost blast + take half damage for 3 s (every 30 s).";
            case GearPower.MataNgBagyo: return "Every 6 s, thunder strikes the nearest enemy.";
            case GearPower.NgipinNgSawa: return "Poisoned enemies take +25% damage from you.";
            case GearPower.HiningaNgDagat: return "Each kill gives back 5 energy/mana.";
            case GearPower.GaanNgBalahibo: return "Skills cost 20% less energy/mana.";
            case GearPower.UgatNgLupa: return "Standing still for 1 s heals 3% HP per second.";
            case GearPower.PangalawangBuhay: return "A hit that would kill you leaves you at 1 HP instead (every 60 s).";
            case GearPower.AninoNgGabi: return "Every 5 s your next hit strikes from the shadows: big extra damage + curse.";
            case GearPower.ButoNgNinuno: return "Kills can raise an ancestor's ghost (30%) that flies into another enemy.";
            case GearPower.UhawNgAswang: return "Every hit drinks 1 HP back (up to 5 per second).";
            case GearPower.GabayNgAnito: return "Every 4 s a guardian spirit flies out and hits the nearest enemy.";
            case GearPower.MataNgDilim: return "Cursed enemies explode in shadow when they die, cursing those nearby.";
            case GearPower.HiningaNgKamatayan: return "Your hits reap normal enemies below 12% HP.";
            case GearPower.PusongAswang: return "Below 50% HP: +25% damage (blood rage).";
            case GearPower.BasbasNgDiwata: return "Every 12 s a spirit blessing blocks the next hit completely.";
            default: return "";
        }
    }

    // Icon index (into the magic book's 20 skill icons: 0-4 fire, 5-9 water, 10-14 earth, 15-19 air).
    public static int PowerIcon(GearPower power)
    {
        switch (power)
        {
            case GearPower.BakasNgApoy: return 0;
            case GearPower.LamigNaHakbang: return 8;
            case GearPower.Kislap: return 17;
            case GearPower.LasonSaDugo: return 12;
            case GearPower.BilisNgHangin: return 16;
            case GearPower.BatongBalat: return 10;
            case GearPower.Agos: return 6;
            case GearPower.Sinag: return 4;
            case GearPower.PusoNgBulkan: return 2;
            case GearPower.LuhaNgBuwan: return 9;
            case GearPower.MataNgBagyo: return 15;
            case GearPower.NgipinNgSawa: return 11;
            case GearPower.HiningaNgDagat: return 5;
            case GearPower.GaanNgBalahibo: return 19;
            case GearPower.UgatNgLupa: return 13;
            case GearPower.PangalawangBuhay: return 14;
            // 20+ = the painted swordsman skill icons
            case GearPower.AninoNgGabi: return 20 + 8;
            case GearPower.ButoNgNinuno: return 20 + 36;
            case GearPower.UhawNgAswang: return 20 + 23;
            case GearPower.GabayNgAnito: return 20 + 18;
            case GearPower.MataNgDilim: return 20 + 30;
            case GearPower.HiningaNgKamatayan: return 20 + 42;
            case GearPower.PusongAswang: return 20 + 33;
            case GearPower.BasbasNgDiwata: return 20 + 15;
            default: return 0;
        }
    }

    // What 3+ matching elements do ("Bisa ng ...").
    public static string SetText(Element element)
    {
        switch (element)
        {
            case Element.Fire: return "hits can explode in flames (burn)";
            case Element.Ice: return "hits can burst into frost (slow)";
            case Element.Lightning: return "hits can call thunder from the sky";
            case Element.Poison: return "hits can burst into poison clouds";
            case Element.Water: return "hits can splash water and heal you";
            case Element.Wind: return "hits can blow up a cutting whirlwind";
            case Element.Earth: return "hits can raise rock spikes";
            case Element.Light: return "hits can burst into holy light";
            case Element.Dark: return "hits can burst into cursing shadow";
            case Element.Death: return "hits can raise grave-light that reaps the weak";
            case Element.Blood: return "hits can splash blood and heal you";
            case Element.Spirit: return "hits can release chasing spirits";
            default: return "";
        }
    }
}
