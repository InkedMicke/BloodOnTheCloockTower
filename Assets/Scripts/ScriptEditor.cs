using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.IO;

public class ScriptEditor : MonoBehaviour
{
    public TMP_InputField nameInput;
    public RectTransform availableRolesParent;
    public RectTransform selectedRolesParent;
    public Button roleButtonPrefab;

    private List<string> selectedRoles = new List<string>();

    public void AddRole(string roleId)
    {
        if (!selectedRoles.Contains(roleId))
        {
            selectedRoles.Add(roleId);
            var btn = Instantiate(roleButtonPrefab, selectedRolesParent);
            btn.GetComponentInChildren<TMP_Text>().text = roleId;
            btn.onClick.AddListener(() => RemoveRole(roleId, btn.gameObject));
        }
    }

    private void RemoveRole(string roleId, GameObject btnObj)
    {
        selectedRoles.Remove(roleId);
        Destroy(btnObj);
    }

    public void SaveScript()
    {
        string path = Path.Combine(Application.persistentDataPath, "Presets");
        if (!Directory.Exists(path)) Directory.CreateDirectory(path);

        string fileName = string.IsNullOrEmpty(nameInput.text) ? "GuionSinNombre" : nameInput.text;
        string full = Path.Combine(path, fileName + ".json");

        var json = JsonUtility.ToJson(new ScriptData
        {
            scriptName = fileName,
            roles = selectedRoles
        }, true);

        File.WriteAllText(full, json);
        Debug.Log("Guion guardado en: " + full);
    }

    [System.Serializable]
    public class ScriptData
    {
        public string scriptName;
        public List<string> roles;
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}
