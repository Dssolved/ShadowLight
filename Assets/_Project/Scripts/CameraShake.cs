using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [SerializeField] float durationSeconds = 0.2f;
    [SerializeField] float magnitude = 0.15f;

    Vector3 restPosition;
    float timer;
    bool isShaking;

    void Awake()
    {
        restPosition = transform.localPosition;
    }

    void OnDisable()
    {
        transform.localPosition = restPosition;
        isShaking = false;
    }

    public void Shake()
    {
        timer = 0f;
        isShaking = true;
    }

    void Update()
    {
        if (!isShaking) return;

        timer += Time.unscaledDeltaTime;
        float remaining = 1f - Mathf.Clamp01(timer / durationSeconds);
        Vector2 offset = Random.insideUnitCircle * magnitude * remaining * remaining;
        transform.localPosition = restPosition + (Vector3)offset;

        if (timer >= durationSeconds)
        {
            transform.localPosition = restPosition;
            isShaking = false;
        }
    }
}
