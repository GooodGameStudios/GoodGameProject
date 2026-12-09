using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private Slider healthSlider;
    [SerializeField] private DialogueData nameofdialogue;


    private void OnEnable()
    {
        PlayerHealth.OnHealthChanged += UpdateHealthUI;
    }

    private void OnDisable()
    {
        PlayerHealth.OnHealthChanged -= UpdateHealthUI;
    }

    //
    private void UpdateHealthUI(float currentHealth, float maxHealth)
    {
        DialogueEvents.RequestDialogue(nameofdialogue);
        if (healthSlider == null)
            return;
        if (maxHealth <= 0f)
        {
            healthSlider.value = 0f;
            return;
        }
        healthSlider.value = currentHealth / maxHealth;
    }
}