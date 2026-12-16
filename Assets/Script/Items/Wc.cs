using UnityEngine;

public class Wc : Interactable
{
    public Interruption interruption;
    protected override void ExecuteInteraction(PlayerInteractions playerHand)
    {
        if (interruption.spawned)
        {
            GameManager.Instance.GetMoney(5);
            interruption.CompleteInterruption();
        }
    }
}
