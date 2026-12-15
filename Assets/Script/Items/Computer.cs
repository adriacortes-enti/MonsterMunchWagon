using UnityEngine;

public class Computer : Interactable
{
    public GameObject consoleUI;

    protected override void ExecuteInteraction(PlayerInteractions playerHand)
    {
        Debug.Log("opened console");

        consoleUI.SetActive(true);
    }
}
