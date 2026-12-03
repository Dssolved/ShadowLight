using System;
using UnityEngine;

[Serializable]
public class TextEntry
{
    public string key;
    public string english;
    public string russian;
    public string kazakh;
}

[CreateAssetMenu(fileName = "TextTable", menuName = "ShadowLight/Text table")]
public class TextTable : ScriptableObject
{
    public TextEntry[] entries;

    public string Get(string key, GameLanguage language)
    {
        foreach (TextEntry entry in entries)
        {
            if (entry.key != key) continue;
            if (language == GameLanguage.Russian) return entry.russian;
            if (language == GameLanguage.Kazakh) return entry.kazakh;
            return entry.english;
        }

        return key;
    }
}
