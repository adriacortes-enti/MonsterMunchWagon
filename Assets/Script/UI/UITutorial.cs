using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UITutorial : MonoBehaviour
{
    public GameObject sign;
    public TMP_Text signTitle;
    public TMP_Text signText;
    Image bg;
    GameManager gm;
    public Interruption interruption;
    [Header("TUTORIAL ARROWS")]
    public GameObject ingredientBox;
    public GameObject grill;
    public GameObject customer;
    public GameObject fryer;
    public GameObject friesCase;
    public GameObject pc;
    public GameObject drinks;

    void Start()
    {
        bg = gameObject.GetComponent<Image>();
        bg.enabled = false;
        gm = GameManager.Instance;
        gm.tut = this;

        if (!gm.hasPlayedTutorial)
        {
            Tutorial(gm.tutorialStage);
        }
    }

    void ShowSign()
    {
        bg.enabled = true;
        sign.SetActive(true);

        gm.input.Disable();
        Cursor.lockState = CursorLockMode.None;
        gm.paused = true;
    }

    public void HideSign()
    {
        gm.input.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        gm.paused = false;

        bg.enabled = false;
        sign.SetActive(false);

        gm.tutorialStage++;
        Tutorial(gm.tutorialStage);
    }

    public void Tutorial(int val)
    {
        switch (val)
        {
            case 0:
                gm.hall.useTime = false;
                signTitle.text = "WELCOME";
                signText.text = "In Monster Munch Wagon, you run you very own food van. You must prepare meals for your customers, who are stong fantasy creatures, so try to avoid getting them angry.";
                ShowSign();
                break;
            case 1:
                signTitle.text = "FIRST ORDER";
                signText.text = "Let's start off with our first customer! You can see what the customer is asking for on the panel next to the window. Grab the needed ingredients from the box and cook them up on the grill.";
                ShowSign();
                break;
            case 2:
                ingredientBox.SetActive(true);
                break;
            case 3:
                ingredientBox.SetActive(false);
                grill.SetActive(true);
                break;
            case 4:
                grill.SetActive(false);
                break;
            case 5:
                grill.SetActive(true);
                break;
            case 6:
                grill.SetActive(false);
                customer.SetActive(true);
                break;
            case 7:
                customer.SetActive(false);
                signTitle.text = "FRYER";
                signText.text = "Good job! The next order seems to be harder. You will have to learn a few new things to complete it. To start off, grab some frozen fries from the box and toss them on the fryer.";
                ShowSign();
                break;
            case 8:
                fryer.SetActive(true);
                break;
            case 9:
                signTitle.text = "PACK THE FRIES";
                signText.text = "Grab an empty bag of fries from the box. Once the fries are ready, use the bag on them to pack them up then give them to the customer.";
                ShowSign();
                break;
            case 10:
                friesCase.SetActive(true);
                break;
            case 11:
                friesCase.SetActive(false);
                fryer.SetActive(false);
                customer.SetActive(true);
                break;
            case 12:
                customer.SetActive(false);
                signTitle.text = "BUYING INGREDIENTS";
                signText.text = "The customer is asking for an Iced Soda, but you don't have any ice cubes left. At the computer, you can buy any ingredient you need and refill your drinks at any moment. Head to the computer and buy some ice for your drinks.";
                ShowSign();
                break;
            case 13:
                pc.SetActive(true);
                break;
            case 14:
                pc.SetActive(false);
                signTitle.text = "RE-STOCKING ICE";
                signText.text = "Grab an ice cube from the box and place it into your drink machine.";
                ShowSign();
                break;
            case 15:
                drinks.SetActive(true);
                break;
            case 16:
                signTitle.text = "PREPARING DRINKS";
                signText.text = "Grab a plastic cup from the box and use it on the Drinks machine. When you are preparing the drink, enable the 'Use Ice' option and choose the 'Soda' recipe. Once it's filled, give it to the customer.";
                ShowSign();
                break;
            case 18:
                drinks.SetActive(false);
                customer.SetActive(true);
                break;
            case 19:
                customer.SetActive(false);
                interruption.SpawnInterruption(0);
                signTitle.text = "INTERRUPTIONS";
                signText.text = "Sometimes customers will come up to the counter. They might ask where the bathroom is or ask you to give them food. If you accept, they will give you a tip. Try helping out this customer.";
                ShowSign();
                break;
            case 21:
                signTitle.text = "LAST TIPS";
                signText.text = "Keep an aye on the fryer's oil. You might need to refill it with an Oil Can from time to time. Leaving food cooking for a long time, might get them burnt.";
                ShowSign();
                break;
            case 22:
                signTitle.text = "LAST TIPS";
                signText.text = "If the customers start to lose their patience, they might get aggresive and try to sabotaje your kitchen. If anything ever catches fire, use the fire extinguisher to fix it up.";
                ShowSign();
                break;
            case 23:
                gm.hasPlayedTutorial = true;
                signTitle.text = "LAST TIPS";
                signText.text = "Finish up this customere's order to begin your journey. Cook up some sausage on the grill and use a bread bun to prepare a Hot Dog.";
                ShowSign();
                break;
        }
        
    }
}
