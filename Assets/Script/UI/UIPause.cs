using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class UIPause : MonoBehaviour
{
    public GameObject firstSelected;
    bool initialized;

    private void Start()
    {
        GameManager.Instance.pauseUI = gameObject;
        Time.timeScale = 1;
        initialized = true;
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (!initialized) return;

        Time.timeScale = 0;
        GameManager.Instance.input.Disable();
        GameManager.Instance.paused = true;
        EventSystem.current.SetSelectedGameObject(firstSelected);
        Cursor.lockState = CursorLockMode.None;
    }

    public void Resume()
    {
        Time.timeScale = 1;
        GameManager.Instance.input.Enable();
        GameManager.Instance.paused = false;
        Cursor.lockState = CursorLockMode.Locked;
        gameObject.SetActive(false);
    }

    public void OpenSettings()
    {
        GameManager.Instance.settingsUI.SetActive(true);
        gameObject.SetActive(false);
    }

    public void Exit()
    {
        Time.timeScale = 1;
        GameManager.Instance.input.Enable();
        GameManager.Instance.paused = false;
        SceneManager.LoadScene("MainMenu");
    }
}
