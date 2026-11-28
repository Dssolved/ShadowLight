using UnityEngine;

public class HitFlash : MonoBehaviour
{
    static readonly int FlashAmountId = Shader.PropertyToID("_FlashAmount");

    [SerializeField] SpriteRenderer target;
    [SerializeField] float holdSeconds = 0.08f;
    [SerializeField] float fadeSeconds = 0.05f;

    MaterialPropertyBlock block;
    float timer;

    void Awake()
    {
        block = new MaterialPropertyBlock();
        timer = holdSeconds + fadeSeconds;
    }

    public void Flash()
    {
        timer = 0f;
        SetAmount(1f);
    }

    void Update()
    {
        if (timer >= holdSeconds + fadeSeconds) return;

        timer += Time.deltaTime;
        SetAmount(1f - Mathf.Clamp01((timer - holdSeconds) / fadeSeconds));
    }

    void SetAmount(float amount)
    {
        target.GetPropertyBlock(block);
        block.SetFloat(FlashAmountId, amount);
        target.SetPropertyBlock(block);
    }
}
