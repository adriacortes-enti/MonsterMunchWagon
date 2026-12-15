using UnityEngine;

public class Settings : MonoBehaviour
{
    public static Settings Instance { get; private set; }
    public float setFov;
    public float setSens;

    private void Awake()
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
    }
}
