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
    public List<Ingredient> ordersPool;
    public List<Ingredient> snacksPool;
    public List<Ingredient> drinksPool;
    public List<Ingredient> orders;
    public List<bool> ordersStatus;
    public Ingredient completed;
    public bool useTime;
    public float orderTimeLimit = 60f;
    public float orderTimeRemaining;
    public List<Interactable> stations;
    int type;

    private void Start()
    {
        GameManager.Instance.hall = this;
        UpdateCustomer();
    }

    protected override void Update()
    {
        base.Update(); //run parent update

        if (!useTime || orders.Count == 0) return;

        orderTimeRemaining -= Time.deltaTime;
        GameManager.Instance.timer.fillAmount = Mathf.Clamp01(orderTimeRemaining / orderTimeLimit);
        if (orderTimeRemaining <= 0f)
        {
            for (int i = 0; i < ordersStatus.Count; i++)
            {
                ordersStatus[i] = true;
            }

            for (int i = 0; i <= 3; i++)
            {
                int random = Random.Range(1, stations.Count);
                stations[random].onFire = true;
                stations[random].fireParticle.SetActive(true);
            }

            UpdateCustomer();
        }
    }

    protected override void ExecuteInteraction(PlayerInteractions playerHand)
    {
        for (int i = 0; i < orders.Count; i++)
        {
            if (playerHand.heldObj && playerHand.heldObj.GetComponent<Ingredient>().itemID == orders[i].itemID)
            {
                if (GameManager.Instance.tutorialStage == 6 || GameManager.Instance.tutorialStage == 11 || GameManager.Instance.tutorialStage == 18)
                {
                    GameManager.Instance.Tut();
                }

                Destroy(playerHand.heldObj);
                GameManager.Instance.GetMoney(orders[i].price);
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

            type = Random.Range(0, 2);

            if (GameManager.Instance.hasPlayedTutorial)
            {
                useTime = true;
            }
            else
            {
                useTime= false;
            }

            if (GameManager.Instance.hasPlayedTutorial && type == 1) //fireman
            {
                int random = Random.Range(1, stations.Count);
                stations[random].onFire = true;
                stations[random].fireParticle.SetActive(true);
            }

            if (GameManager.Instance.tutorialStage == 0 && !GameManager.Instance.hasPlayedTutorial)
            {
                orders.Add(ordersPool[0]);
            }
            else if (GameManager.Instance.tutorialStage == 7)
            {
                orders.Add(ordersPool[2]);
                orders.Add(snacksPool[0]);
                orders.Add(drinksPool[3]);
            }
            else
            {
                int numOrders = Random.Range(1, 4); //entre 1 o 3 pedidos
                for (int i = 0; i < numOrders; i++)
                {
                    switch (i)
                    {
                        case 0:
                            orders.Add(ordersPool[Random.Range(0, ordersPool.Count)]);
                            break;
                        case 1:
                            orders.Add(snacksPool[Random.Range(0, snacksPool.Count)]);
                            break;
                        case 2:
                            orders.Add(drinksPool[Random.Range(0, drinksPool.Count)]);
                            break;
                    }
                }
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

            orderTimeRemaining = orderTimeLimit;
        }
    }
}
