using System.Collections;
using UnityEngine;

public class UIPointer : MonoBehaviour
{
    public float sizeSmall;
    public float sizeLarge;
    public PlayerInteractions plyr;
    bool transitioning;
    RectTransform rt;
    public float animSpeed;

    private void Start()
    {
        rt = GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(sizeSmall, sizeSmall);
    }

    void Update()
    {
        if (!transitioning)
        {
            if (plyr.triggered)
            {
                StartCoroutine(AnimGrow());
            }
            else
            {
                StartCoroutine(AnimClose());
            }
        }
    }

    IEnumerator AnimGrow()
    {
        transitioning = true;
        Vector2 targetSize = new Vector2(sizeLarge, sizeLarge);

        while (rt.sizeDelta != targetSize)
        {
            rt.sizeDelta = Vector2.MoveTowards(rt.sizeDelta, targetSize, animSpeed * Time.deltaTime);
            yield return null;
        }

        transitioning = false;
    }

    IEnumerator AnimClose()
    {
        transitioning = true;
        Vector2 targetSize = new Vector2(sizeSmall, sizeSmall);

        while (rt.sizeDelta != targetSize)
        {
            rt.sizeDelta = Vector2.MoveTowards(rt.sizeDelta, targetSize, animSpeed * Time.deltaTime);
            yield return null;
        }

        transitioning = false;
    }
}
