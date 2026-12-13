using UnityEngine;

// Throws a poison flask (damage-over-time + slow) in the aim direction on E.
// Originally Babaylan's E; now Pintados' E — the flask/zone logic itself doesn't care
// which character throws it.
public class PoisonThrowSkill : MonoBehaviour
{
    public PlayerEnergy energy;
    public GameObject flaskPrefab;
    public float skillEnergyCost = 5f;
    public float cooldown = 4f;   // cheap to spam, but one net every 4 s
    private float readyAt;
    public float throwOffset = 0.75f;

    // The flask flashes into the off-hand during the throw and vanishes again afterward.
    // For now that's all this is — a hand flash, not a real held-then-released item — since
    // that needs a proper throw animation (item visibly leaving the hand) to look right.
    // Slower and wider than the gun's recoil pose, so it reads as a windup/throw, not a shot.
    public GameObject flaskVisual;
    public float throwSwingAngle = 60f;
    public float throwSwingDuration = 0.4f;

    private PlayerShooter shooter;
    private PlayerWalkAnimator walkAnimator;
    private float flaskVisibleTimer;

    void Start()
    {
        shooter = GetComponent<PlayerShooter>();
        walkAnimator = GetComponent<PlayerWalkAnimator>();

        if (flaskVisual != null)
        {
            flaskVisual.SetActive(false);
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;   // loading screen is up

        if (Input.GetKeyDown(KeyCode.E) && energy != null)
        {
            if (Time.time < readyAt) HeroHUD.SkillBlocked(KeyCode.E, "NET IN " + (readyAt - Time.time).ToString("0.0") + "s");
            else if (energy.TrySpend(skillEnergyCost)) { readyAt = Time.time + cooldown; ThrowFlask(); }
            else HeroHUD.SkillBlocked(KeyCode.E, HeroHUD.Need(skillEnergyCost * energy.costMultiplier));
        }

        if (flaskVisibleTimer > 0f)
        {
            flaskVisibleTimer -= Time.deltaTime;

            if (flaskVisibleTimer <= 0f && flaskVisual != null)
            {
                flaskVisual.SetActive(false);
            }
        }
    }

    private void ThrowFlask()
    {
        GameAudio.Play(Sfx.SwordSwing, 0.6f, 1.3f);   // the net flies (lands in PoisonZone)
        if (flaskPrefab == null || shooter == null) return;

        if (walkAnimator != null)
        {
            walkAnimator.TriggerAttack(throwSwingAngle, throwSwingDuration);
        }

        if (flaskVisual != null)
        {
            flaskVisual.SetActive(true);
            flaskVisibleTimer = throwSwingDuration;
        }

        HeroHUD.SkillUsed(KeyCode.E);

        Vector2 direction = shooter.AimDirection;
        Vector3 spawnPosition = transform.position + (Vector3)(direction * throwOffset);

        GameObject flask = Instantiate(flaskPrefab, spawnPosition, Quaternion.identity);
        flask.GetComponent<PoisonFlask>().SetDirection(direction);

        HeroSpriteAnimator hero = GetComponentInChildren<HeroSpriteAnimator>();
        if (hero != null) hero.PlaySkill();
    }
}
