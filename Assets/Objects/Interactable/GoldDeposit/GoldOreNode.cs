using System.Collections;
using UnityEngine;

// Wywolywane przez GoldDepositManager, gdy ostatni kamien w zlozu zostaje
// zniszczony - ruda od razu wypada z zloza, zamieniajac sie w normalny
// podnoszalny WorldItem (fizyka + mozliwosc podniesienia).
public class GoldOreNode : MonoBehaviour
{
    [SerializeField] private ScriptableObject oreItemAsset;
    [SerializeField] private int stackCount = 1;
    [SerializeField] private Rigidbody oreRigidbody;

    // Ruda geometrycznie siedzi zagniezdzona w skalach/zlozu - w momencie
    // wlaczenia fizyki PhysX moze w jednym kroku wypychac ja z nakladajacych
    // sie kolizji ("eksplozja fizyki"), dajac wrazenie nieskonczonej sily.
    [SerializeField] private float maxLaunchVelocity = 6f;
    [SerializeField] private int settleFixedFrames = 3;

    // Domyslny Rigidbody ma linearDamping/angularDamping bliskie 0, wiec ruda
    // bez tego traci energie tylko przez tarcie z collidera przy odbiciach -
    // osiada wtedy bardzo dlugo.
    [SerializeField] private float rigidbodyDrag = 1.5f;
    [SerializeField] private float rigidbodyAngularDrag = 3f;

    public void OnMined()
    {
        if (oreRigidbody != null)
        {
            oreRigidbody.linearDamping = rigidbodyDrag;
            oreRigidbody.angularDamping = rigidbodyAngularDrag;
            oreRigidbody.maxLinearVelocity = maxLaunchVelocity;
            oreRigidbody.isKinematic = false;
            StartCoroutine(SettlePhysics());
        }

        WorldItem worldItem = gameObject.AddComponent<WorldItem>();
        worldItem.Initialize(oreItemAsset as IItemData, stackCount);
    }

    // Gasi predkosc przez kilka pierwszych krokow fizyki, zeby wypychanie z
    // nakladania sie kolizji bylo plynne, a nie jednorazowym impulsem - oprocz
    // samego capu maxLinearVelocity, ktory ogranicza sile tego wypychania od razu.
    private IEnumerator SettlePhysics()
    {
        for (int i = 0; i < settleFixedFrames; i++)
        {
            yield return new WaitForFixedUpdate();
            oreRigidbody.linearVelocity = Vector3.zero;
            oreRigidbody.angularVelocity = Vector3.zero;
        }
    }
}
