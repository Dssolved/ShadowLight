using UnityEngine;

public class EnemyLightParticles : MonoBehaviour
{
    [SerializeField] ParticleSystem stopBurst;
    [SerializeField] Vector2 burstOffset;
    [SerializeField] float cooldownSeconds = 1f;

    ILightReactionSource source;
    float nextBurstTime;

    void Awake()
    {
        source = GetComponent<ILightReactionSource>();
    }

    void OnEnable()
    {
        source.StoppedByLight += OnStoppedByLight;
    }

    void OnDisable()
    {
        source.StoppedByLight -= OnStoppedByLight;
    }

    void OnStoppedByLight()
    {
        if (!JuiceSwitch.On || Time.time < nextBurstTime) return;

        nextBurstTime = Time.time + cooldownSeconds;
        Instantiate(stopBurst, (Vector2)transform.position + burstOffset, stopBurst.transform.rotation);
    }
}
