using UnityEngine;
using System;
using System.Collections.Generic;

namespace BOTC.Grimoire.Model
{
    public enum Team { Townsfolk, Outsider, Minion, Demon, Traveller, Fable }

    [CreateAssetMenu(fileName = "RoleDefinition", menuName = "BOTC/Role Definition")]
    public class RoleDefinition : ScriptableObject
    {
        [Header("Identidad")]
        public string id;                // único, ej: "exorcist"
        public string displayName;       // visible en UI
        public Team team;
        public Sprite icon;              // icono principal (token del rol)
        [TextArea(2, 6)] public string abilityText;

        [Header("Tokens de recordatorio (sprites)")]
        public List<Sprite> reminderTokens = new List<Sprite>();  // ⬅️ AHORA Sprites

        [Header("Banderas")]
        public bool oncePerGame;
        public bool hasNightAction;

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(id))
                id = Guid.NewGuid().ToString("N");
        }
    }
}
