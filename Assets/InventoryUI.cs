using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    public Transform contentArea;        // ContentArea holder
    public GameObject unitSlotPrefab;    // UnitSlot (template)
    public ScrollRect scrollRect;        // Optional: if your contentArea is inside a ScrollRect, assign it here for auto-setup

    private void Start()
    {
        // Auto-setup scrolling if ScrollRect was assigned
        if (scrollRect != null && scrollRect.content == null)
        {
            scrollRect.content = contentArea as RectTransform;
        }
    }

    private void OnEnable()
    {
        RefreshInventory();
    }

    public void RefreshInventory()
    {
        // Defensive: ensure inventory manager exists
        if (InventoryManager.Instance == null)
        {
            Debug.LogWarning("InventoryUI.RefreshInventory: InventoryManager.Instance is null.");
            return;
        }

        if (unitSlotPrefab == null)
        {
            Debug.LogError("InventoryUI.RefreshInventory: unitSlotPrefab is not assigned. Assign a slot prefab in the Inspector.");
            return;
        }

        // Determine if the provided prefab is a scene template placed under the content area
        GameObject sceneTemplate = null;
        if (unitSlotPrefab.transform.parent == contentArea)
            sceneTemplate = unitSlotPrefab;

        RectTransform contentRt = contentArea as RectTransform;
        if (contentRt == null)
        {
            Debug.LogError("InventoryUI.RefreshInventory: contentArea must be a RectTransform.");
            return;
        }

        // Determine cell size from prefab
        Vector2 cellSize = new Vector2(100f, 100f);
        Vector2 spacing = new Vector2(8f, 8f);
        Vector2 padding = new Vector2(8f, 8f);

        var prefabRt = unitSlotPrefab.GetComponent<RectTransform>();
        if (prefabRt != null && prefabRt.sizeDelta.sqrMagnitude > 0.001f)
            cellSize = prefabRt.sizeDelta;

        // Disable any existing layout components so manual positioning takes effect
        LayoutGroup existingLayout = contentRt.GetComponent<LayoutGroup>();
        if (existingLayout != null)
            existingLayout.enabled = false;

        // Clear old items (preserve scene template if present)
        for (int i = contentArea.childCount - 1; i >= 0; i--)
        {
            Transform child = contentArea.GetChild(i);
            if (sceneTemplate != null && child.gameObject == sceneTemplate)
                continue;
            Destroy(child.gameObject);
        }

        // Ensure content area width matches parent (for proper column calculation)
        if (contentRt.parent != null)
        {
            RectTransform parentRt = contentRt.parent as RectTransform;
            if (parentRt != null)
            {
                // Set content area to stretch horizontally across parent (but only scroll vertically)
                contentRt.anchorMin = new Vector2(0f, 1f);
                contentRt.anchorMax = new Vector2(1f, 1f);
                contentRt.anchoredPosition = new Vector2(0f, 0f);
                contentRt.offsetMin = Vector2.zero;
                contentRt.offsetMax = Vector2.zero;
                
                // Width matches parent (will be set by anchors), height will be set later based on content
                float parentWidth = parentRt.rect.width;
                contentRt.sizeDelta = new Vector2(0f, 100f); // width will stretch due to anchors; height placeholder
                
                Debug.Log($"InventoryUI: Set content area to match parent. Parent width: {parentWidth}");
            }
        }

        // Ensure layout passes have run so contentRt.rect.width is valid before calculating columns
        UnityEngine.Canvas.ForceUpdateCanvases();

        // Calculate columns based on panel width
        float contentWidth = contentRt.rect.width - (padding.x * 2f);
        int columns = Mathf.Max(1, Mathf.FloorToInt((contentWidth + spacing.x) / (cellSize.x + spacing.x)));
        
        Debug.Log($"InventoryUI: Content width {contentRt.rect.width}, calculated {columns} columns, prefab cell size: {cellSize}");

        // Instantiate and position items manually
        int index = 0;
        Debug.Log($"InventoryUI: Starting instantiation. Inventory has {InventoryManager.Instance.ownedUnits.Count} units.");
        foreach (var unit in InventoryManager.Instance.ownedUnits)
        {
            // Instantiate without immediately keeping world positions, then parent properly
            GameObject slot = Instantiate(unitSlotPrefab);
            slot.SetActive(true);
            slot.transform.SetParent(contentArea, false); // don't preserve world position

            // Ensure correct scale/transform for UI and consistent anchoring
            RectTransform rt = slot.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.localScale = Vector3.one;
                // Force top-left anchoring so anchoredPosition works predictably
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(0f, 1f);
                rt.pivot = new Vector2(0f, 1f);
                rt.sizeDelta = cellSize;
            }

            // Assign UI safely
            var iconTf = slot.transform.Find("Icon");
            if (iconTf != null)
            {
                var img = iconTf.GetComponent<Image>();
                if (img != null)
                {
                    img.sprite = unit.icon;
                    img.preserveAspect = true;
                }

                // Normalize icon rect so it sits centered inside the slot
                var iconRt = iconTf.GetComponent<RectTransform>();
                if (iconRt != null)
                {
                    iconRt.anchorMin = new Vector2(0.5f, 1f);
                    iconRt.anchorMax = new Vector2(0.5f, 1f);
                    iconRt.pivot = new Vector2(0.5f, 1f);
                    float iconWidth = cellSize.x * 0.8f;
                    float iconHeight = cellSize.y * 0.6f;
                    iconRt.sizeDelta = new Vector2(iconWidth, iconHeight);
                    iconRt.anchoredPosition = new Vector2(0f, -spacing.y);
                }
            }

            var nameTf = slot.transform.Find("UnitName");
            if (nameTf != null)
            {
                var txt = nameTf.GetComponent<TMP_Text>();
                if (txt != null)
                {
                    txt.text = unit.unitName;
                    txt.alignment = TMPro.TextAlignmentOptions.Center;
                    txt.enableWordWrapping = false;
                    txt.overflowMode = TMPro.TextOverflowModes.Ellipsis;
                    txt.maxVisibleLines = 1;
                }

                // Normalize name rect to sit below the icon and centered
                var nameRt = nameTf.GetComponent<RectTransform>();
                if (nameRt != null)
                {
                    nameRt.anchorMin = new Vector2(0.5f, 0f);
                    nameRt.anchorMax = new Vector2(0.5f, 0f);
                    nameRt.pivot = new Vector2(0.5f, 0f);
                    nameRt.sizeDelta = new Vector2(cellSize.x - (padding.x * 2f), cellSize.y * 0.25f);
                    nameRt.anchoredPosition = new Vector2(0f, spacing.y);
                }
            }

            // Compute grid position: left-to-right, then wrap down
            int col = index % columns;
            int row = index / columns;

            float x = padding.x + col * (cellSize.x + spacing.x);
            float y = -(padding.y + row * (cellSize.y + spacing.y));

            if (rt != null)
            {
                rt.anchoredPosition = new Vector2(x, y);
                Debug.Log($"InventoryUI: Placed unit {index} '{unit.unitName}' at position ({x}, {y}) col={col} row={row}");
            }

            index++;
        }
        Debug.Log($"InventoryUI: Finished instantiation. Instantiated {index} total units.");

        // Resize content area height to fit all rows (so scrolling works and items don't overlap)
        int rows = Mathf.CeilToInt(index / (float)columns);
        float totalHeight = padding.y + rows * cellSize.y + Mathf.Max(0, rows - 1) * spacing.y + padding.y;
        
        // Set content area size: width comes from anchors (stretches), height is calculated
        contentRt.sizeDelta = new Vector2(0f, totalHeight);

        Debug.Log($"InventoryUI: Populated {index} items in {rows} rows. Content height: {totalHeight}");

        // Force canvas update so positions are applied immediately
        UnityEngine.Canvas.ForceUpdateCanvases();
    }

    public void OnUnitSlotClicked(GachaItem unit)
    {
        Debug.Log($"InventoryUI: Clicked on unit {unit.itemName}");
        // Start placement ing the self-contained UnitPlacement helper
        UnitPlacement.BeginPlacement(unit);
        // Optional: close inventory after selecting
        // CloseInventory();
    }

    public void CloseInventory()
    {
        gameObject.SetActive(false);
    }
}