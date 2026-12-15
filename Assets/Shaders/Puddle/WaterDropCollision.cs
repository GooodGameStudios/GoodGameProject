using System.Collections.Generic;
using UnityEngine;

// Laczy krople wody z kaluzami postawionymi recznie przez projektanta:
// montowany na tym samym obiekcie co Particle System kropli ("Drop"), ktory
// musi miec w module Collision wlaczone "Send Collision Messages" (inaczej
// OnParticleCollision nigdy sie nie wywola). Gdy kropla trafi w collider
// obiektu z komponentem PuddleSurface, odpala na nim fale w miejscu
// uderzenia; trafienie w cokolwiek innego (np. goly kamien bez kaluzy) nic
// nie robi - skrypt niczego sam nie tworzy.
[RequireComponent(typeof(ParticleSystem))]
public class WaterDropCollision : MonoBehaviour
{
    private ParticleSystem dropParticles;
    private readonly List<ParticleCollisionEvent> collisionEvents = new List<ParticleCollisionEvent>();

    private void Awake()
    {
        dropParticles = GetComponent<ParticleSystem>();
    }

    private void OnParticleCollision(GameObject other)
    {
        PuddleSurface puddle = other.GetComponentInParent<PuddleSurface>();
        if (puddle == null)
        {
            return;
        }

        int count = dropParticles.GetCollisionEvents(other, collisionEvents);

        for (int i = 0; i < count; i++)
        {
            puddle.TriggerRipple(collisionEvents[i].intersection);
        }
    }
}
