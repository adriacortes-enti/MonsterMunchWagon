using UnityEngine;
using UnityEngine.EventSystems;

public class UISettings : MonoBehaviour
{
    public GameObject firstSelected;
    public GameObject mainMenuUI;

    private void OnEnable()
    {
        EventSystem.current.SetSelectedGameObject(firstSelected);
    }
    
    public void GoBack()
    {
        if (mainMenuUI)
        {
            mainMenuUI.SetActive(true);
        }
        else
        {
            GameManager.Instance.pauseUI.SetActive(true);
        }
        gameObject.SetActive(false);
    }
}
