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
