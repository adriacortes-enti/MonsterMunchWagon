using System;
using System.Collections.Generic;
using UnityEngine;

public class DrinkStation : Interactable
{
    public GameObject foodPos1;
    public GameObject foodPos2;
    public GameObject food1;
    public GameObject food2;
    public UIDrinks ui;
    public int maxSoda = 15;
    public int soda = 15;
    public int maxStrawberry = 15;
    public int strawberry = 15;
    public int maxWater = 15;
    public int water = 15;
    public int ice;


    protected override void ExecuteInteraction(PlayerInteractions playerHand)
    {
        if (playerHand.heldObj)
        {
            if (playerHand.heldObj.GetComponent<Ingredient>().itemID == "ice")
            {
                Destroy(playerHand.heldObj);
                ice++;

                if (GameManager.Instance.tutorialStage == 15)
                {
                    GameManager.Instance.Tut();
                }
                return;
            }

            for (int i = 0; i < playerHand.heldObj.GetComponent<Ingredient>().desiredStationsID.Count; i++)
            {
                if (playerHand.heldObj.GetComponent<Ingredient>().desiredStationsID[i] == itemID)
                {
                    Debug.Log("Working");

                    if (!food1)
                    {
                        food1 = playerHand.heldObj;
                        playerHand.heldObj = null;

                        food1.GetComponent<Ingredient>().plyrHand = foodPos1;
                        food1.GetComponent<Rigidbody>().detectCollisions = true;
                        food1.GetComponent<Ingredient>().parentDrinkStation = this;
                        food1.GetComponent<Ingredient>().stationSlot = 1;

                        ui.drinkStation = this;
                        ui.currIng = food1.GetComponent<Ingredient>();
                        ui.gameObject.SetActive(true);
                    }
                    else if (!food2)
                    {
                        food2 = playerHand.heldObj;
                        playerHand.heldObj = null;

                        food2.GetComponent<Ingredient>().plyrHand = foodPos2;
                        food2.GetComponent<Rigidbody>().detectCollisions = true;
                        food2.GetComponent<Ingredient>().parentDrinkStation = this;
                        food2.GetComponent<Ingredient>().stationSlot = 2;

                        ui.drinkStation = this;
                        ui.currIng = food2.GetComponent<Ingredient>();
                        ui.gameObject.SetActive(true);
                    }
                    return;
                }
                else
                {
                    Debug.Log("no se puede cocinar esto aqui");
                }
            }
        }
    }

    public void CookIngredient(int slot)
    {
        if (GameManager.Instance.tutorialStage == 17)
        {
            GameManager.Instance.Tut();
        }

        GameObject result;
        if (slot == 1)
        {
            result = food1.GetComponent<Ingredient>().result;
            Destroy(food1);

            food1 = Instantiate(result);

            food1.GetComponent<Ingredient>().plyrHand = foodPos1;
            food1.GetComponent<Rigidbody>().detectCollisions = true;
            food1.GetComponent<Ingredient>().parentDrinkStation = this;
            food1.GetComponent<Ingredient>().stationSlot = 1;

            food1.GetComponent<Ingredient>().isCooking = true;
        }
        else
        {
            result = food2.GetComponent<Ingredient>().result;
            Destroy(food2);

            food2 = Instantiate(result);

            food2.GetComponent<Ingredient>().plyrHand = foodPos2;
            food2.GetComponent<Rigidbody>().detectCollisions = true;
            food2.GetComponent<Ingredient>().parentDrinkStation = this;
            food2.GetComponent<Ingredient>().stationSlot = 2;

            food2.GetComponent<Ingredient>().isCooking = true;
        }
    }


}
