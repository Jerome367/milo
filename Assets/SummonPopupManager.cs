using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SummonPopupManager : MonoBehaviour
{
    public static SummonPopupManager Instance;

    public Image unitIcon;
    public TMP_Text unitNameText;
    public TMP_Text rarityText;

    private void Awake()
    {
        Instance = this;
        Debug.Log("SummonPopupManager Awake: Instance set");
        // Start hidden; Awake runs even if the GameObject is initially inactive
        gameObject.SetActive(false);
    }

    public void ShowPopup(GachaItem item)
    {
        Debug.Log($"SummonPopupManager.ShowPopup called for: {(item != null ? item.itemName : "(null)")}");

        // Defensive: report missing references
        if (unitIcon == null) Debug.LogError("SummonPopupManager: unitIcon is not assigned in the Inspector.");
        if (unitNameText == null) Debug.LogError("SummonPopupManager: unitNameText is not assigned in the Inspector.");
        if (rarityText == null) Debug.LogError("SummonPopupManager: rarityText is not assigned in the Inspector.");

        if (item == null)
        {
            Debug.LogError("SummonPopupManager.ShowPopup called with null item.");
            return;
        }

        if (unitIcon != null)
            unitIcon.sprite = item.icon;

        if (unitNameText != null)
            unitNameText.text = item.itemName;

        if (rarityText != null)
        {
            rarityText.text = item.rarity.ToString();

            switch (item.rarity)
            {
                case Rarity.Common: rarityText.color = Color.white; break;
                case Rarity.Rare: rarityText.color = Color.cyan; break;
                case Rarity.Epic: rarityText.color = Color.magenta; break;
                case Rarity.Legendary: rarityText.color = Color.yellow; break;
                case Rarity.Mythic: rarityText.color = new Color(1f, 0.3f, 0f); break;
            }
        }

        // Finally show the popup
        gameObject.SetActive(true);
    }

    public void ClosePopup()
    {
        gameObject.SetActive(false);
    }
}

