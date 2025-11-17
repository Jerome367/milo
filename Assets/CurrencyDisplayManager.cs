using UnityEngine;
using TMPro;

public class CurrencyDisplay : MonoBehaviour
{
    private TMP_Text text;

    void Awake()
    {
        text = GetComponent<TMP_Text>();

        if (text == null)
        {
            Debug.LogError("CurrencyDisplay: No TMP_Text found on " + gameObject.name);
        }
    }

    void Update()
    {
        if (text == null) return;  // avoid errors

        text.text = CurrencyManager.Instance.coins.ToString();
    }
}


