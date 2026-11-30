using System.Reflection;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;

// Jednorazowe narzedzie edytorowe: konfiguruje kazdy kamien (kazdy child z
// komponentem Damageable) pod danym prefabem zloza tak samo, jak dotad robilo
// sie to recznie w Inspectorze - dodaje RockDeathEffect (jesli brakuje),
// wylacza destroyOnDeath i podpina Damageable.onDeath pod
// GoldDepositManager.NotifyRockDestroyed + RockDeathEffect.OnDeath.
// Uzywa PrefabUtility.LoadPrefabContents/SaveAsPrefabAsset, zeby Unity samo
// policzylo poprawne nested-prefab-override dane (fileIDy/guidy) - bez
// recznego grzebania w YAML prefaba.
public static class RockWallSetupTool
{
    private const string FinalWallPrefabPath = "Assets/Objects/Interactable/GoldDeposit/final wall.prefab";

    [MenuItem("Tools/Gold Deposit/Configure Final Wall Rocks")]
    private static void ConfigureFinalWallRocks()
    {
        ConfigureRocksInPrefab(FinalWallPrefabPath);
    }

    // Zeruje minImpulse/maxImpulse na juz skonfigurowanych RockDeathEffect -
    // kamienie po smierci maja po prostu opadac pod wplywem grawitacji, a nie
    // byc "wystrzeliwane" losowym AddForce.
    [MenuItem("Tools/Gold Deposit/Remove Launch Impulse From Final Wall Rocks")]
    private static void RemoveLaunchImpulseFromFinalWallRocks()
    {
        RemoveLaunchImpulseInPrefab(FinalWallPrefabPath);
    }

    private static void RemoveLaunchImpulseInPrefab(string prefabPath)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);

        try
        {
            RockDeathEffect[] rockDeathEffects = root.GetComponentsInChildren<RockDeathEffect>(true);

            foreach (RockDeathEffect rockDeathEffect in rockDeathEffects)
            {
                SerializedObject so = new SerializedObject(rockDeathEffect);
                so.FindProperty("minImpulse").floatValue = 0f;
                so.FindProperty("maxImpulse").floatValue = 0f;
                so.ApplyModifiedProperties();
            }

            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            Debug.Log($"{prefabPath}: wyzerowano impuls na {rockDeathEffects.Length} kamieniach.");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static void ConfigureRocksInPrefab(string prefabPath)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);

        try
        {
            GoldDepositManager manager = root.GetComponent<GoldDepositManager>();
            if (manager == null)
            {
                Debug.LogError($"{prefabPath}: nie znaleziono GoldDepositManager na root.");
                return;
            }

            int configuredCount = 0;

            foreach (Transform child in root.transform)
            {
                // Damageable/Highlightable nie siedza na rootcie instancji p_rock_0X,
                // a na zagniezdzonym dziecku z meshem (np. "f_rocks_01") - stad
                // GetComponentInChildren, nie GetComponent.
                Damageable damageable = child.GetComponentInChildren<Damageable>();
                if (damageable == null) continue;

                GameObject rockObject = damageable.gameObject;

                RockDeathEffect rockDeathEffect = rockObject.GetComponent<RockDeathEffect>();
                if (rockDeathEffect == null)
                {
                    rockDeathEffect = rockObject.AddComponent<RockDeathEffect>();
                }

                SetDestroyOnDeath(damageable, false);
                WireOnDeath(damageable, manager, rockDeathEffect);

                configuredCount++;
            }

            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            Debug.Log($"{prefabPath}: skonfigurowano {configuredCount} kamieni.");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static void SetDestroyOnDeath(Damageable damageable, bool value)
    {
        SerializedObject so = new SerializedObject(damageable);
        SerializedProperty prop = so.FindProperty("destroyOnDeath");
        prop.boolValue = value;
        so.ApplyModifiedProperties();
    }

    private static void WireOnDeath(Damageable damageable, GoldDepositManager manager, RockDeathEffect rockDeathEffect)
    {
        FieldInfo field = typeof(Damageable).GetField("onDeath", BindingFlags.NonPublic | BindingFlags.Instance);
        UnityEvent onDeath = (UnityEvent)field.GetValue(damageable);

        RemoveExistingListener(onDeath, manager, nameof(GoldDepositManager.NotifyRockDestroyed));
        RemoveExistingListener(onDeath, rockDeathEffect, nameof(RockDeathEffect.OnDeath));

        UnityEventTools.AddPersistentListener(onDeath, manager.NotifyRockDestroyed);
        UnityEventTools.AddPersistentListener(onDeath, rockDeathEffect.OnDeath);

        EditorUtility.SetDirty(damageable);
    }

    private static void RemoveExistingListener(UnityEvent unityEvent, Object target, string methodName)
    {
        for (int i = unityEvent.GetPersistentEventCount() - 1; i >= 0; i--)
        {
            if (unityEvent.GetPersistentTarget(i) == target && unityEvent.GetPersistentMethodName(i) == methodName)
            {
                UnityEventTools.RemovePersistentListener(unityEvent, i);
            }
        }
    }
}
