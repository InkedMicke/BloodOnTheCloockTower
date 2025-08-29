using UnityEngine;
using System.Collections.Generic;
using BOTC.Grimoire.Model;

[CreateAssetMenu(fileName = "TokenLibrary", menuName = "BOTC/Token Library")]
public class TokenLibrary : ScriptableObject
{
    [Header("Roles principales")]
    public List<RoleDefinition> allRoles = new List<RoleDefinition>();

    [Header("Viajeros")]
    public List<RoleDefinition> allTravellers = new List<RoleDefinition>();

    [Header("Fábulas")]
    public List<RoleDefinition> allFables = new List<RoleDefinition>();

    private Dictionary<string, RoleDefinition> index;

    // Inicializar índice rápido por ID
    private void OnEnable()
    {
        BuildIndex();
    }

    private void BuildIndex()
    {
        index = new Dictionary<string, RoleDefinition>();

        void AddToIndex(List<RoleDefinition> list)
        {
            if (list == null) return;
            foreach (var def in list)
            {
                if (def != null && !string.IsNullOrEmpty(def.id))
                {
                    if (!index.ContainsKey(def.id))
                        index[def.id] = def;
                }
            }
        }

        AddToIndex(allRoles);
        AddToIndex(allTravellers);
        AddToIndex(allFables);
    }

    public RoleDefinition GetRoleById(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        if (index == null) BuildIndex();

        if (index.TryGetValue(id, out var def))
            return def;

        Debug.LogWarning($"⚠️ TokenLibrary: rol '{id}' no encontrado");
        return null;
    }

    public List<RoleDefinition> GetAllTravellers()
    {
        return new List<RoleDefinition>(allTravellers);
    }

    public List<RoleDefinition> GetAllFables()
    {
        return new List<RoleDefinition>(allFables);
    }

    public List<RoleDefinition> GetAllRoles()
    {
        return new List<RoleDefinition>(allRoles);
    }
}
