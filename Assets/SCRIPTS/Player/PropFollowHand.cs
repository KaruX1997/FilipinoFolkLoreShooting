using UnityEngine;

// Keeps a hand-held prop (weapon / shield) glued to a hand point on the active rig, so it
// stays in the hand while the arm swings instead of rotating in place. Does nothing until a
// target is assigned (CharacterSelectManager sets it when Bagani's painted rig is picked).
public class PropFollowHand : MonoBehaviour
{
    public Transform target;

    void LateUpdate()
    {
        if (target != null)
        {
            transform.position = target.position;
        }
    }
}
