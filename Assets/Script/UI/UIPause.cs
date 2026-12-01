using UnityEngine;
using UnityEngine.EventSystems;

public class UIPause : MonoBehaviour
{
    public GameObject firstSelected;

    private void OnEnable()
    {
        Debug.Log("adfdgfdgfhf");
        EventSystem.current.SetSelectedGameObject(firstSelected);
        Cursor.lockState = CursorLockMode.None;
    }

    public void Resume()
    {
        Cursor.lockState = CursorLockMode.Locked;
        gameObject.SetActive(false);
    }

    public void OpenSettings()
    {

    }

    public void Exit()
    {

    }
}
