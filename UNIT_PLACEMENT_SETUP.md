# Unit Placement Setup Guide

## Step-by-Step: How to Set Up Unit Placement in Unity

### Step 1: Create Unit Follower Prefab

1. **Create a new empty GameObject** in your scene
   - Rename to: `UnitFollowerPrefab`

2. **Add a SpriteRenderer**
   - Select it → **Add Component → Sprite Renderer**
   - Leave sprite empty (it will be set at runtime from unit asset)

3. **Add UnitFollower script**
   - Select it → **Add Component → UnitFollower** (script we just created)

4. **(Optional) Add Collider**
   - **Add Component → Circle Collider 2D** or **Box Collider 2D**

5. **Save as Prefab**
   - Drag `UnitFollowerPrefab` from Hierarchy → Project folder
   - Delete from Hierarchy

### Step 2: Create UnitPlacementManager GameObject

1. **Create empty GameObject** in Hierarchy
   - Rename to: `UnitPlacementManager`

2. **Add UnitPlacementManager script**
   - Select it → **Add Component → UnitPlacementManager**

3. **In Inspector:**
   - **Unit Follower Prefab**: Drag the `UnitFollowerPrefab` prefab you just created

4. **Keep this GameObject in your scene** (it will persist)

### Step 3: Ensure GachaItem Has goldCost

1. **Select one of your unit assets** (in Resources/Units)
2. **In Inspector**, find the **Unit Stats** section
3. Make sure **Gold Cost** is set (e.g., 50, 100, 200)
4. **Repeat for all units**

### Step 4: Test Unit Selection

1. **Press Play**
2. **Open Inventory**
3. **Click on a unit** in the inventory
   - Console should log: "Clicked on unit [UnitName]"
   - You should see an icon following your mouse 🖱️

4. **Left-click anywhere** to place the unit
   - Console logs placement and gold deduction
   - Icon disappears

5. **Right-click or ESC** to cancel placement

---

## What Happens When You Click a Unit

```
1. Click unit in inventory
   ↓
2. InventoryUI.OnUnitSlotClicked() → calls UnitPlacementManager.SelectUnitForPlacement()
   ↓
3. UnitPlacementManager creates UnitFollowerPrefab with unit's icon
   ↓
4. UnitFollower script takes over:
   - Follows mouse position
   - Left-click → place unit, deduct gold
   - Right-click/ESC → cancel
```

---

## How to Make Units Actually Spawn

Currently, when you place a unit, it just logs. To make actual units spawn:

1. **Create a unit placement object** (whatever you want to appear on field)
   - GameObject with SpriteRenderer + collider + "Unit" script

2. **In UnitPlacementManager.PlaceUnit()**, change the TODO to:

```csharp
// Instantiate the actual unit prefab
GameObject unitInstance = Instantiate(unitPrefabToSpawn, position, Quaternion.identity);
// Set unit stats from GachaItem data
```

---

## Troubleshooting

| Problem | Solution |
|---------|----------|
| Icon doesn't follow mouse | Check UnitFollower script attached to follower prefab. Check mainCamera exists. |
| Placement doesn't work | Check UnitPlacementManager singleton is created. Check GachaItem has goldCost set. |
| Can't click inventory slots | Ensure inventory slots have Button component (InventoryUI adds it automatically). |
| Gold not deducted | Check CurrencyManager.Instance exists and has coins. Check unit goldCost > 0. |

---

## Next Steps (Optional)

- Add a "place unit" visual indicator (ghost image while following mouse)
- Add grid snapping (so units align to grid cells)
- Add range preview circle (show tower range before placing)
- Track placed units in a list so you can interact with them later
