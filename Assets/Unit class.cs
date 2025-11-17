using UnityEngine;

[System.Serializable]
public class Unit
{
    public string unitName;
    public Rarity rarity;
    public Sprite icon;

    public Unit(string name, Rarity r, Sprite i)
    {
        unitName = name;
        rarity = r;
        icon = i;
    }
}
