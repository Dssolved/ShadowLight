using UnityEngine;

public class BrazierParticles : MonoBehaviour
{
    [SerializeField] BrazierGlow glow;
    [SerializeField] ParticleSystem litBurst;
    [SerializeField] Vector2 flameOffset = new Vector2(0f, 0.9f);

    void OnEnable()
    {
        glow.Lit += OnLit;
    }

    void OnDisable()
    {
        glow.Lit -= OnLit;
    }

    void OnLit()
    {
        if (!JuiceSwitch.On) return;

        Instantiate(litBurst, (Vector2)transform.position + flameOffset, litBurst.transform.rotation);
    }
}
