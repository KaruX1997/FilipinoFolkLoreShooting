using UnityEngine;

public class CharacterSelectManager : MonoBehaviour
{
    public GameObject selectPanel;
    public PlayerShield shield;
    public PintadosSkill pintadosSkill;
    public BabaylanSkill babaylanSkill;
    public PoisonThrowSkill poisonThrow;
    public SummonPetSkill summonPet;
    public RoomManager roomManager;
    public PlayerHUD playerHUD;

    // Swapped per character so the held weapon prop matches who you picked.
    public SpriteRenderer weaponVisual;
    public Sprite baganiWeaponSprite;
    public Sprite pintadosWeaponSprite;
    public Sprite babaylanWeaponSprite;

    // Only Bagani carries a shield.
    public GameObject shieldProp;

    // Bagani doesn't fire projectiles at all — he swings his sword via MeleeAttack instead
    // of PlayerShooter. baganiWeapon is only used to label the HUD ("Weapon: Sword Slash").
    public PlayerShooter shooter;
    public MeleeAttack meleeAttack;
    public BulletPool baganiWeapon;

    // Bagani's shield + special slash both draw from energy, so he gets the biggest pool
    // of the three heroes.
    public PlayerEnergy energy;
    public float baganiMaxEnergy = 200f;

    private bool selected;

    void Update()
    {
        if (selected) return;

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SelectBagani();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SelectPintados();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SelectBabaylan();
        }
    }

    private void SelectBagani()
    {
        SetEnabled(shield, true);
        SetEnabled(pintadosSkill, false);
        SetEnabled(babaylanSkill, false);
        SetEnabled(poisonThrow, false);
        SetEnabled(summonPet, false);
        SetEnabled(shooter, false);
        SetEnabled(meleeAttack, true);
        SetWeaponSprite(baganiWeaponSprite);
        SetShieldPropVisible(true);
        SetEnergyLabel("Energy");

        // shooter stays disabled (never fires), but still labels the HUD correctly.
        if (shooter != null && baganiWeapon != null)
        {
            shooter.weapons = new BulletPool[] { baganiWeapon };
        }

        if (energy != null)
        {
            energy.maxEnergy = baganiMaxEnergy;
            energy.currentEnergy = baganiMaxEnergy;
        }

        ConfirmSelection();
    }

    private void SelectPintados()
    {
        SetEnabled(shield, false);
        SetEnabled(pintadosSkill, true);
        SetEnabled(babaylanSkill, false);
        SetEnabled(poisonThrow, true);
        SetEnabled(summonPet, false);
        SetEnabled(shooter, true);
        SetEnabled(meleeAttack, false);
        SetWeaponSprite(pintadosWeaponSprite);
        SetShieldPropVisible(false);
        SetEnergyLabel("Energy");
        ConfirmSelection();
    }

    private void SelectBabaylan()
    {
        SetEnabled(shield, false);
        SetEnabled(pintadosSkill, false);
        SetEnabled(babaylanSkill, true);
        SetEnabled(poisonThrow, false);
        SetEnabled(summonPet, true);
        SetEnabled(shooter, true);
        SetEnabled(meleeAttack, false);
        SetWeaponSprite(babaylanWeaponSprite);
        SetShieldPropVisible(false);
        SetEnergyLabel("Mana");
        ConfirmSelection();
    }

    private void SetEnabled(Behaviour skill, bool isEnabled)
    {
        if (skill != null)
        {
            skill.enabled = isEnabled;
        }
    }

    private void SetWeaponSprite(Sprite sprite)
    {
        if (weaponVisual != null && sprite != null)
        {
            weaponVisual.sprite = sprite;
        }
    }

    private void SetShieldPropVisible(bool isVisible)
    {
        if (shieldProp != null)
        {
            shieldProp.SetActive(isVisible);
        }
    }

    private void SetEnergyLabel(string label)
    {
        if (playerHUD != null)
        {
            playerHUD.energyLabel = label;
        }
    }

    private void ConfirmSelection()
    {
        selected = true;

        if (selectPanel != null)
        {
            selectPanel.SetActive(false);
        }

        if (roomManager != null)
        {
            roomManager.BeginRun();
        }
    }
}
