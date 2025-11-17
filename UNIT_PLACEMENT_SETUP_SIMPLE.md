# Unit Placement Setup Guide (NO PREFAB NEEDED)

## Super Simple Setup: 1 Step! 

### Step 1: Create UnitPlacementManager GameObject

1. **Create empty GameObject** in your Hierarchy
   - Rename to: `UnitPlacementManager`

2. **Add UnitPlacementManager script**
   - Select it → **Add Component → UnitPlacementManager**

3. **That's it!** ✅ No prefab needed.

---

## What Happens When You Click a Unit

1. **Open Inventory** → Click a unit
2. **Icon follows your mouse** 🖱️ (created automatically at runtime)
3. **Left-click** to place unit (costs gold from `GachaItem.goldCost`)
4. **Right-click or ESC** to cancel

---

## Important: Make Sure Units Have Gold Cost

1. Select a **unit asset** (in Resources/Units)
2. In **Inspector**, set **Gold Cost** (e.g., 50, 100, 200)
3. Repeat for all units

---

## How It Works (Behind the Scenes)

When you click a unit in inventory:

```
1. InventoryUI detects click
   ↓
2. Calls UnitPlacementManager.SelectUnitForPlacement(unit)
   ↓
3. UnitPlacementManager creates a GameObject at runtime with:
   - SpriteRenderer (gets sprite from unit.icon)
   - UnitPlacement script (handles mouse following)
   ↓
4. UnitPlacement script:
   - Follows mouse each frame
   - Left-click → place unit, deduct gold
   - Right-click/ESC → cancel, destroy visual
```

**No prefab needed!** Everything is created on-the-fly.

---

## Troubleshooting

| Problem | Solution |
|---------|----------|
| Icon doesn't follow mouse | Check Camera.main exists and is tagged "MainCamera" |
| Placement doesn't work | Check GachaItem has goldCost > 0. Check CurrencyManager exists. |
| Can't click inventory | Ensure inventory panel/slots are set up correctly |
| Gold not deducting | Check CurrencyManager.Instance and coins available |

---

## Next Steps (Optional)

- Add **grid snapping** (align units to grid)
- Add **range preview** (show tower range before placing)
- Create **actual unit spawns** on placement
- Track placed units for future interactions
