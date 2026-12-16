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
    [Header("TUTORIAL ARROWS")]
    public GameObject ingredientBox;
    public GameObject grill;
    public GameObject customer;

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
                break;
        }
        
    }
}
