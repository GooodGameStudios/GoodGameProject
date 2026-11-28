using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100.0f;

    private float currentHealth;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    public static event Action<float, float> OnHealthChanged;


    private void Awake()
    {
        currentHealth = maxHealth;
        HealthChange();
    }


    private void HealthChange()
    {
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }


    public void TakeDamage(float amount)
    {
        if (amount <= 0f || currentHealth <= 0f)
            return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        HealthChange();
    }
}