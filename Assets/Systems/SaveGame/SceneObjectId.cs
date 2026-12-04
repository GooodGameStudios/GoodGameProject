using System;
using UnityEngine;
#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
#endif

// Stabilny, unikalny identyfikator obiektu rozstawionego recznie w scenie - uzywany
// przez system zapisu do rozpoznania KONKRETNEJ instancji (np. tego zloza, tego
// WorldItem), niezaleznie od jej pozycji w hierarchii czy nazwy. Id jest generowane
// i zamrazane w edytorze (OnValidate) - w buildzie/runtime komponent tylko je odczytuje.
[DisallowMultipleComponent]
public class SceneObjectId : MonoBehaviour
{
    [SerializeField] private string id;

    public string Id => id;

#if UNITY_EDITOR
    // Rejestr id -> instancja aktywna w biezacej sesji edytora - wykrywa kolizje
    // (np. po Ctrl+D na obiekcie, ktory skopiuje tez wartosc "id").
    private static readonly Dictionary<string, SceneObjectId> ActiveIds = new();

    // "Reset" z menu kontekstowego komponentu (albo pierwsze dodanie komponentu) nie
    // wywoluje automatycznie OnValidate w Unity - trzeba to zrobic recznie, inaczej
    // przycisk Reset w Inspectorze czysci id, ale nigdy nie generuje nowego.
    private void Reset()
    {
        id = string.Empty;
        OnValidate();
    }

    private void OnValidate()
    {
        // Prefab asset (nie instancja w scenie) nigdy nie powinien zamrozic
        // konkretnego id - kazda instancja postawiona z niego w scenie potrzebuje wlasnego.
        if (EditorUtility.IsPersistent(this) || PrefabUtility.IsPartOfPrefabAsset(this))
        {
            if (!string.IsNullOrEmpty(id))
            {
                id = string.Empty;
                EditorUtility.SetDirty(this);
            }
            return;
        }

        // owner != null odrzuca "duchy" poprzednich instancji tego samego obiektu -
        // ActiveIds (static) nie czysci sie przy zwyklym przeladowaniu sceny (np.
        // SceneManager.LoadScene z menu pauzy), wiec bez tego sprawdzenia kazde
        // ponowne wczytanie tej samej sceny w tej samej sesji Play myliloby wlasna
        // (juz zniszczona) poprzednia instancje z prawdziwa kolizja i generowalo nowe id.
        if (string.IsNullOrEmpty(id) || (ActiveIds.TryGetValue(id, out SceneObjectId owner) && owner != null && owner != this))
        {
            id = Guid.NewGuid().ToString("N");
            EditorUtility.SetDirty(this);
        }

        ActiveIds[id] = this;
    }
#endif
}
