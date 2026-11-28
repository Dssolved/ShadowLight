using TMPro;
using UnityEngine;

public class FpsCounter : MonoBehaviour
{
    [SerializeField] TMP_Text label;
    [SerializeField] float refreshSeconds = 0.5f;

    float timer;
    int frames;

    void Awake()
    {
        if (!Debug.isDebugBuild) gameObject.SetActive(false);
    }

    void Update()
    {
        frames++;
        timer += Time.unscaledDeltaTime;
        if (timer < refreshSeconds) return;

        label.text = Mathf.RoundToInt(frames / timer) + " FPS";
        frames = 0;
        timer = 0f;
    }
}
