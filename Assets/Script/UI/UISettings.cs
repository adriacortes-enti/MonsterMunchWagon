using UnityEngine;
using UnityEngine.EventSystems;

public class UISettings : MonoBehaviour
{
    public GameObject firstSelected;

    private void OnEnable()
    {
        EventSystem.current.SetSelectedGameObject(firstSelected);
    }
    
    public void GoBack()
    {
        GameManager.Instance.pauseUI.SetActive(true);
        gameObject.SetActive(false);
    }
}
