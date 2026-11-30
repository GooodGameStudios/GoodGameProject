using System.Collections.Generic;
using UnityEngine;

// Reprezentuje cale zloze jako jeden logiczny cel atakow - gracz nie musi
// celowac w kazdy kamien osobno (patrz Highlightable.AttackTarget): kazdy
// atak trafiajacy w cokolwiek nalezace do tej samej grupy - w tym w sama
// rude, zanim zostanie wydobyta - trafia w pierwszy wciaz zywy kamien z
// listy "rockOrder". Gdy ostatni kamien zostaje zniszczony, cala ruda z
// "goldOreNodes" natychmiast wypada ze zloza (GoldOreNode.OnMined).
public class GoldDepositManager : MonoBehaviour, IDamageable, IRequiresPickaxe
{
    [SerializeField] private List<Damageable> rockOrder;
    [SerializeField] private List<GoldOreNode> goldOreNodes;

    private int rocksDestroyed;

    public void TakeDamage(float amount)
    {
        foreach (Damageable rock in rockOrder)
        {
            if (rock != null && !rock.IsDead)
            {
                rock.TakeDamage(amount);
                return;
            }
        }
    }

    // Podlaczane w Inspectorze pod Damageable.onDeath kazdego kamienia w zlozu.
    public void NotifyRockDestroyed()
    {
        rocksDestroyed++;

        if (rocksDestroyed < rockOrder.Count) return;

        foreach (GoldOreNode goldOreNode in goldOreNodes)
        {
            if (goldOreNode != null) goldOreNode.OnMined();
        }
    }
}
