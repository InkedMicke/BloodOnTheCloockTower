using System.Collections.Generic;
using UnityEngine;
using System.IO;
using BOTC.Grimoire.Model;

public class SaveLoadManager : MonoBehaviour
{
    private static string SavePath => Path.Combine(Application.persistentDataPath, "grimorio_save.json");

    [System.Serializable]
    public class SaveData
    {
        public List<string> selectedRoles = new List<string>();
        public List<string> selectedTravellers = new List<string>();
        public List<string> selectedFables = new List<string>();
        public string fakeDrunkId;
    }

    // ==== GUARDAR ====
    public static void Save(BagManager bagManager, RoleDefinition fakeDrunkRole)
    {
        if (bagManager == null) return;

        SaveData data = new SaveData
        {
            selectedRoles = new List<string>(),
            selectedTravellers = new List<string>(),
            selectedFables = new List<string>(),
            fakeDrunkId = fakeDrunkRole != null ? fakeDrunkRole.id : null
        };

        foreach (var r in bagManager.GetSelectedRoles()) data.selectedRoles.Add(r.id);
        foreach (var t in bagManager.GetSelectedTravellers()) data.selectedTravellers.Add(t.id);
        foreach (var f in bagManager.GetSelectedFables()) data.selectedFables.Add(f.id);

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);
        Debug.Log("💾 Grimorio guardado en " + SavePath);
    }

    // ==== CARGAR ====
    public static SaveData Load()
    {
        if (!File.Exists(SavePath))
        {
            Debug.LogWarning("⚠️ No hay partida guardada.");
            return null;
        }

        string json = File.ReadAllText(SavePath);
        SaveData data = JsonUtility.FromJson<SaveData>(json);
        Debug.Log("📂 Grimorio cargado desde " + SavePath);
        return data;
    }
}
