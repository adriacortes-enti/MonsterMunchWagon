using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
[Header("INSTANCES")]
    public static GameManager Instance { get; private set; }
    public InputSystem_Actions input;
    public bool paused = false;
    public GameObject pauseUI;
    public GameObject settingsUI;
    public Image timer;
    public GameObject player;
    [Header("TUTORIAL")]
    public UITutorial tut;
    public bool hasPlayedTutorial;
    public int tutorialStage = 0;
    public CustomerHall hall;
    [Header("ECONOMY")]
    public int currency = 0;
    public UIMoney uIMoney;
    public AudioClip cashAudio;
    [Header("INGREDIENTS")]
    public int meatAm = 5;
    public int sausageAm = 5;
    public int bunsAm = 5;
    public int friesAm = 5;
    public int bagAm = 5;
    public int oilCanAm = 5;
    public int cupAm = 5;
    public int iceAm = 5;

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

    public void GetMoney(int amount)
    {
        currency += amount;
        uIMoney.UpdateMoney(currency);
        player.GetComponent<AudioSource>().clip = cashAudio;
        player.GetComponent<AudioSource>().Play();
    }

    public void Tut()
    {
        tutorialStage++;
        tut.Tutorial(tutorialStage);
    }
}
