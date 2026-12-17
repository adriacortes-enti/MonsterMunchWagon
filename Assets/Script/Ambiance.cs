using UnityEngine;

public class Ambiance : MonoBehaviour
{
    public AudioClip sound;
    void Start()
    {
        gameObject.GetComponent<AudioSource>().clip = sound;
        gameObject.GetComponent<AudioSource>().Play();
    }
}
