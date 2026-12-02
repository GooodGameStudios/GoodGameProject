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
    private bool suppressOreOnRestore;

    // Odczytywane przez DepositSaveDataProvider przy zapisie gry.
    public int RocksDestroyed => rocksDestroyed;

    // Ruda nie jest pobierana z puli (GoldOreNode.OnMined dolepia WorldItem do
    // wlasnego obiektu) - WorldItemPoolManager.Release() bez PooledObject robi
    // zwykly Destroy(). Wiec "ruda zostala podniesiona" == jej GoldOreNode jest juz
    // zniszczony (Unity traktuje to jako == null). Jesli lista jest pusta, nie ma
    // czego podnosic - false.
    public bool OreCollected
    {
        get
        {
            if (goldOreNodes.Count == 0) return false;

            foreach (GoldOreNode node in goldOreNodes)
            {
                if (node != null) return false;
            }

            return true;
        }
    }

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

        // Przy odtwarzaniu z zapisu (RestoreMinedRocks) ta sciezka jest odpalana
        // ponownie, zeby zawalic kamienie. Jesli ruda byla juz podniesiona przed
        // zapisem, nie wolno jej wypuszczac przez OnMined() (fizyka + WorldItem) -
        // ale sam GoldOreNode trzeba mimo to usunac, bo inaczej po usunieciu
        // zaslaniajacych go kamieni zostanie widoczny (choc juz nie do podniesienia),
        // sprawiajac wrazenie, ze ruda "wrocila".
        if (suppressOreOnRestore)
        {
            foreach (GoldOreNode goldOreNode in goldOreNodes)
            {
                if (goldOreNode != null) Destroy(goldOreNode.gameObject);
            }
            return;
        }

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
    public void RestoreMinedRocks(int count, bool oreAlreadyCollected)
    {
        int toKill = Mathf.Min(count, rockOrder.Count);

        suppressOreOnRestore = oreAlreadyCollected;

        for (int i = 0; i < toKill; i++)
        {
            if (rockOrder[i] == null || rockOrder[i].IsDead) continue;

            // Kamien juz raz "umarl" w poprzedniej sesji - przy odtwarzaniu nie
            // powinien ponownie odegrac fizyki/zanikania (RockDeathEffect), tylko
            // od razu zniknac.
            if (rockOrder[i].TryGetComponent(out RockDeathEffect deathEffect))
            {
                deathEffect.SkipNextDeathAnimation();
            }

            rockOrder[i].Kill();
        }

        suppressOreOnRestore = false;
    }
}
