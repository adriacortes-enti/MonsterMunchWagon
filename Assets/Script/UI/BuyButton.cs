using TMPro;
using UnityEngine;

public class BuyButton : MonoBehaviour
{
    GameManager gm;
    public TMP_Text txt;
    public string id;

    private void Start()
    {
        gm = GameManager.Instance;
    }
    private void Update()
    {
        UpdateAmount();
    }

    public void Buy()
    {
        switch (id)
        {
            case "meat":
                if (gm.currency >= 10)
                {
                    gm.GetMoney(-10);
                    gm.meatAm++;
                }
                break;
            case "sausage":
                if (gm.currency >= 5)
                {
                    gm.GetMoney(-5);
                    gm.sausageAm++;
                }
                break;
            case "bun":
                if (gm.currency >= 3)
                {
                    gm.GetMoney(-3);
                    gm.bunsAm++;
                }
                break;
            case "fries_frozen":
                if (gm.currency >= 5)
                {
                    gm.GetMoney(-5);
                    gm.friesAm++;
                }
                break;
            case "case":
                if (gm.currency >= 3)
                {
                    gm.GetMoney(-3);
                    gm.bagAm++;
                }
                break;
            case "oil":
                if (gm.currency >= 15)
                {
                    gm.GetMoney(-15);
                    gm.oilCanAm++;
                }
                break;
            case "cup":
                if (gm.currency >= 3)
                {
                    gm.GetMoney(-3);
                    gm.cupAm++;
                }
                break;
            case "ice":
                if (gm.currency >= 3)
                {
                    gm.GetMoney(-3);
                    gm.iceAm++;
                }
                break;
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
