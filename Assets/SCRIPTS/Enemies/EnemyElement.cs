using UnityEngine;

// Optional: a monster's own twist on its stage's element chart (ElementChart).
// These are checked before the stage's weak/resist lists.
public class EnemyElement : MonoBehaviour
{
    public Element[] extraWeak;
    public Element[] extraResist;
}
