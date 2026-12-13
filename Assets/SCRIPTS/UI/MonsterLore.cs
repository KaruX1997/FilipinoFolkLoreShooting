using System.Collections.Generic;

// The magic book's HALIMAW page: the name, title and story of every Elite and Boss, looked up by prefab name.
// To rename a monster on screen, change its `name` here (the prefab can keep its file name).
public static class MonsterLore
{
    public class Entry
    {
        public string prefab;   // prefab file name, e.g. "Boss_Medusa"
        public string name;     // shown in the book
        public string title;    // epithet under the name
        public string bio;      // the story
        public string English => EnglishNames.TryGetValue(prefab, out string e) ? e : "";
    }

    // What each folklore monster is in plain English (shown under its name in the book).
    private static readonly Dictionary<string, string> EnglishNames = new Dictionary<string, string>
    {
        { "Elite_Orc1", "Mound Goblin" }, { "Elite_LizardKing", "Crocodile King" }, { "Elite_EarthGolem", "Earth Golem" },
        { "Elite_LavaGolem", "Lava Golem" }, { "Elite_DrakeLord", "Dragon-bird" }, { "Elite_Onre", "Ghost" },
        { "Elite_Yurei", "Weeping Ghost" }, { "Elite_BloodKnight", "Blood Knight" },
        { "Mob_VineWeep", "Forest Dwarf" }, { "Mob_IceGolem", "Ice Giant" }, { "Mob_LavaGolem", "Lava Golem" }, { "Mob_Minotaur", "Tree Giant" }, { "Mob_Medusa", "Gorgon" },
        { "Boss_VineWeep", "Forest Dwarf Spirit" }, { "Boss_Minotaur", "Tree Giant" }, { "Boss_Medusa", "Gorgon" },
        { "Boss_DarkOracle", "Witch" }, { "Boss_Santelmo", "Fire Spirit" }, { "Boss_RedDragon", "Moon-eating Dragon" },
        { "Boss_GraveReaper", "Soul Reaper" }, { "Boss_CryptReaper", "Death" }, { "Boss_IceGolem", "Laughing Giant" },
        { "Boss_IceJinn", "Frost Healer" }, { "Boss_Dracula", "Vampire" }, { "Boss_Demon", "Demon Lord" },
    };

    public static readonly Entry[] All =
    {
        // ---- Elites
        E("Elite_Orc1", "Nuno sa Punso", "Old Spirit of the Anthill",
          "The old one of the anthill mound - step on his home without saying 'tabi-tabi po' and he leads raids on the villages at the edge of the woods. He steals sheep and tools, " +
          "then hides in the treeline. Small, but he never fights alone for long."),
        E("Elite_Orc2", "Orc Captain", "Warband Leader of the Enchanted Forest",
          "He came for the glowing crystals of the enchanted wood and stayed for the fighting. His warband now guards the " +
          "fairy springs for the Kapre, in return for a share of the magic."),
        E("Elite_LizardKing", "Lolong (Buwaya)", "Crocodile King of the Sunken Canals",
          "Ruler of the cold-blooded tribe that lives in the flooded temple canals. He bows only to the daughter of Zuma, whose gaze " +
          "turned his rivals to stone. Ice and water slow his old blood."),
        E("Elite_EarthGolem", "Tigbalang", "Warden of the Cave Ruins",
          "A guardian of living rock, carved by miners who dug too deep. When the mine collapsed it kept walking the " +
          "tunnels, crushing anything that comes near the witch's cavern."),
        E("Elite_LavaGolem", "Mameleu", "Heart of the Volcano Slopes",
          "Molten stone given a body by the volcano's anger. It wades through lava as if it were water. Water and ice " +
          "crust its skin and slow it down."),
        E("Elite_DrakeLord", "Minokawa", "First-born of the Bakunawa",
          "The great dragon-bird, eldest of the Bakunawa's brood, already breathing fire hot enough to melt iron. He leads the baby dragons " +
          "and lava golems, and he follows his master all the way down to the Curse Land."),
        E("Elite_Onre", "Multo", "Restless Ghost of the Graveyard",
          "A spirit that could not leave this world because of a wrong done to it in life. It drifts between the graves at " +
          "night and floats over open pits. Light and spirit magic send it back."),
        E("Elite_Yurei", "White Lady", "Weeping Spirit of the Catacombs",
          "A pale ghost in white, bound to the bones below the old church. Her crying echoes through the tunnels. She guards " +
          "the way to Kamatayan's throne."),
        E("Elite_BlueDrake", "Blue Drake", "Frost-winged Hunter of the Snow Field",
          "A young dragon with scales the colour of deep ice. It hunts slimes and travellers across the frozen lake, " +
          "then rests at the feet of the Bungisngis."),
        E("Elite_FrostDrake", "Frost Drake", "Breath of the Frozen Cave",
          "An old white dragon whose breath freezes the air itself. It nests among the crystal pillars and serves the " +
          "Albularyo, who promised it a winter without end."),
        E("Mob_VineWeep", "Duwende", "Sprout of the Old Balete",
          "A young duwende grown from the old spirit's roots. Small, but its poison is the same."),
        E("Mob_Minotaur", "Kapre", "Young Giant of the Glade",
          "A young kapre, not yet tall enough to sit in the great trees. It charges at anything that smells of the village."),
        E("Mob_Medusa", "Anak ni Zuma", "Serpent Sister",
          "One of Zuma's younger daughters. Her gaze is weaker than her sister's, but it still turns you to stone."),
        E("Mob_IceGolem", "Bungisngis", "Young Laughing Giant",
          "A smaller laughing giant of ice that follows its elder through the frozen cave."),
        E("Mob_LavaGolem", "Mameleu", "Ember of the Volcano",
          "A small walking lump of molten rock, broken off the great Mameleu."),
        E("Elite_BloodKnight", "Mandurugo", "Sworn Blade of the Aswang",
          "Once a great warrior, raised from the dead in red armour to guard the castle halls. He has no blood of his own, " +
          "only the Aswang's will. Fire and holy water break him."),

        // ---- Bosses
        B("Boss_VineWeep", "Duwende", "Old Spirit of the Forest Edge",
          "The duwende of the old balete, grown into the tree it guarded. Cross its mound without saying 'tabi-tabi po' and " +
          "its curse rots you from the inside - only the healing herbs of the clearing cure it, and a babaylan's blood " +
          "is too pure to poison. Its roots drink the forest pond and heal it while it fights; sunlight only feeds it."),
        B("Boss_Minotaur", "Kapre", "Smoking Giant of the Moon Glade",
          "The kapre of the old balete: a horned giant who sits in the great trees smoking a cigar as long as an arm. " +
          "Travelers who smell his smoke walk in circles until morning. The fairies' magic feeds his strength, and the " +
          "duwende's sprouts grow wherever he walks. Lightning scatters him; stone can't stop his horns."),
        B("Boss_Medusa", "Anak ni Zuma", "Serpent Daughter of the Old Ruins",
          "The snake-haired daughter of Zuma, the serpent lord who slept under the old temple. Her gaze turns warriors into " +
          "the statues that line her halls, and the serpents in her hair whisper her father's hunger. Death magic finds " +
          "her mortal half; darkness only feeds her curse."),
        B("Boss_DarkOracle", "Mangkukulam", "Witch of the Cave Ruins",
          "A mangkukulam - a Filipino witch who curses people from afar with dolls, herbs and whispered spells. Chased out " +
          "of the village, she hid deep in the cave ruins and brews her curses in the dark, throwing hexed stones at anyone " +
          "who finds her. The light shafts burn her. Hurt her and draw blood, and her curse breaks; death spells are her own craft."),
        B("Boss_Santelmo", "Santelmo", "Living Flame of the Volcano",
          "The wandering fireball of Filipino legend, said to be the soul of someone who died by fire. On the volcano it " +
          "grew huge. It floats over lava. Earth smothers it; spirit magic does nothing to a soul."),
        B("Boss_RedDragon", "Bakunawa", "Moon-eater of the Lava Core",
          "The serpent-dragon of the old tales, who rises from the deep to swallow the moon. Driven from the sea, it coiled " +
          "into the molten heart of the mountain, and its brood guards the core while it rests. When it takes to the air, " +
          "fire falls from the sky - everywhere but its own shadow. Its scales melt frost away, but water cools its rage."),
        B("Boss_GraveReaper", "Taga-sundo", "Fetcher of Souls",
          "The taga-sundo - the one who comes to fetch the dying. He walks between the tombstones for the souls that " +
          "refused to leave, with restless ghosts drifting at his side. Stand too close when he passes judgement and he " +
          "takes your soul with him. The wind tears his shroud; storms are his weather."),
        B("Boss_CryptReaper", "Kamatayan", "Death below the Catacombs",
          "Kamatayan - Death itself, master of the taga-sundo. He sits on a throne of bones over a bottomless pit and drags " +
          "the living to him with a chain of grave iron; only stone between you and him stops it. Cold makes his old " +
          "bones brittle; fire can't touch him any more."),
        B("Boss_IceGolem", "Bungisngis", "Laughing Giant of the White Field",
          "The one-eyed laughing giant, frozen into a walking mountain of ice. It wakes when the snow falls and laughs as it crushes. The slimes and blue dragons of the snow field gather " +
          "around it for its cold. Break the spirit that moves it; the blizzard winds only make it stronger."),
        B("Boss_IceJinn", "Albularyo", "Frost Healer of the Frozen Hollow",
          "Once the village albularyo, the healer every mother ran to. He traded his remedies to the winter spirits for a " +
          "cure to death, and they froze his heart instead. Now he floats over the chasms of the frozen cave, casting the " +
          "old healing words backwards. He fears the dark; water just freezes into him."),
        B("Boss_Dracula", "Aswang", "Blood Lord of the Castle",
          "The oldest aswang, who stopped hiding in the village and took a castle for his own. By day a pale nobleman, by " +
          "night he drinks the life out of the land and raises knights from the dead to guard his throne. When he is " +
          "hurt, he feeds - keep drinking your potions and keep cutting. Fire is his end; poison means nothing to dead blood."),
        B("Boss_Demon", "Sitan", "Lord of Kasamaan, Source of the Curse",
          "Sitan, ruler of Kasamaan - the underworld of the old Tagalogs. His wound rots the land. Every curse in this game flows from him - the ghosts, the vampires, the angry " +
          "dragons. Beat him and the curse is broken. Holy light cuts through him; blood is his offering."),
    };

    private static Entry E(string prefab, string name, string title, string bio) => new Entry { prefab = prefab, name = name, title = title, bio = bio };
    private static Entry B(string prefab, string name, string title, string bio) => new Entry { prefab = prefab, name = name, title = title, bio = bio };

    private static Dictionary<string, Entry> byPrefab;

    public static Entry Of(string prefabName)
    {
        if (byPrefab == null)
        {
            byPrefab = new Dictionary<string, Entry>();
            foreach (Entry e in All) byPrefab[e.prefab] = e;
        }
        if (prefabName == null) return null;
        return byPrefab.TryGetValue(prefabName.Replace("(Clone)", "").Trim(), out Entry entry) ? entry : null;
    }
}
