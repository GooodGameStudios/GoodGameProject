using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Logika ataku graczem - wymaga trzymanej bron (WeaponData), pilnuje cooldownu
// i zadaje obrazenia celowi, na ktory aktualnie patrzy gracz (PlayerInteractor).
// Animacja wachniecia (HandsAnimationController) reaguje na OnAttackPerformed,
// zamiast na surowy input - dzieki temu nie odgrywa sie bez trzymanej broni.
public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private PlayerInteractor interactor;
    [SerializeField] private Inventory inventory;
    [SerializeField] private float attackCooldown = 0.6f;

    private bool isOnCooldown;
    private WeaponData pendingWeapon;

    // Wywolywane, gdy atak faktycznie sie odbywa (bron w rece, cooldown gotowy) - niezaleznie od tego, czy cos trafil.
    public static event Action OnAttackPerformed;

    private void OnEnable()
    {
        WeaponHitRelay.OnWeaponHit += HandleWeaponHit;
    }

    private void OnDisable()
    {
        WeaponHitRelay.OnWeaponHit -= HandleWeaponHit;
    }

    // Callback z Input Systemu - wywolywany po wcisnieciu klawisza ataku.
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        TryAttack();
    }

    private void TryAttack()
    {
        if (isOnCooldown) return;
        if (inventory.ActiveSlot?.Item is not WeaponData weapon) return;

        StartCoroutine(CooldownRoutine());
        OnAttackPerformed?.Invoke();

        // Obrazenia zadawane sa nie tutaj, a w momencie, gdy animacja wachniecia
        // dolicza do klatki trafienia - patrz HandleWeaponHit/WeaponHitRelay.
        pendingWeapon = weapon;
    }

    // Wywolywane przez WeaponHitRelay.OnWeaponHit - Animation Event z klipu wachniecia,
    // odtwarzanego na Animatorze rak - w klatce, w ktorej kilof wizualnie trafia cel.
    private void HandleWeaponHit()
    {
        if (pendingWeapon == null) return;

        HitCurrentTarget(pendingWeapon);
        pendingWeapon = null;
    }

    private IEnumerator CooldownRoutine()
    {
        isOnCooldown = true;
        yield return new WaitForSeconds(attackCooldown);
        isOnCooldown = false;
    }

    // Zadaje obrazenia celowi z PlayerInteractor i, jesli ten ma Rigidbody, odrzuca go (knockback).
    private void HitCurrentTarget(WeaponData weapon)
    {
        if (interactor == null || interactor.CurrentTarget == null) return;

        GameObject target = interactor.CurrentTarget.AttackTarget;

        if (target.TryGetComponent(out IDamageable damageable))
        {
            // Cele oznaczone jako IRequiresPickaxe (np. kamienie/ruda w zlozu) przyjmuja
            // obrazenia tylko od bron oznaczonych jako kilof - inne bronie je ignoruja.
            bool requiresPickaxe = target.GetComponent<IRequiresPickaxe>() != null;

            if (!requiresPickaxe || weapon.IsPickaxe)
            {
                damageable.TakeDamage(weapon.Damage);
            }
        }

        if (weapon.Knockback > 0f && target.TryGetComponent(out Rigidbody rb))
        {
            Vector3 direction = interactor.InteractionOrigin.forward;
            rb.AddForce(direction * weapon.Knockback, ForceMode.Impulse);
        }
    }
}
