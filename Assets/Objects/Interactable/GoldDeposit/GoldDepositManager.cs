using System.Collections.Generic;
using UnityEngine;

// Reprezentuje cale zloze jako jeden logiczny cel atakow - gracz nie musi
// celowac w kazdy kamien osobno (patrz Highlightable.AttackTarget): kazdy
// atak trafiajacy w cokolwiek nalezace do tej samej grupy - w tym w sama
// rude, zanim zostanie wydobyta - trafia w pierwszy wciaz zywy kamien z
// listy "rockOrder". Gdy ostatni kamien zostaje zniszczony, cala ruda z
// "goldOreNodes" natychmiast wypada ze zloza (GoldOreNode.OnMined).
//
// Dla duzych scian zlozowych: po "collapseAfterRocks" wybitych kamieniach
// (0 = wylaczone) reszta kamieni w "rockOrder" "umiera" naraz (Damageable.Kill),
// symulujac zawalenie sie sciany - kazdy z nich odpala wlasny RockDeathEffect
// (fizyka + fade), tak jak przy normalnej smierci.
public class GoldDepositManager : MonoBehaviour, IDamageable, IRequiresPickaxe
{
    [SerializeField] private List<Damageable> rockOrder;
    [SerializeField] private List<GoldOreNode> goldOreNodes;
    [SerializeField] private int collapseAfterRocks;

    private int rocksDestroyed;

    // Odczytywane przez DepositSaveDataProvider przy zapisie gry.
    public int RocksDestroyed => rocksDestroyed;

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

        if (collapseAfterRocks > 0 && rocksDestroyed == collapseAfterRocks)
        {
            CollapseRemainingRocks();
        }

        if (rocksDestroyed < rockOrder.Count) return;

        foreach (GoldOreNode goldOreNode in goldOreNodes)
        {
            if (goldOreNode != null) goldOreNode.OnMined();
        }
    }

    private void CollapseRemainingRocks()
    {
        foreach (Damageable rock in rockOrder)
        {
            if (rock != null && !rock.IsDead) rock.Kill();
        }
    }

    // Przywraca stan zloza po wczytaniu zapisu (DepositSaveDataReceiver), odtwarzajac
    // wczesniej wybite kamienie przez ta sama sciezke co normalne zniszczenie
    // (Damageable.Kill) - zawalenie sciany i wypadniecie rudy dzieje sie samo, przez
    // juz istniejacy NotifyRockDestroyed, bez duplikowania tej logiki tutaj.
    public void RestoreMinedRocks(int count)
    {
        int toKill = Mathf.Min(count, rockOrder.Count);
        Debug.Log($"[GoldDepositManager] {name}: RestoreMinedRocks({count}), rockOrder.Count={rockOrder.Count}, toKill={toKill}");

        for (int i = 0; i < toKill; i++)
        {
            if (rockOrder[i] != null && !rockOrder[i].IsDead)
            {
                rockOrder[i].Kill();
            }
            else
            {
                Debug.Log($"[GoldDepositManager] {name}: rockOrder[{i}] jest null albo juz mial IsDead=true przed RestoreMinedRocks.");
            }
        }
    }
}
