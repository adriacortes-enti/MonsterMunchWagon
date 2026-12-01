using UnityEngine;

public class PlayerEconomy : MonoBehaviour
{
    public int currency = 0;
    
    public void GetMoney(int amount)
    {
        currency += amount;
    }

    bool AttemptBuy()
    {

        return false;
    }
}
