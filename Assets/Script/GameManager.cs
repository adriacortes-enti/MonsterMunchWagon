using UnityEngine;

public class GameManager : MonoBehaviour
{
[Header("INSTANCES")]
    public static GameManager Instance { get; private set; }
    public InputSystem_Actions input;
    public bool paused = false;
    public GameObject pauseUI;
    public GameObject settingsUI;

    void Awake()
    {
        //singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Object.Destroy(this);
            Object.Destroy(this.gameObject);
        }

        input = new InputSystem_Actions();
        input.Enable();
    }

    void OnDisable()
    {
        if (input != null)
        {
            input.Player.Disable();
            input.UI.Disable();
        }
    }

    void OnDestroy()
    {
        if (input != null)
        {
            input.Dispose();
        }
    }

    public void Selfdestroy() 
    {
        Destroy( gameObject); Instance = null;
    }
}
