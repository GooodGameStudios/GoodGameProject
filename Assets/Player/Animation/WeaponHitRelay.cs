using System;
using UnityEngine;

// Umieszczane na tym samym GameObjekcie co Animator rak (f_hands_01) - Animation
// Event na klipie wachniecia wywoluje OnWeaponHitFrame w klatce, w ktorej kilof
// faktycznie wizualnie trafia, zamiast zadawac obrazenia natychmiast po wcisnieciu
// ataku (patrz PlayerAttack.HandleWeaponHit).
public class WeaponHitRelay : MonoBehaviour
{
    public static event Action OnWeaponHit;

    // Podlaczane jako Animation Event na klipie wachniecia (np. "HitPickaxe").
    public void OnWeaponHitFrame()
    {
        OnWeaponHit?.Invoke();
    }
}
