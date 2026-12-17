using System;
using System.Collections.Generic;
using UnityEngine;

public class Station : Interactable
{
    public GameObject foodPos1;
    public GameObject foodPos2;

    public GameObject food1;
    public GameObject food2;
    public bool useSmoke;
    public AudioClip cookingAudio;
    [Header("FRYER")]
    public bool useOil;
    public int maxOil = 10;
    int oilLeft = 10;
    public GameObject oilMesh;

    protected override void ExecuteInteraction(PlayerInteractions playerHand)
    {
        if (playerHand.heldObj)
        {
            if (oilLeft > 0)
            {
                for (int i = 0; i < playerHand.heldObj.GetComponent<Ingredient>().desiredStationsID.Count; i++)
                {
                    if (playerHand.heldObj.GetComponent<Ingredient>().desiredStationsID[i] == itemID)
                    {
                        Debug.Log("Working");
                        audioSrc.clip = cookingAudio;
                        audioSrc.Play();

                        if (GameManager.Instance.tutorialStage == 3 || GameManager.Instance.tutorialStage == 8)
                        {
                            GameManager.Instance.Tut();
                        }

                        if (!food1)
                        {
                            food1 = playerHand.heldObj;
                            playerHand.heldObj = null;

                            food1.GetComponent<Ingredient>().plyrHand = foodPos1;
                            food1.GetComponent<Rigidbody>().detectCollisions = true;
                            food1.GetComponent<Ingredient>().parentStation = this;
                            food1.GetComponent<Ingredient>().stationSlot = 1;

                            food1.GetComponent<Ingredient>().isCooking = true;

                            if (useSmoke)
                            {
                                food1.GetComponent<Ingredient>().smokeParticle.SetActive(true);
                            }
                        }
                        else if (!food2)
                        {
                            food2 = playerHand.heldObj;
                            playerHand.heldObj = null;

                            food2.GetComponent<Ingredient>().plyrHand = foodPos2;
                            food2.GetComponent<Rigidbody>().detectCollisions = true;
                            food2.GetComponent<Ingredient>().parentStation = this;
                            food2.GetComponent<Ingredient>().stationSlot = 2;

                            food2.GetComponent<Ingredient>().isCooking = true;

                            if (useSmoke)
                            {
                                food2.GetComponent<Ingredient>().smokeParticle.SetActive(true);
                            }
                        }

                        if (useOil)
                        {
                            oilLeft--;
                            if (oilLeft == 0)
                            {
                                oilMesh.SetActive(false);
                                if (food1) food1.GetComponent<Ingredient>().isCooking = false;
                                if (food2) food2.GetComponent<Ingredient>().isCooking = false;
                            }
                        }
                        return;
                    }
                    else
                    {
                        Debug.Log("no se puede cocinar esto aqui");
                    }
                }
            }

            if (playerHand.heldObj.GetComponent<Ingredient>().itemID == "oil" && oilLeft < maxOil)
            {
                Destroy(playerHand.heldObj);
                playerHand.heldObj = null;
                oilLeft = maxOil;

                oilMesh.SetActive(true);
                if (food1) food1.GetComponent<Ingredient>().isCooking = true;
                if (food2) food2.GetComponent<Ingredient>().isCooking = true;
            }
        }
    }

    public void CookIngredient(int slot)
    {
        if (GameManager.Instance.tutorialStage == 4)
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
            food1.GetComponent<Ingredient>().parentStation = this;
            food1.GetComponent<Ingredient>().stationSlot = 1;

            food1.GetComponent<Ingredient>().isCooking = true;

            if (useSmoke)
            {
                food1.GetComponent<Ingredient>().smokeParticle.SetActive(true);
            }
        }
        else if (slot == 2)
        {
            result = food2.GetComponent<Ingredient>().result;
            Destroy(food2);

            food2 = Instantiate(result);

            food2.GetComponent<Ingredient>().plyrHand = foodPos2;
            food2.GetComponent<Rigidbody>().detectCollisions = true;
            food2.GetComponent<Ingredient>().parentStation = this;
            food2.GetComponent<Ingredient>().stationSlot = 2;

            food2.GetComponent<Ingredient>().isCooking = true;

            if (useSmoke)
            {
                food2.GetComponent<Ingredient>().smokeParticle.SetActive(true);
            }
        }

        if (useOil)
        {
            oilLeft--;
            if (oilLeft == 0)
            {
                oilMesh.SetActive(false);
                food1.GetComponent<Ingredient>().isCooking = false;
                food2.GetComponent<Ingredient>().isCooking = false;
            }
        }
    }

}
