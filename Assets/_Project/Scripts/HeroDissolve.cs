using UnityEngine;

public class HeroDissolve : MonoBehaviour
{
    static readonly int DissolveId = Shader.PropertyToID("_Dissolve");

    [SerializeField] Hero hero;
    [SerializeField] SpriteRenderer target;
    [SerializeField] float delaySeconds = 0.13f;
    [SerializeField] float dissolveSeconds = 0.7f;

    MaterialPropertyBlock block;
    bool isBurning;
    float timer;

    void Awake()
    {
        block = new MaterialPropertyBlock();
    }

    void OnEnable()
    {
        hero.Died += OnDied;
        hero.Respawned += OnRespawned;
    }

    void OnDisable()
    {
        hero.Died -= OnDied;
        hero.Respawned -= OnRespawned;
    }

    void OnDied()
    {
        if (!JuiceSwitch.On) return;

        isBurning = true;
        timer = 0f;
    }

    void OnRespawned()
    {
        isBurning = false;
        SetAmount(0f);
    }

    void Update()
    {
        if (!isBurning) return;

        timer += Time.deltaTime;
        SetAmount(Mathf.Clamp01((timer - delaySeconds) / dissolveSeconds));
    }

    void SetAmount(float amount)
    {
        target.GetPropertyBlock(block);
        block.SetFloat(DissolveId, amount);
        target.SetPropertyBlock(block);
    }
}
