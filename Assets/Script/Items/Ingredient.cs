using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Ingredient : Interactable
{
    public Station parentStation;
    public DrinkStation parentDrinkStation;
    public int stationSlot;
    public bool isCooking = false;
    public GameObject smokeParticle;
    public float cookTime;
    public GameObject result; //para cocinas
    public GameObject mergeResult; //para fusionar (pan + salchicha)

    public string itemTitle;
    public int price;
    GameManager gm;

    [Serialize]
    public List<string> desiredStationsID;

    public void TrySpawn(PlayerInteractions playerHand)
    {
        gm = GameManager.Instance;
        audioSrc = gameObject.AddComponent<AudioSource>();

        switch (itemID)
        {
            case "meat":
                if (gm.tutorialStage == 2)
                {
                    gm.Tut();
                }

                if (gm.meatAm <= 0)
                {
                    Destroy(gameObject);
                    return;
                }
                gm.meatAm--;
                break;
            case "sausage":
                if (gm.sausageAm <= 0)
                {
                    Destroy(gameObject);
                    return;
                }
                gm.sausageAm--;
                break;
            case "bun":
                if (gm.bunsAm <= 0)
                {
                    Destroy(gameObject);
                    return;
                }
                gm.bunsAm--;
                break;
            case "fries_frozen":
                if (gm.friesAm <= 0)
                {
                    Destroy(gameObject);
                    return;
                }
                gm.friesAm--;
                break;
            case "case":
                if (gm.bagAm <= 0)
                {
                    Destroy(gameObject);
                    return;
                }
                gm.bagAm--;
                break;
            case "oil":
                if (gm.oilCanAm <= 0)
                {
                    Destroy(gameObject);
                    return;
                }
                gm.oilCanAm--;
                break;
            case "cup":
                if (gm.cupAm <= 0)
                {
                    Destroy(gameObject);
                    return;
                }
                gm.cupAm--;
                break;
            case "ice":
                if (gm.iceAm <= 0)
                {
                    Destroy(gameObject);
                    return;
                }
                gm.iceAm--;
                break;
        }

        Interact(playerHand);
    }

    protected override void Update()
    {
        base.Update(); //run parent update

        if (isCooking && result)
        {
            if (cookTime > 0)
            {
                cookTime -= Time.deltaTime;
            }
            else
            {
                isCooking = false;
                if (parentStation) parentStation.CookIngredient(stationSlot);
                else if (parentDrinkStation) parentDrinkStation.CookIngredient(stationSlot);
            }
        }
    }

    public override void Interact(PlayerInteractions playerHand)
    {
        base.Interact(playerHand);

        if (pickUpObject && smokeParticle)
        {
            smokeParticle.SetActive(false);
        }

        //usar desiredStationID con una ID de objeto si los ingredientes sedeben fusionar
        //por ejemplo pan + salchicha
        for (int i = 0; i < playerHand.heldObj.GetComponent<Ingredient>().desiredStationsID.Count; i++)
        {
            if (playerHand.heldObj.GetComponent<Ingredient>().desiredStationsID[i] == itemID)
            {
                if (GameManager.Instance.tutorialStage == 10)
                {
                    GameManager.Instance.Tut();
                }

                GameObject resultTmp;
                resultTmp = playerHand.heldObj.GetComponent<Ingredient>().mergeResult;
                resultTmp = Instantiate(resultTmp);
                Destroy(playerHand.heldObj);

                resultTmp.GetComponent<Interactable>().plyrHand = playerHand.gameObject;
                playerHand.heldObj = resultTmp;

                resultTmp.transform.parent = playerHand.gameObject.transform;
                resultTmp.GetComponent<Rigidbody>().detectCollisions = false;
                resultTmp.GetComponent<Rigidbody>().useGravity = false;

                Destroy(gameObject);
                return;
            }
            else
            {
                Debug.Log("not interacting w " + playerHand.heldObj.GetComponent<Ingredient>().desiredStationsID[i]);
            }
        }
    }

    protected override void ExecuteInteraction(PlayerInteractions playerHand)
    {
        if (GameManager.Instance.tutorialStage == 5)
        {
            GameManager.Instance.Tut();
        }

        if (parentStation)
        {
            if (stationSlot == 1) parentStation.food1 = null;
            else if (stationSlot == 2) parentStation.food2 = null;

            parentStation.audioSrc.Stop();

            parentStation = null;
            stationSlot = 0;

            isCooking = false;
        }

        if (parentDrinkStation)
        {
            if (stationSlot == 1) parentDrinkStation.food1 = null;
            else if (stationSlot == 2) parentDrinkStation.food2 = null;

            parentStation = null;
            stationSlot = 0;

            isCooking = false;
        }
    }
}
