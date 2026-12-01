using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class UIMainMenu : MonoBehaviour
{
    public GameObject firstSelected;
    public GameObject settingsUI;

    private void OnEnable()
    {
        EventSystem.current.SetSelectedGameObject(firstSelected);
        Cursor.lockState = CursorLockMode.None;
    }

    public void OpenSettings()
    {
        settingsUI.SetActive(true);
        gameObject.SetActive(false);
    }

    public void PlayGame()
    {
        Cursor.lockState = CursorLockMode.Locked;
        GameManager.Instance.Selfdestroy();
        SceneManager.LoadScene("SampleScene");
    }
}
