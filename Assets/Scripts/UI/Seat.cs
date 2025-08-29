using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using BOTC.Grimoire.Model;

namespace BOTC.Grimoire.UI
{
    public class Seat : MonoBehaviour, IPointerClickHandler
    {
        public int Index { get; set; }
        public string PlayerName => playerName.text;
        public string RoleId => roleId;
        public bool IsAlive => alive;
        public bool IsDrunk => drunk;
        public bool IsPoisoned => poisoned;

        [Header("UI")]
        public TMP_InputField playerName;
        public Image roleIcon;
        public TMP_Text roleLabel;
        public GameObject roleHiddenMask;
        public GameObject deadX;
        public Transform reminderParent;
        public GameObject reminderPrefab; // Prefab con Image + DraggableToken

        private string roleId;
        private bool showRole = true;
        private bool alive = true, drunk = false, poisoned = false;

        public void Init(GrimoireController gc)
        {
            Clear();
        }

        public void Clear()
        {
            playerName.text = "";
            SetRole(null);
            SetAlive(true);
            SetPoisoned(false);
            foreach (Transform c in reminderParent) Destroy(c.gameObject);
        }

        // ===== Role =====
        public void SetRoleVisible(bool visible)
        {
            showRole = visible;
            ApplyRoleVisibility();
        }

        private void ApplyRoleVisibility()
        {
            if (roleHiddenMask) roleHiddenMask.SetActive(!showRole);
        }

        public void SetPlayerName(string name)
        {
            playerName.text = name;
        }

        public void SetRole(RoleDefinition def)
        {
            if (def != null && def.id == "apprentice")
            {
                Debug.LogWarning($"[Seat {Index}] Ignorado SetRole(apprentice). Debe ser reemplazado por un Townsfolk.");
                return;
            }

            roleId = def ? def.id : null;
            roleIcon.sprite = def ? def.icon : null;
            roleLabel.text = def ? def.displayName : "—";
            ApplyRoleVisibility();
        }

        // ===== Estados =====
        public void SetAlive(bool value)
        {
            alive = value;
            if (deadX) deadX.SetActive(!value);
        }

        public void SetPoisoned(bool value)
        {
            poisoned = value;
        }

        public void ForceDrunk()
        {
            drunk = true;
            if (reminderParent && reminderPrefab)
            {
                foreach (Transform c in reminderParent) Destroy(c.gameObject);
                var go = Instantiate(reminderPrefab, reminderParent);
                var img = go.GetComponentInChildren<Image>();
                if (img) img.sprite = roleIcon.sprite; // mismo icono, pero marcado
            }
        }

        // ===== Reminder Tokens =====
        public void SetReminderTokens(List<Sprite> tokens)
        {
            foreach (Transform c in reminderParent) Destroy(c.gameObject);
            if (tokens == null) return;

            foreach (var sprite in tokens)
            {
                AddReminderToken(sprite);
            }
        }

        public void AddReminderToken(Sprite sprite)
        {
            if (reminderParent == null || reminderPrefab == null || sprite == null) return;

            var go = Instantiate(reminderPrefab, reminderParent);
            var img = go.GetComponentInChildren<Image>();
            if (img) img.sprite = sprite;
        }

        // Especial Borracho
        public void SetAsDrunk(RoleDefinition drunkDef)
        {
            drunk = true;
            foreach (Transform c in reminderParent) Destroy(c.gameObject);

            if (drunkDef != null)
            {
                Sprite sprite = (drunkDef.reminderTokens != null && drunkDef.reminderTokens.Count > 0)
                    ? drunkDef.reminderTokens[0]
                    : drunkDef.icon;

                if (sprite != null)
                {
                    var go = Instantiate(reminderPrefab, reminderParent);
                    var img = go.GetComponentInChildren<Image>();
                    if (img) img.sprite = sprite;
                }
            }
        }

        // ===== Click (context menu) =====
        public void OnPointerClick(PointerEventData e)
        {
            if (e.button == PointerEventData.InputButton.Left)
            {
                ContextMenu.ShowForSeat(this);
            }
        }
    }
}
