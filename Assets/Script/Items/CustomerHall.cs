using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class CustomerHall : Interactable
{
    public TextMeshPro txtBox1;
    public TextMeshPro txtBox2;
    public TextMeshPro txtBox3;

    [Serialize]
    //TODO future: Make different pools for each type of food (main, sides and drinks)
    public List<Ingredient> ordersPool;
    public List<Ingredient> orders;
    public List<bool> ordersStatus;
    public Ingredient completed;
    public PlayerEconomy playerEconomy;

    private void Start()
    {
        UpdateCustomer();
    }

    protected override void Update()
    {
        base.Update(); //run parent update

        
    }

    protected override void ExecuteInteraction(PlayerInteractions playerHand)
    {
        for (int i = 0; i < orders.Count; i++)
        {
            if (playerHand.heldObj && playerHand.heldObj.GetComponent<Ingredient>().itemID == orders[i].itemID)
            {
                Destroy(playerHand.heldObj);
                playerEconomy.GetMoney(orders[i].price);
                ordersStatus[i] = true;
                
                orders[i] = completed;
                UpdateCustomer();
                return;
            }
        }
    }

    void UpdateCustomer()
    {
        for (int i = 0; i < orders.Count; i++)
        {
            switch (i)
            {
                case 0:
                    if (orders[i].itemID == "debug_completed") txtBox1.fontStyle = FontStyles.Strikethrough;
                    break;
                case 1:
                    if (orders[i].itemID == "debug_completed") txtBox2.fontStyle = FontStyles.Strikethrough;
                    break;
                case 2:
                    if (orders[i].itemID == "debug_completed") txtBox3.fontStyle = FontStyles.Strikethrough;
                    break;
            }
        }

        bool isDone = false;

        for (int i = 0; i < ordersStatus.Count; i++)
        {
            if (ordersStatus[i]) isDone = true;
            else
            {
                isDone = false;
                break;
            }
        }

        //reset customer once completed
        if (isDone)
        {
            orders = new List<Ingredient>();
            ordersStatus = new List<bool>();

            for (int i = 0; i < Random.Range(1, 4); i++) //entre 1 o 3 pedidos
            {
                orders.Add(ordersPool[Random.Range(0, ordersPool.Count)]);
            }

            for (int i = 0; i < 3; i++)
            {
                switch (i)
                {
                    case 0:
                        if (i < orders.Count)
                        {
                            txtBox1.text = orders[i].itemTitle;
                            txtBox1.fontStyle = FontStyles.Normal;
                        }
                        else txtBox1.text = "";
                        break;
                    case 1:
                        if (i < orders.Count)
                        {
                            txtBox2.text = orders[i].itemTitle;
                            txtBox2.fontStyle = FontStyles.Normal;
                        }
                        else txtBox2.text = "";
                        break;
                    case 2:
                        if (i < orders.Count)
                        {
                            txtBox3.text = orders[i].itemTitle;
                            txtBox3.fontStyle = FontStyles.Normal;
                        }
                        else txtBox3.text = "";
                        break;
                }
            }

            for (int i = 0; i < orders.Count; i++)
            {
                ordersStatus.Add(false);
            }
        }
    }
}
