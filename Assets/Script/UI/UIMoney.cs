using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIMoney : MonoBehaviour
{
    public float animSpeed;
    int moneyAmount = 0;
    TMP_Text counter;

    private void Start()
    {
        counter = GetComponent<TMP_Text>();
        counter.text = "$" + moneyAmount;
        GameManager.Instance.uIMoney = this;
        UpdateMoney(0);
    }

    public void UpdateMoney(int amount)
    {
        StartCoroutine(TextAnim(moneyAmount, amount));
        moneyAmount = amount;
    }

    IEnumerator TextAnim(int oldAmount, int newAmount)
    {
        float animTime = 0;

        while (animTime < animSpeed)
        {
            animTime += Time.deltaTime;
            float animProgress = animTime / animSpeed;

            counter.text = "$" + Mathf.RoundToInt(Mathf.Lerp(oldAmount, newAmount, animProgress));
            yield return null;
        }

        counter.text = "$" + newAmount;
    }
}
