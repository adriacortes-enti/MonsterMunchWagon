using UnityEngine;
using UnityEngine.UI;

public class UITimer : MonoBehaviour
{
    void Start()
    {
        GameManager.Instance.timer = gameObject.GetComponent<Image>();
    }

}
