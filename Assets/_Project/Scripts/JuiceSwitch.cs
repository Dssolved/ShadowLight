using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class JuiceSwitch : MonoBehaviour
{
    public static bool On = true;

    [SerializeField] Volume postVolume;
    [SerializeField] GameObject toggleButton;
    [SerializeField] TMP_Text label;
    [SerializeField] string onText = "FX ON";
    [SerializeField] string offText = "FX OFF";

    void Start()
    {
        toggleButton.SetActive(Debug.isDebugBuild);
        Apply();
    }

    public void Toggle()
    {
        On = !On;
        Apply();
    }

    void Apply()
    {
        postVolume.enabled = On;
        label.text = On ? onText : offText;
    }
}
