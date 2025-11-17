using UnityEngine;

public enum Rarity
{
    Common,
    Rare,
    Epic,
    Legendary,
    Mythic,
    Secret
}

[CreateAssetMenu(fileName = "NewGachaItem", menuName = "Gacha/Gacha Item")]
public class GachaItem : ScriptableObject
{
    public string itemName;
    public Sprite icon;

    [Header("Gacha Settings")]
    public int weight;        // Chance weight
    public Rarity rarity;     // Dropdown in inspector

    [Header("Unit Stats")]
    public float damage;      // Damage per hit
    public float attackSpeed; // Attacks per second
    public int goldCost;      // Gold needed to place unit on field
}

