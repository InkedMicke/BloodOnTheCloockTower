using System.Collections.Generic;
using UnityEngine;
using BOTC.Grimoire.Model;

[CreateAssetMenu(fileName = "NightOrderConfig", menuName = "BOTC/Night Order Config")]
public class NightOrderConfig : ScriptableObject
{
    [Header("Orden global (primera noche)")]
    public List<RoleDefinition> firstNightAll;

    [Header("Orden global (noches siguientes)")]
    public List<RoleDefinition> otherNightsAll;

    /// <summary>
    /// Filtra solo los roles que están en juego (ej: bolsa confirmada).
    /// </summary>
    public List<RoleDefinition> GetFirstNightForScript(List<RoleDefinition> inPlay)
    {
        var ids = new HashSet<string>(inPlay.ConvertAll(r => r.id));
        return firstNightAll.FindAll(r => r != null && ids.Contains(r.id));
    }

    public List<RoleDefinition> GetOtherNightsForScript(List<RoleDefinition> inPlay)
    {
        var ids = new HashSet<string>(inPlay.ConvertAll(r => r.id));
        return otherNightsAll.FindAll(r => r != null && ids.Contains(r.id));
    }
}
