using UnityEngine;

public class HeroParticles : MonoBehaviour
{
    [SerializeField] Hero hero;
    [SerializeField] ParticleSystem hitBurst;
    [SerializeField] ParticleSystem landBurst;
    [SerializeField] ParticleSystem respawnBurst;
    [SerializeField] Vector2 bodyOffset = new Vector2(0f, -0.35f);
    [SerializeField] Vector2 feetOffset = new Vector2(0f, -1f);

    void OnEnable()
    {
        hero.Hit += OnHit;
        hero.Landed += OnLanded;
        hero.Respawned += OnRespawned;
    }

    void OnDisable()
    {
        hero.Hit -= OnHit;
        hero.Landed -= OnLanded;
        hero.Respawned -= OnRespawned;
    }

    void OnHit()
    {
        Spawn(hitBurst, bodyOffset);
    }

    void OnLanded()
    {
        Spawn(landBurst, feetOffset);
    }

    void OnRespawned()
    {
        Spawn(respawnBurst, bodyOffset);
    }

    void Spawn(ParticleSystem prefab, Vector2 offset)
    {
        if (!JuiceSwitch.On) return;

        Instantiate(prefab, (Vector2)hero.transform.position + offset, prefab.transform.rotation);
    }
}
