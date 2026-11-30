using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class Highlightable : MonoBehaviour
{
    [SerializeField] private string outlineLayerName = "Outline";

    // Opcjonalne - jesli wypelnione (np. kamienie/ruda w tym samym zlozu wskazuja
    // na ten sam HighlightGroup), podswietlenie tego obiektu obejmuje cala grupe
    // naraz, zamiast tylko jego samego.
    [SerializeField] private HighlightGroup group;

    // Gdy zaznaczone, obiekt podswietla sie tylko jako czesc grupy - jesli
    // "group" nie jest wypelnione, nie podswietla sie w ogole (bez tego, domyslnie
    // podswietla sie sam, tak jak bez grupy).
    [SerializeField] private bool onlyHighlightWhenGrouped;

    private int outlineLayer;
    private int defaultLayer;
    private bool isHighlighted;

    private void Awake()
    {
        defaultLayer = gameObject.layer;
        outlineLayer = LayerMask.NameToLayer(outlineLayerName);

        if (group != null) group.Register(this);
    }

    private void OnDestroy()
    {
        if (group != null) group.Unregister(this);
    }

    // Wywolywane np. przy smierci obiektu, ktory jeszcze chwile zyje (fizyka +
    // opozniony Destroy) - w przeciwienstwie do samego "enabled = false", to
    // faktycznie wyrejestrowuje obiekt z grupy, zeby HighlightGroup.SetHighlighted
    // (ktore wola ApplyLayer bezposrednio, z pominieciem enabled) juz go nie dotykalo.
    public void LeaveGroup()
    {
        // Zostaje zarejestrowany (nie null'ujemy "group"): SetHighlighted(false), ktore
        // PlayerInteractor wywola na tym obiekcie przy zmianie celu, wciaz musi dojsc
        // do grupy, zeby poprawnie zgasic podswietlenie calego zloza.
        if (group != null) group.Unregister(this);

        ApplyLayer(false);
    }

    // Wywolywane przez PlayerInteractor, gdy gracz zaczyna/przestaje patrzec na ten obiekt.
    public void SetHighlighted(bool highlighted)
    {
        if (group != null)
        {
            group.SetHighlighted(highlighted);
        }
        else if (!onlyHighlightWhenGrouped)
        {
            ApplyLayer(highlighted);
        }
    }

    // Obiekt, ktory faktycznie powinien otrzymac atak - gdy ten obiekt nalezy do
    // grupy (np. cale zloze), to grupa, inaczej on sam. Dzieki temu gracz nie musi
    // celowac w konkretny element grupy (np. jeden kamien) - wystarczy, ze patrzy
    // na ktorykolwiek z nich (patrz PlayerAttack.HitCurrentTarget).
    public GameObject AttackTarget => group != null ? group.gameObject : gameObject;

    // Surowa zmiana warstwy tego konkretnego obiektu - wywolywana przez HighlightGroup
    // dla kazdego czlonka, albo przez SetHighlighted bezposrednio, gdy obiekt nie nalezy do grupy.
    public void ApplyLayer(bool highlighted)
    {
        if (isHighlighted == highlighted) return;
        if (outlineLayer < 0) return;

        isHighlighted = highlighted;
        gameObject.layer = highlighted ? outlineLayer : defaultLayer;
    }
}
