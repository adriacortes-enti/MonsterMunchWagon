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
        EventSystem.current.SetSelectedGameObject(firstSelected);
        GameManager.Instance.input.Disable();
        Cursor.lockState = CursorLockMode.None;
        GameManager.Instance.paused = true;
        gm = GameManager.Instance;

        CheckRefill();
    }
    
    public void GoBack()
    {
        GameManager.Instance.input.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        GameManager.Instance.paused = false;

        if (gm.tutorialStage == 13)
        {
            gm.Tut();
        }

        gameObject.SetActive(false);
    }

    public void RefillDrinks()
    {
        if (gm.currency >= 30)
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
