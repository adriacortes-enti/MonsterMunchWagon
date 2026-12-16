using TMPro;
using UnityEngine;

public class BuyButton : MonoBehaviour
{
    GameManager gm;
    public TMP_Text txt;
    public TMP_Text txtPrice;
    public string id;
    public int price;

    private void Start()
    {
        gm = GameManager.Instance;
        txtPrice.text = "$" + price;
    }
    private void Update()
    {
        UpdateAmount();
    }

    public void Buy()
    {
        if (gm.hasPlayedTutorial)
        {
            switch (id)
            {
                case "meat":
                    if (gm.currency >= price)
                    {
                        gm.GetMoney(-price);
                        gm.meatAm++;
                    }
                    break;
                case "sausage":
                    if (gm.currency >= price)
                    {
                        gm.GetMoney(-price);
                        gm.sausageAm++;
                    }
                    break;
                case "bun":
                    if (gm.currency >= price)
                    {
                        gm.GetMoney(-price);
                        gm.bunsAm++;
                    }
                    break;
                case "fries_frozen":
                    if (gm.currency >= price)
                    {
                        gm.GetMoney(-price);
                        gm.friesAm++;
                    }
                    break;
                case "case":
                    if (gm.currency >= price)
                    {
                        gm.GetMoney(-price);
                        gm.bagAm++;
                    }
                    break;
                case "oil":
                    if (gm.currency >= price)
                    {
                        gm.GetMoney(-price);
                        gm.oilCanAm++;
                    }
                    break;
                case "cup":
                    if (gm.currency >= price)
                    {
                        gm.GetMoney(-price);
                        gm.cupAm++;
                    }
                    break;
                case "ice":
                    if (gm.currency >= price)
                    {
                        gm.GetMoney(-price);
                        gm.iceAm++;
                    }
                    break;
            }
        }
        else
        {
            switch (id)
            {
                case "ice":
                    if (gm.currency >= price)
                    {
                        gm.GetMoney(-price);
                        gm.iceAm++;
                    }
                    break;
            }
        }

    }

    void UpdateAmount()
    {
        switch (id)
        {
            case "meat":
                txt.text = "x" + gm.meatAm;
                break;
            case "sausage":
                txt.text = "x" + gm.sausageAm;
                break;
            case "bun":
                txt.text = "x" + gm.bunsAm;
                break;
            case "fries_frozen":
                txt.text = "x" + gm.friesAm;
                break;
            case "case":
                txt.text = "x" + gm.bagAm;
                break;
            case "oil":
                txt.text = "x" + gm.oilCanAm;
                break;
            case "cup":
                txt.text = "x" + gm.cupAm;
                break;
            case "ice":
                txt.text = "x" + gm.iceAm;
                break;
        }
    }
}
