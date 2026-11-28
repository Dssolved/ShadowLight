using UnityEngine;

public class DoorParticles : MonoBehaviour
{
    [SerializeField] Door door;
    [SerializeField] ParticleSystem winBurst;
    [SerializeField] Vector2 burstOffset;

    void OnEnable()
    {
        door.Opened += OnOpened;
    }

    void OnDisable()
    {
        door.Opened -= OnOpened;
    }

    void OnOpened()
    {
        if (!JuiceSwitch.On) return;

        Instantiate(winBurst, (Vector2)transform.position + burstOffset, winBurst.transform.rotation);
    }
}
