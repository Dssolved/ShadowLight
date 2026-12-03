using System;
using UnityEngine;

public enum GameLanguage { English, Russian, Kazakh }

public static class Language
{
    const string TableName = "TextTable";

    static TextTable table;

    public static event Action Changed;

    public static GameLanguage Current => SaveSystem.Data.language;

    public static string Get(string key)
    {
        if (table == null) table = Resources.Load<TextTable>(TableName);
        return table.Get(key, Current);
    }

    public static void Set(GameLanguage language)
    {
        SaveSystem.Data.language = language;
        SaveSystem.Save();
        Changed?.Invoke();
    }

    public static void Next()
    {
        int count = Enum.GetValues(typeof(GameLanguage)).Length;
        Set((GameLanguage)(((int)Current + 1) % count));
    }
}
