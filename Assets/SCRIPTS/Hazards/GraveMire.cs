using UnityEngine;

// Grave mire (Stage 7): dark bog water that slows (like all water) - and now and then a dead hand reaches up
// and holds the hero for a moment. Added by Room/BlueprintBuilder to a RoomBlueprint.mire room's water.
public class GraveMire : MonoBehaviour
{
    public static Sprite HandSprite;   // from the stage kit's dead-arm prop
    public float check = 1.8f;
    public float grabChance = 0.35f;
    public int damage = 7;   // was 5

    [HideInInspector] public WaterArt art;
    private float timer = 1.5f;

    void Update()
    {
        if (art == null) return;
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = check;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null || !art.Slows(player.transform.position) || Random.value > grabChance) return;
        StartCoroutine(Grab(player));
    }

    private System.Collections.IEnumerator Grab(GameObject player)
    {
        PlayerController controller = player.GetComponent<PlayerController>();
        PlayerHealth health = player.GetComponent<PlayerHealth>();
        GameObject hand = null;
        if (HandSprite != null)
        {
            hand = new GameObject("GraveHand");
            hand.transform.position = player.transform.position + new Vector3(0.3f, -0.5f, 0f);
            SpriteRenderer sr = hand.AddComponent<SpriteRenderer>();
            sr.sprite = HandSprite;
            sr.sortingOrder = 1;
            hand.transform.localScale = Vector3.one * (1.1f / Mathf.Max(0.1f, HandSprite.bounds.size.y));
        }
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.splash, player.transform.position + new Vector3(0f, -0.4f, 0f), 0f, 0.8f, 18f,
                                          color: new Color(0.5f, 0.6f, 0.55f, 1f));
        if (health != null)
        {
            health.TakeDamage(HazardPower.Scale(damage), Element.Death);
            DamagePopup.ShowAbove(health, "GRABBED!", new Color(0.7f, 0.85f, 0.75f, 1f));
        }
        if (controller != null) controller.speedMultiplier = 0f;
        yield return new WaitForSeconds(0.8f);
        if (controller != null && controller.speedMultiplier == 0f) controller.speedMultiplier = 1f;
        if (hand != null) Destroy(hand);
    }
}
