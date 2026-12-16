using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UISettings : MonoBehaviour
{
    public GameObject firstSelected;
    public GameObject mainMenuUI;
    public Slider FOVslider;
    public Slider SensSlider;


    private void OnEnable()
    {
        EventSystem.current.SetSelectedGameObject(firstSelected);
    }

    private void Start()
    {
        FOVslider.value = Settings.Instance.setFov;
        SensSlider.value = Settings.Instance.setSens;
        GameManager.Instance.settingsUI = gameObject;
        gameObject.SetActive(false);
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

    public void ChangeFov(float fov)
    {
        if (GameManager.Instance.player) GameManager.Instance.player.GetComponentInChildren<Camera>().fieldOfView = fov;
        Settings.Instance.setFov = fov;
    }

    public void ChangeSensibility(float sensibility)
    {
        if (GameManager.Instance.player) GameManager.Instance.player.GetComponent<PlayerMover>().rotateSpeed = sensibility;
        Settings.Instance.setSens = sensibility;
    }
}
