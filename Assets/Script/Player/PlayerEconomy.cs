using UnityEngine;

public class PlayerEconomy : MonoBehaviour
{
    public int currency = 0;
    public UIMoney uIMoney;
    
    public void GetMoney(int amount)
    {
        currency += amount;
        uIMoney.UpdateMoney(currency);
    }

    bool AttemptBuy()
    {

        return false;
    }
}
