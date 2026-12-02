using System.Collections;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    [SerializeField] float stopSeconds = 0.05f;
    [SerializeField] float stopTimeScale = 0.05f;

    bool isStopping;

    void OnDisable()
    {
        if (isStopping) Release();
    }

    public void Stop()
    {
        if (isStopping || !Mathf.Approximately(Time.timeScale, 1f)) return;

        StartCoroutine(StopRoutine());
    }

    IEnumerator StopRoutine()
    {
        isStopping = true;
        Time.timeScale = stopTimeScale;
        yield return new WaitForSecondsRealtime(stopSeconds);
        Release();
    }

    void Release()
    {
        if (Mathf.Approximately(Time.timeScale, stopTimeScale)) Time.timeScale = 1f;
        isStopping = false;
    }
}
