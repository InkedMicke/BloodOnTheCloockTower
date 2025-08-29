using System.Collections.Generic;
using UnityEngine;
using System.IO;

public static class PresetManager
{

    public static List<ScriptDefinition> LoadAllScripts()
    {
        List<ScriptDefinition> scripts = new List<ScriptDefinition>();

        // 1) Guiones internos en Resources/Presets
        TextAsset[] internalScripts = Resources.LoadAll<TextAsset>("Presets");
        foreach (var txt in internalScripts)
        {
            ScriptDefinition def = JsonUtility.FromJson<ScriptDefinition>(txt.text);
            scripts.Add(def);
        }

        // 2) Guiones de usuario en persistentDataPath/Presets
        string userPath = Path.Combine(Application.persistentDataPath, "Presets");
        if (Directory.Exists(userPath))
        {
            foreach (var file in Directory.GetFiles(userPath, "*.json"))
            {
                string json = File.ReadAllText(file);
                ScriptDefinition def = JsonUtility.FromJson<ScriptDefinition>(json);
                scripts.Add(def);
            }
        }

        return scripts;
    }

    public static ScriptDefinition LoadScriptByName(string name)
    {
        var all = LoadAllScripts();
        return all.Find(s => s.scriptName == name);
    }
}
