using System.Collections.Generic;
using UnityEngine;

// Podswietla razem wszystkie obiekty nalezace do tej samej grupy (np. cale
// zloze - kamienie + ruda), zamiast kazdy z nich osobno. Czlonkowie
// rejestruja sie sami w Highlightable.Awake (patrz pole "group" w Highlightable),
// wiec nie trzeba ich recznie wypisywac w Inspectorze - wystarczy, zeby kazdy
// z nich wskazywal na ten sam HighlightGroup.
public class HighlightGroup : MonoBehaviour
{
    private readonly List<Highlightable> members = new();

    public void Register(Highlightable member) => members.Add(member);

    public void Unregister(Highlightable member) => members.Remove(member);

    public void SetHighlighted(bool highlighted)
    {
        foreach (Highlightable member in members)
        {
            member.ApplyLayer(highlighted);
        }
    }
}
