using System;
using UnityEngine;

// Podlaczany (w oknie Animator) do stanu "pick_up" w Hands.controller.
// Informuje (przez event), ze animacja podniesienia przedmiotu faktycznie sie
// zaczela, zeby model trzymanej broni (WeaponHolderController) mogl zostac
// schowany na czas tej animacji - patrz WeaponHolderController.HandlePickUpStarted.
public class PickUpStateBehaviour : StateMachineBehaviour
{
    public static event Action OnPickUpStarted;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        OnPickUpStarted?.Invoke();
    }
}
