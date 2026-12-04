using System.Collections;
using UnityEngine;

// Wejscie gracza do tego triggera plynnie zmienia globalna mgle sceny (RenderSettings)
// na wartosci przypisane tej strefie. Kazdy obszar (np. kopalnia, cave) dostaje wlasny
// trigger z tym skryptem i swoimi wartosciami - przejscie miedzy obszarami automatycznie
// dopasowuje mgle, bez wzgledu na to, z ktorej strony gracz wejdzie.
public class FogZone : MonoBehaviour
{
    [SerializeField] private float targetFogDensity = 0.05f;
    [SerializeField] private Color targetFogColor = Color.gray;
    [SerializeField] private float transitionDuration = 2f;

    private Coroutine activeTransition;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // Jesli gracz wejdzie do kolejnej strefy w trakcie trwania poprzedniego przejscia,
        // przerywamy je i zaczynamy nowe od aktualnego stanu mgly.
        if (activeTransition != null) StopCoroutine(activeTransition);
        activeTransition = StartCoroutine(TransitionFog());
    }

    private IEnumerator TransitionFog()
    {
        float startDensity = RenderSettings.fogDensity;
        Color startColor = RenderSettings.fogColor;
        float t = 0f;

        while (t < transitionDuration)
        {
            t += Time.deltaTime;
            float lerpT = t / transitionDuration;
            RenderSettings.fogDensity = Mathf.Lerp(startDensity, targetFogDensity, lerpT);
            RenderSettings.fogColor = Color.Lerp(startColor, targetFogColor, lerpT);
            yield return null;
        }

        RenderSettings.fogDensity = targetFogDensity;
        RenderSettings.fogColor = targetFogColor;
    }
}
