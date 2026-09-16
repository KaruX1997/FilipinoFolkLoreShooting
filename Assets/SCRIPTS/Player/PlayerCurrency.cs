using UnityEngine;

public class PlayerCurrency : MonoBehaviour
{
    public int relics;

    public void AddRelics(int amount)
    {
        relics += amount;
    }

    public bool SpendRelics(int amount)
    {
        if (relics < amount)
        {
            return false;
        }

        relics -= amount;
        return true;
    }
}
