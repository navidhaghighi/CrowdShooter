using UnityEngine;

public class FloatingLabelReaction : MonoBehaviour, ISoldierCountChangedReaction
{
    [SerializeField] private FloatingLabel prefab;
    [SerializeField] private Transform parent;

    private FloatingLabel activeLabel;
    private int accumulatedDelta = 0;

    private bool initialized = false;

    public void OnSoldierCountChanged(int newCount, int delta, bool silent)
    {
        // First call is just initialization baseline
        if (!initialized)
        {
            initialized = true;
            return;
        }

        // Skip if silent or no change
        if (silent || delta == 0)
            return;

        // If a label is already active, just update it
        if (activeLabel != null)
        {
            accumulatedDelta += delta;
            string text = (accumulatedDelta > 0 ? "+" : "") + accumulatedDelta + " Soldiers!";
            Color color = accumulatedDelta > 0 ? Color.green : Color.red;
            activeLabel.UpdateText(text, color);
        }
        else
        {
            // First label
            accumulatedDelta = delta;
            activeLabel = Instantiate(
                prefab,
                transform.position + Vector3.up * 2f, // spawn slightly above
                Quaternion.identity,
                parent
            );
            activeLabel.gameObject.SetActive(true);

            string text = (delta > 0 ? "+" : "") + delta + " Soldiers!";
            Color color = delta > 0 ? Color.green : Color.red;
            activeLabel.Initialize(text, color);

            // When destroyed, clear reference
            activeLabel.OnDestroyed += () =>
            {
                activeLabel = null;
                accumulatedDelta = 0;
            };
        }
    }
}