using Ilumisoft.HealthSystem;
using UnityEngine;

public class HealthBarReaction : MonoBehaviour, IHealthValueChangedReaction
{
    public HealthComponent healthBar;

    public void OnHealthValueChanged(int newHealth)
    {
        healthBar.SetHealth(newHealth);
    }
}
