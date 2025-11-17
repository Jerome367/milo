using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SummonSystem : MonoBehaviour
{
    [Header("Currency & Cost")]
    public int summonCost = 100;

    [Header("Pity Settings")]
    public int legendaryPityMax = 300;
    public int mythicPityMax = 2500;

    [Header("UI")]
    public Text legendaryPityText;
    public Text mythicPityText;

    [Header("Units Folder Path")]
    public string unitsPath = "Units"; // must be under Resources/Units

    private GachaItem[] allUnits;
    private int legendaryPity = 0;
    private int mythicPity = 0;

    private void Awake()
    {
        LoadUnits();
        UpdatePityUI();
    }

    private void LoadUnits()
    {
        allUnits = Resources.LoadAll<GachaItem>(unitsPath);

        if (allUnits == null || allUnits.Length == 0)
        {
            Debug.LogError($"No units found in Resources/{unitsPath}");
            allUnits = new GachaItem[0];
        }
        else
        {
            Debug.Log($"Loaded {allUnits.Length} GachaItem(s)");
        }
    }

    // ✅ THIS IS THE FUNCTION YOU LINK TO YOUR BUTTON
    public void PerformSummon()
    {
        if (CurrencyManager.Instance.coins < summonCost)
        {
            Debug.Log("Not enough coins!");
            return;
        }

        CurrencyManager.Instance.SpendCoins(summonCost);

        RollUnit();

        UpdatePityUI();
    }

    private void RollUnit()
    {
        // Check pity first
        if (mythicPity >= mythicPityMax)
        {
            GiveUnitByRarity(Rarity.Mythic);
            mythicPity = 0;
            legendaryPity = 0;
            return;
        }

        if (legendaryPity >= legendaryPityMax)
        {
            GiveUnitByRarity(Rarity.Legendary);
            legendaryPity = 0;
            return;
        }

        // Weighted summon
        int roll = Random.Range(0, 100000);
        int cumulative = 0;

        foreach (var unit in allUnits)
        {
            cumulative += Mathf.Max(0, unit.weight);
            if (roll < cumulative)
            {
                GiveUnit(unit);
                return;
            }
        }

        // fallback
        if (allUnits.Length > 0)
            GiveUnit(allUnits[allUnits.Length - 1]);
    }

    private void GiveUnit(GachaItem unit)
    {
        Debug.Log($"Pulled: {unit.itemName} ({unit.rarity})");

        if (unit.rarity == Rarity.Legendary)
            legendaryPity = 0;

        if (unit.rarity == Rarity.Mythic)
        {
            legendaryPity = 0;
            mythicPity = 0;
        }

        // Increase pity for other pulls
        if (unit.rarity != Rarity.Legendary)
            legendaryPity++;
        if (unit.rarity != Rarity.Mythic)
            mythicPity++;

        // Try to add to inventory (if manager present)
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.AddUnit(new Unit(unit.itemName, unit.rarity, unit.icon));
        }
        else
        {
            Debug.LogWarning("InventoryManager.Instance is null - unit not added to inventory. Make sure an InventoryManager exists in the scene.");
        }

        // Try to show summon popup (if manager present)
        if (SummonPopupManager.Instance != null)
        {
            SummonPopupManager.Instance.ShowPopup(unit);
        }
        else
        {
            Debug.LogWarning("SummonPopupManager.Instance is null - popup not shown. Make sure a SummonPopupManager exists in the scene.");
        }

    }

    private void GiveUnitByRarity(Rarity rarity)
    {
        List<GachaItem> pool = new List<GachaItem>();
        foreach (var u in allUnits)
            if (u.rarity == rarity)
                pool.Add(u);

        if (pool.Count == 0)
        {
            Debug.LogWarning($"No units found for rarity: {rarity}");
            return;
        }

        GiveUnit(pool[Random.Range(0, pool.Count)]);
    }

    private void UpdatePityUI()
    {
        if (legendaryPityText != null)
            legendaryPityText.text = $"Legendary Pity: {legendaryPity}/{legendaryPityMax}";

        if (mythicPityText != null)
            mythicPityText.text = $"Mythic Pity: {mythicPity}/{mythicPityMax}";
    }
}
