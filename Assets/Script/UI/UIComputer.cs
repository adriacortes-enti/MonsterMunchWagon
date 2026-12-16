using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIComputer : MonoBehaviour
{
    public GameObject firstSelected;
    public DrinkStation drinkStation;
    public Button refillButton;
    GameManager gm;
    

    private void OnEnable()
    {
        gm = GameManager.Instance;
        EventSystem.current.SetSelectedGameObject(firstSelected);
        gm.input.Disable();
        Cursor.lockState = CursorLockMode.None;
        gm.paused = true;
        

        CheckRefill();
    }
    
    public void GoBack()
    {
        gm.input.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        gm.paused = false;

        if (gm.tutorialStage == 13)
        {
            gm.Tut();
        }

        gameObject.SetActive(false);
    }

    public void RefillDrinks()
    {
        if (gm.currency >= 30 && gm.hasPlayedTutorial)
        {
            gm.GetMoney(-30);

            drinkStation.soda = drinkStation.maxSoda;
            drinkStation.strawberry = drinkStation.maxStrawberry;
            drinkStation.water = drinkStation.maxWater;
        }
        CheckRefill();
    }

    void CheckRefill()
    {
        //bloquear boton si ya esta lleno
        if (drinkStation.soda == drinkStation.maxSoda && drinkStation.strawberry == drinkStation.maxStrawberry && drinkStation.water == drinkStation.maxWater)
        {
            refillButton.interactable = false;
        }
        else
        {
            refillButton.interactable = true;
        }
    }
}
