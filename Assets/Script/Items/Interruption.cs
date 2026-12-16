using System.Collections;
using TMPro;
using UnityEngine;

public class Interruption : MonoBehaviour
{
    public bool spawned;
    float time;
    public GameObject model;
    public Wc wc;
    public TMP_Text txt;

    void Update()
    {
        if (!spawned && GameManager.Instance.hasPlayedTutorial)
        {
            if (time > 0)
            {
                time -= Time.deltaTime;
            }
            else if (Random.Range(0, 100) == 50)
            {
                SpawnInterruption(0);
                time = 100;
            }
        }
    }

    public void SpawnInterruption(int val)
    {
        model.SetActive(true);
        spawned = true;
        switch (val)
        {
            case 0:
                wc.enabled = true;
                txt.text = "W.C.?";
                break;
            case 1:
                txt.text = "";
                break;
        }
    }

    public void CompleteInterruption()
    {
        model.SetActive(false);
        spawned = false;
        wc.enabled = false;

        if (GameManager.Instance.tutorialStage == 20)
        {
            GameManager.Instance.Tut();
        }
    }
}
