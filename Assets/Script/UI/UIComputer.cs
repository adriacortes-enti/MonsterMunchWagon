using UnityEngine;
using UnityEngine.EventSystems;

public class UIComputer : MonoBehaviour
{
    public GameObject firstSelected;
    GameManager gm;
    

    private void OnEnable()
    {
        EventSystem.current.SetSelectedGameObject(firstSelected);
        GameManager.Instance.input.Disable();
        Cursor.lockState = CursorLockMode.None;
        GameManager.Instance.paused = true;
        gm = GameManager.Instance;
    }
    
    public void GoBack()
    {
        GameManager.Instance.input.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        GameManager.Instance.paused = false;
        gameObject.SetActive(false);
    }

    public void RefillDrinks()
    {

    }
}
