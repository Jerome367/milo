using UnityEngine;
using UnityEngine.UI;

public class SummonButton : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SummonSystem summonSystem;
    private Button button;

    private void Start()
    {
        // Get the Button component attached to this GameObject
        button = GetComponent<Button>();

        if (button == null)
        {
            Debug.LogError("SummonButton script must be attached to a GameObject with a Button component!");
            return;
        }

        // If SummonSystem not assigned in inspector, try to find it
        if (summonSystem == null)
        {
            summonSystem = FindObjectOfType<SummonSystem>();
            if (summonSystem == null)
            {
                Debug.LogError("SummonSystem not found in the scene!");
                return;
            }
        }

        // Link the button click to the summon function
        button.onClick.AddListener(OnSummonButtonClicked);
    }

    private void OnSummonButtonClicked()
    {
        // Call the summon function from SummonSystem
        // The SummonSystem.PerformSummon() already handles:
        // - Coin checks
        // - Console logging
        // - Weight-based randomization
        // - Pity system
        summonSystem.PerformSummon();
    }

    private void OnDestroy()
    {
        // Clean up the listener to prevent memory leaks
        if (button != null)
            button.onClick.RemoveListener(OnSummonButtonClicked);
    }
}
