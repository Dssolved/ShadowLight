using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    [SerializeField] string key;

    TMP_Text label;

    void Awake()
    {
        label = GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        Language.Changed += Apply;
        Apply();
    }

    void OnDisable()
    {
        Language.Changed -= Apply;
    }

    void Apply()
    {
        label.text = Language.Get(key);
    }
}
