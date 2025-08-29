using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using BOTC.Grimoire.UI;     // Seat
using BOTC.Grimoire.Model; // RoleDefinition

namespace BOTC.Grimoire.UI
{
    public class RolePicker : MonoBehaviour
    {
        [Header("Refs")]
        public TokenLibrary tokenLibrary;
        public Seat currentSeat;

        public TMP_InputField searchInput;
        public RectTransform content;   // ScrollView/Viewport/Content
        public Button roleItemPrefab;   // Prefab con TMP_Text "Name" e Image "Icon"
        public Button closeBtn;

        private readonly List<Button> spawned = new List<Button>();

        void Awake()
        {
            gameObject.SetActive(false);
            if (searchInput) searchInput.onValueChanged.AddListener(Filter);
            if (closeBtn) closeBtn.onClick.AddListener(Hide);
        }

        public void Show(Seat seat)
        {
            currentSeat = seat;
            Populate("");
            gameObject.SetActive(true);
            if (searchInput) { searchInput.text = ""; searchInput.ActivateInputField(); }
        }

        public void Hide()
        {
            Clear();
            gameObject.SetActive(false);
            currentSeat = null;
        }

        private void Clear()
        {
            foreach (var b in spawned) if (b) Destroy(b.gameObject);
            spawned.Clear();
        }

        private void Populate(string filter)
        {
            Clear();
            if (tokenLibrary == null) return;

            string f = string.IsNullOrEmpty(filter) ? "" : filter.ToLowerInvariant();

            // ⬇️ Corregido: usamos GetAllRoles()
            foreach (var r in tokenLibrary.GetAllRoles())
            {
                if (r == null) continue;
                if (!string.IsNullOrEmpty(f))
                {
                    if (!r.displayName.ToLowerInvariant().Contains(f) &&
                        !r.id.ToLowerInvariant().Contains(f))
                        continue;
                }

                var btn = Instantiate(roleItemPrefab, content);
                // Buscar hijos por nombre:
                var nameText = btn.transform.Find("Name")?.GetComponent<TMP_Text>();
                var iconImg = btn.transform.Find("Icon")?.GetComponent<Image>();

                if (nameText) nameText.text = r.displayName;
                if (iconImg) iconImg.sprite = r.icon;

                btn.onClick.AddListener(() =>
                {
                    if (currentSeat) currentSeat.SetRole(r);
                    Hide();
                });

                spawned.Add(btn);
            }
        }

        private void Filter(string txt) => Populate(txt);
    }
}
