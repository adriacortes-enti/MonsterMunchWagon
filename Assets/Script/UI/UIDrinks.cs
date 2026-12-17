using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIDrinks : MonoBehaviour
{
    public GameObject firstSelected;
    public TMP_Text sodaAmount;
    public TMP_Text berryAmount;
    public TMP_Text waterAmount;
    public TMP_Text iceAmount;
    public DrinkStation drinkStation;
    public Ingredient currIng;
    public GameObject checkbox;
    public bool useIce;
    [Header("RESULTS")]
    public GameObject soda;
    public GameObject berry;
    public GameObject water;
    public GameObject sodaIce;
    public GameObject berryIce;
    public GameObject waterIce;

    private void OnEnable()
    {
        EventSystem.current.SetSelectedGameObject(firstSelected);
        GameManager.Instance.input.Disable();
        Cursor.lockState = CursorLockMode.None;
        GameManager.Instance.paused = true;

        checkbox.GetComponent<Toggle>().isOn = false;
        if (drinkStation.ice == 0) checkbox.GetComponent<Toggle>().interactable = false;
        else checkbox.GetComponent<Toggle>().interactable = true;

        sodaAmount.text = "x" + drinkStation.soda;
        berryAmount.text = "x" + drinkStation.strawberry;
        waterAmount.text = "x" + drinkStation.water;
        iceAmount.text = "x" + drinkStation.ice;
    }

    public void GoBack()
    {
        if (currIng.result)
        {
            currIng.isCooking = true;
        }
        GameManager.Instance.input.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        GameManager.Instance.paused = false;
        gameObject.SetActive(false);
    }

    public void CheckboxIce(bool value)
    {
        useIce = value;
    }

    public void ButtonSoda()
    {
        if (drinkStation.soda > 0)
        {
            if (useIce)
            {
                currIng.result = sodaIce;
                drinkStation.ice--;
            }
            else
            {
                currIng.result = soda;
            }

            drinkStation.soda--;
            currIng.isCooking = true;
            drinkStation.audioSrc.clip = drinkStation.grabSound;
            drinkStation.audioSrc.Play();
            GoBack();
        }
    }

    public void ButtonBerry()
    {
        if (drinkStation.strawberry > 0)
        {
            if (useIce)
            {
                currIng.result = berryIce;
                drinkStation.ice--;
            }
            else
            {
                currIng.result = berry;
            }

            drinkStation.strawberry--;
            currIng.isCooking = true;
            GoBack();
        }
    }

    public void ButtonWater()
    {
        if (drinkStation.water > 0)
        {
            if (useIce)
            {
                currIng.result = waterIce;
                drinkStation.ice--;
            }
            else
            {
                currIng.result = water;
            }

            drinkStation.water--;
            currIng.isCooking = true;
            GoBack();
        }
    }
}
