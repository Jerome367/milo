using UnityEngine;
using UnityEngine.UI;

// Self-contained placement helper. Created at runtime when the player selects a unit from inventory.
public class UnitPlacement : MonoBehaviour
{
    private GachaItem selectedUnit;
    private GameObject followerUI;

    public static void BeginPlacement(GachaItem unit)
    {
        if (unit == null)
        {
            Debug.LogError("UnitPlacement.BeginPlacement: unit is null");
            return;
        }

        // Create a runtime controller object to manage the placement lifecycle
        GameObject go = new GameObject("UnitPlacementController");
        var placement = go.AddComponent<UnitPlacement>();
        placement.selectedUnit = unit;
        placement.SetupFollower();
    }

    private void SetupFollower()
    {
        // Create a simple UI Image under the first Canvas found so the icon follows the cursor
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogWarning("UnitPlacement: No Canvas found in scene. Fallback to world-space follower.");
            // We'll still allow placement by showing a small world sprite following the cursor
            followerUI = new GameObject("FollowerWorld");
            var sr = followerUI.AddComponent<SpriteRenderer>();
            sr.sprite = selectedUnit.icon;
            followerUI.transform.localScale = Vector3.one * 0.5f;
            return;
        }

        followerUI = new GameObject("FollowerUI");
        followerUI.transform.SetParent(canvas.transform, false);
        var img = followerUI.AddComponent<Image>();
        img.raycastTarget = false;
        img.sprite = selectedUnit.icon;

        // Optionally set a default size
        var rt = followerUI.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(64f, 64f);
    }

    private void Update()
    {
        HandleFollow();
        HandleInput();
    }

    private void HandleFollow()
    {
        if (followerUI == null) return;

        Canvas canvas = followerUI.GetComponentInParent<Canvas>();
        if (canvas != null && canvas.renderMode != RenderMode.WorldSpace)
        {
            // UI canvas - position using screen coordinates
            followerUI.transform.position = Input.mousePosition;
        }
        else
        {
            // World-space follower
            Vector3 wp = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            wp.z = 0f;
            followerUI.transform.position = wp;
        }
    }

    private void HandleInput()
    {
        // Cancel placement with right-click or Escape
        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
        {
            CancelPlacement();
            return;
        }

        // Left-click to place
        if (Input.GetMouseButtonDown(0))
        {
            // Prevent placing when clicking over UI elements
            if (UnityEngine.EventSystems.EventSystem.current != null &&
                UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            // Check currency
            if (CurrencyManager.Instance != null)
            {
                int cost = selectedUnit.goldCost;
                if (CurrencyManager.Instance.coins < cost)
                {
                    Debug.Log("UnitPlacement: Not enough coins to place unit.");
                    CancelPlacement();
                    return;
                }

                CurrencyManager.Instance.SpendCoins(cost);
            }

            // Create placed object in world using SpriteRenderer
            Vector3 wp = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            wp.z = 0f;

            GameObject placed = new GameObject($"Placed_{selectedUnit.itemName}");
            var sr = placed.AddComponent<SpriteRenderer>();
            sr.sprite = selectedUnit.icon;
            placed.transform.position = wp;

            // Optionally add other components here (collider, scripts, etc.)

            Debug.Log($"UnitPlacement: Placed unit '{selectedUnit.itemName}' at {wp}");

            Destroy(gameObject);
        }
    }

    private void CancelPlacement()
    {
        if (followerUI != null) Destroy(followerUI);
        Destroy(gameObject);
        Debug.Log("UnitPlacement: Placement cancelled.");
    }
}
