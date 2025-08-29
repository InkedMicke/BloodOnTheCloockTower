using System.Collections.Generic;
using UnityEngine;
using BOTC.Grimoire.Model;
using BOTC.Grimoire.UI;

public class NightOrderPanel : MonoBehaviour
{
    [Header("UI")]
    public RectTransform contentParent; // Donde se instancian las filas
    public GameObject rowPrefab;        // Prefab con NightOrderRow

    private List<NightOrderRow> activeRows = new List<NightOrderRow>();
    private GrimoireController grimoire;

    public void Init(GrimoireController gc, List<Seat> seats, List<RoleDefinition> inPlay, bool firstNight)
    {
        grimoire = gc;

        Debug.Log($"🟦 [NightOrderPanel] Init → PrimeraNoche={firstNight}, Seats={seats.Count}, RolesEnJuego={inPlay.Count}");

        foreach (Transform c in contentParent) Destroy(c.gameObject);
        activeRows.Clear();

        var config = Resources.Load<NightOrderConfig>("NightOrders/Global");
        if (config == null)
        {
            Debug.LogError("❌ [NightOrderPanel] No se encontró NightOrderConfig en Resources/NightOrders/Global.asset");
            return;
        }

        var list = firstNight ? config.firstNightAll : config.otherNightsAll;

        foreach (var role in list)
        {
            if (role == null) continue;

            // 🔹 Casos especiales (no tienen Seat)
            if (role.id == "demoninfo" || role.id == "minioninfo")
            {
                var rowObj = Instantiate(rowPrefab, contentParent);
                var row = rowObj.GetComponent<NightOrderRow>();
                row.Bind(null, role); // seat = null
                activeRows.Add(row);
                continue;
            }

            // 🔹 Si el rol no está en juego, lo saltamos
            if (!inPlay.Contains(role)) continue;

            // 🔹 Buscar Seat con ese rol
            var seat = seats.Find(s => s.RoleId == role.id);
            if (seat == null)
            {
                Debug.Log($"⚠️ [NightOrderPanel] No hay Seat para {role.displayName}");
                continue;
            }

            var rowObj2 = Instantiate(rowPrefab, contentParent);
            var row2 = rowObj2.GetComponent<NightOrderRow>();
            row2.Bind(seat, role);

            activeRows.Add(row2);
        }

        Debug.Log($"🟩 [NightOrderPanel] Generadas {activeRows.Count} filas");
    }

    public void Refresh()
    {
        foreach (var row in activeRows)
            row.UpdateState();
    }
}
