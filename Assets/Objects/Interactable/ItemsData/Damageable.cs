using UnityEngine;
using UnityEngine.Events;

// Generyczny cel ataku (np. ruda, skala) - trzyma pasek HP i wystawia UnityEventy,
// zeby efekty/drop/zniszczenie mozna bylo podpiac w Inspectorze per-prefab,
// bez kolejnego skryptu na kazdy typ obiektu.
public class Damageable : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 50f;
    [SerializeField] private UnityEvent onDamaged;
    [SerializeField] private UnityEvent onDeath;
    // Dla obiektow, ktore po smierci maja po prostu zniknac (np. kamienie w zlozu) -
    // bez potrzeby podpinania Destroy w onDeath recznie w Inspectorze.
    [SerializeField] private bool destroyOnDeath;

    private float currentHealth;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead { get; private set; }

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (IsDead) return;

        currentHealth = Mathf.Max(0f, currentHealth - amount);
        onDamaged?.Invoke();

        if (currentHealth <= 0f)
        {
            IsDead = true;
            onDeath?.Invoke();

            if (destroyOnDeath) Destroy(gameObject);
        }
    }

    // Wymusza smierc niezaleznie od obecnego HP - np. przy zawaleniu sciany
    // zloza, gdzie reszta kamieni "umiera" naraz, nie przez normalne obrazenia.
    public void Kill()
    {
        if (IsDead) return;

        currentHealth = 0f;
        IsDead = true;
        onDeath?.Invoke();

        if (destroyOnDeath) Destroy(gameObject);
    }
}
