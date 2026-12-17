using UnityEngine;

public class Computer : Interactable
{
    public GameObject consoleUI;

    protected override void ExecuteInteraction(PlayerInteractions playerHand)
    {
        Debug.Log("opened console");
        audioSrc.clip = grabSound;
        audioSrc.Play();
        consoleUI.SetActive(true);
    }
}
