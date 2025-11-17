using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Attach to the ScrollRect GameObject (or a child of the ScrollRect) to ensure
// mouse-wheel and pointer scroll events are forwarded reliably to the ScrollRect.
public class InventoryScrollHelper : MonoBehaviour, IScrollHandler, IPointerEnterHandler, IPointerExitHandler
{
    public ScrollRect scrollRect;
    [Range(0.1f, 10f)] public float scrollMultiplier = 1f;
    [Tooltip("When true, automatically add a transparent Image to the viewport if it has no Graphic so UI events are received.")]
    public bool ensureViewportHasRaycastTarget = true;
    [Tooltip("Enable to log internal hit tests and wheel values for debugging.")]
    public bool debugMode = false;

    bool isPointerOver = false;

    private void Awake()
    {
        if (scrollRect == null)
            scrollRect = GetComponentInParent<ScrollRect>();

        if (scrollRect == null)
            Debug.LogWarning("InventoryScrollHelper: No ScrollRect assigned or found in parents.");
        else
        {
            // Ensure viewport will accept pointer events (some setups omit a Graphic on the viewport)
            if (ensureViewportHasRaycastTarget && scrollRect.viewport != null)
            {
                var hasGraphic = scrollRect.viewport.GetComponent<Graphic>() != null;
                if (!hasGraphic)
                {
                    var img = scrollRect.viewport.gameObject.AddComponent<Image>();
                    img.color = new Color(0f, 0f, 0f, 0f); // fully transparent but raycastable
                    if (debugMode) Debug.Log("InventoryScrollHelper: Added transparent Image to viewport to receive pointer events.");
                }
            }
        }
    }

    // Interface methods (kept in case EventSystem sends pointer events)
    public void OnPointerEnter(PointerEventData eventData)
    {
        isPointerOver = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isPointerOver = false;
    }

    // Called by Unity when the pointer scrolls while over this UI element
    public void OnScroll(PointerEventData eventData)
    {
        if (scrollRect == null) return;

        // eventData.scrollDelta.y is positive when scrolling up
        float delta = eventData.scrollDelta.y * scrollMultiplier * 0.1f;
        if (debugMode) Debug.Log($"InventoryScrollHelper.OnScroll delta={delta}");
        scrollRect.verticalNormalizedPosition += delta;
        scrollRect.verticalNormalizedPosition = Mathf.Clamp01(scrollRect.verticalNormalizedPosition);
    }

    private void Update()
    {
        // Fallback: respond to mouse wheel when pointer is over the ScrollRect viewport (no pointer-enter required)
        if (scrollRect == null) return;

        RectTransform viewport = scrollRect.viewport != null ? scrollRect.viewport : scrollRect.GetComponent<RectTransform>();
        if (viewport == null) return;

        // Determine which camera to use for the check. For ScreenSpaceOverlay, camera can be null.
        Camera cam = null;
        Canvas cv = viewport.GetComponentInParent<Canvas>();
        if (cv != null && cv.renderMode != RenderMode.ScreenSpaceOverlay)
            cam = cv.worldCamera;

        Vector2 mousePos = Input.mousePosition;
        bool overViewport = RectTransformUtility.RectangleContainsScreenPoint(viewport, mousePos, cam);

        if (!overViewport)
        {
            if (debugMode) Debug.Log("InventoryScrollHelper: mouse not over viewport");
            return;
        }

        float wheel = Input.mouseScrollDelta.y;
        if (Mathf.Abs(wheel) > 0.001f)
        {
            float delta = wheel * scrollMultiplier * 0.1f;
            if (debugMode) Debug.Log($"InventoryScrollHelper: wheel={wheel} delta={delta}");
            scrollRect.verticalNormalizedPosition += delta;
            scrollRect.verticalNormalizedPosition = Mathf.Clamp01(scrollRect.verticalNormalizedPosition);

            // If Unity's event system doesn't send OnScroll, simulate it
            var ped = new PointerEventData(EventSystem.current);
            ped.scrollDelta = new Vector2(0f, wheel);
            ExecuteEvents.Execute<IScrollHandler>(scrollRect.gameObject, ped, ExecuteEvents.scrollHandler);
        }
    }
}
