using UnityEngine;
using TMPro;

public class PlayerHUD : MonoBehaviour
{
    public PlayerEnergy energy;
    public PlayerShield shield;
    public PintadosSkill pintadosSkill;
    public BabaylanSkill babaylanSkill;

    // The "second" ability each character picked up in the Pintados/Babaylan rework —
    // tracked separately so the HUD can show both abilities' status, not just one.
    public MeleeAttack meleeAttack;
    public PoisonThrowSkill poisonThrow;
    public SummonPetSkill summonPet;

    public PlayerShooter shooter;
    public RoomManager roomManager;
    public PlayerCurrency currency;

    public TextMeshProUGUI energyText;
    public TextMeshProUGUI skillStatusText;
    public TextMeshProUGUI secondSkillStatusText;
    public TextMeshProUGUI weaponText;
    public TextMeshProUGUI roomText;
    public TextMeshProUGUI relicsText;
    public TextMeshProUGUI dungeonText;

    // "Energy" for Bagani/Pintados, "Mana" for Babaylan — set by CharacterSelectManager.
    public string energyLabel = "Energy";

    void Update()
    {
        if (energy != null && energyText != null)
        {
            energyText.text = energyLabel + ": " + Mathf.RoundToInt(energy.currentEnergy) + "/" + Mathf.RoundToInt(energy.maxEnergy);
        }

        if (skillStatusText != null)
        {
            // Only one character's kit is enabled at a time; show whichever is active.
            if (shield != null && shield.enabled)
            {
                skillStatusText.text = shield.IsShielded ? "Shield: ACTIVE" : "Shield: Ready";
            }
            else if (pintadosSkill != null && pintadosSkill.enabled)
            {
                skillStatusText.text = pintadosSkill.IsDualWielding ? "Power Shot: ACTIVE" : "Power Shot: Ready";
            }
            else if (babaylanSkill != null && babaylanSkill.enabled)
            {
                bool canCast = energy != null && energy.currentEnergy >= babaylanSkill.skillManaCost;
                skillStatusText.text = canCast ? "Heal: Ready" : "Heal: Charging";
            }
        }

        if (secondSkillStatusText != null)
        {
            if (meleeAttack != null && meleeAttack.enabled)
            {
                bool canCast = energy != null && energy.currentEnergy >= meleeAttack.specialEnergyCost;
                secondSkillStatusText.text = canCast ? "Slash: Ready" : "Slash: Charging";
            }
            else if (poisonThrow != null && poisonThrow.enabled)
            {
                bool canCast = energy != null && energy.currentEnergy >= poisonThrow.skillEnergyCost;
                secondSkillStatusText.text = canCast ? "Poison: Ready" : "Poison: Charging";
            }
            else if (summonPet != null && summonPet.enabled)
            {
                if (summonPet.HasPet)
                {
                    secondSkillStatusText.text = "Summon: ACTIVE";
                }
                else
                {
                    bool canCast = energy != null && energy.currentEnergy >= summonPet.skillManaCost;
                    secondSkillStatusText.text = canCast ? "Summon: Ready" : "Summon: Charging";
                }
            }
        }

        if (shooter != null && weaponText != null)
        {
            weaponText.text = "Weapon: " + shooter.CurrentWeaponName;
        }

        if (roomManager != null && roomText != null)
        {
            // e.g. "Room 2/4 · Elite", "Start", "BOSS"
            RoomType type = roomManager.CurrentRoomType;
            if (type == RoomType.Start) roomText.text = "Start room";
            else if (type == RoomType.Boss) roomText.text = "BOSS";
            else if (type == RoomType.Shop) roomText.text = "Shrine";
            else roomText.text = "Room " + roomManager.CurrentRoomNumber + "/" + roomManager.RoomsBeforeBoss + " - " + type;
        }

        if (currency != null && relicsText != null)
        {
            relicsText.text = "Gold: " + currency.relics;
        }

        if (roomManager != null && dungeonText != null)
        {
            dungeonText.text = "Stage " + roomManager.CurrentDungeonNumber + ": " + roomManager.CurrentStageName;
        }
    }
}
