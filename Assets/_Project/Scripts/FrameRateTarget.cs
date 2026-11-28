using UnityEngine;

public class FrameRateTarget : MonoBehaviour
{
    [SerializeField] int framesPerSecond = 60;

    void Awake()
    {
        Application.targetFrameRate = framesPerSecond;
    }
}
