// The kinds of room a stage can contain. Portals show one of these so the player
// knows what's behind them. See Docs/Stage_Design.md, section C.
public enum RoomType
{
    Start,      // safe room at the beginning of a stage, portals open right away
    Combat,     // normal fight
    Elite,      // fight with one big, tough enemy; clearing it drops a free loot box
    Event,      // hazards / puzzles / escape rooms (not built yet, weight 0)
    Loot,       // no enemies, one free loot box
    Shop,       // no enemies, loot boxes for sale (relics)
    Shrine,     // no enemies, a shrine that heals you to full once
    Boss,       // mini-boss, or the chapter boss on the last stage
    NextStage,  // the portal that appears after a boss, leads to the next stage
    Treasure    // rare side room: a gauntlet of traps with a better reward at the end
}
