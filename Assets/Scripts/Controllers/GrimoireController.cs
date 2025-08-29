using UnityEngine;
using System.Collections.Generic;
using BOTC.Grimoire.UI;
using BOTC.Grimoire.Model;

public class GrimoireController : MonoBehaviour
{
    [Header("Prefabs & Parents")]
    public Seat seatPrefab;
    public Transform seatsParent;

    [Header("Circle Layout")]
    public float radius = 400f;
    public Vector2 center = Vector2.zero;

    [Header("Data")]
    public TokenLibrary tokenLibrary;

    [Header("Bag")]
    public BagManager bagManager;
    public GameObject bagPanel;

    [Header("Night Order")]
    public NightOrderPanel nightOrderPanel;

    private List<Seat> spawnedSeats = new List<Seat>();
    private List<RoleDefinition> bagSelected = new List<RoleDefinition>();
    private bool isFirstNight = true;

    void Start()
    {
        Debug.Log($"📜 Cargando guion {GameConfig.scriptName}");
        LoadScript(GameConfig.scriptName);
    }

    // ======================= Cargar guion
    void LoadScript(string scriptName)
    {
        var script = PresetManager.LoadScriptByName(scriptName);
        if (script == null)
        {
            Debug.LogWarning("❌ No se encontró el guion: " + scriptName);
            return;
        }

        Debug.Log($"📜 Guion cargado: {script.scriptName}");

        List<RoleDefinition> roles = new List<RoleDefinition>();
        foreach (var id in script.roles)
        {
            var def = tokenLibrary.GetRoleById(id);
            if (def != null) roles.Add(def);
            else Debug.LogWarning($"⚠️ Rol con id '{id}' no encontrado en TokenLibrary");
        }

        if (bagPanel && bagManager)
        {
            bagPanel.SetActive(true);
            var dist = GetDistribution(GameConfig.playerCount);
            bagManager.Init(dist, GameConfig.travellerCount);

            Dictionary<Team, List<RoleDefinition>> groups = new Dictionary<Team, List<RoleDefinition>>();
            foreach (var r in roles)
            {
                if (r == null) continue;
                if (r.team == Team.Traveller || r.team == Team.Fable) continue;
                if (!groups.ContainsKey(r.team)) groups[r.team] = new List<RoleDefinition>();
                groups[r.team].Add(r);
            }

            List<RoleDefinition> travellers = tokenLibrary.GetAllTravellers();
            List<RoleDefinition> fables = tokenLibrary.GetAllFables();

            bagManager.SetData(groups, travellers, fables);
        }
    }

    private RoleDistribution GetDistribution(int playerCount)
    {
        RoleDistribution dist = new RoleDistribution();
        if (playerCount == 5) { dist.townsfolk = 3; dist.outsiders = 0; dist.minions = 1; dist.demons = 1; }
        else if (playerCount == 6) { dist.townsfolk = 3; dist.outsiders = 1; dist.minions = 1; dist.demons = 1; }
        else if (playerCount == 7) { dist.townsfolk = 5; dist.outsiders = 0; dist.minions = 1; dist.demons = 1; }
        else if (playerCount == 8) { dist.townsfolk = 5; dist.outsiders = 1; dist.minions = 1; dist.demons = 1; }
        else if (playerCount == 9) { dist.townsfolk = 5; dist.outsiders = 2; dist.minions = 1; dist.demons = 1; }
        else if (playerCount == 10) { dist.townsfolk = 7; dist.outsiders = 0; dist.minions = 2; dist.demons = 1; }
        else if (playerCount == 11) { dist.townsfolk = 7; dist.outsiders = 1; dist.minions = 2; dist.demons = 1; }
        else if (playerCount == 12) { dist.townsfolk = 7; dist.outsiders = 2; dist.minions = 2; dist.demons = 1; }
        else if (playerCount == 13) { dist.townsfolk = 9; dist.outsiders = 0; dist.minions = 3; dist.demons = 1; }
        else if (playerCount == 14) { dist.townsfolk = 9; dist.outsiders = 1; dist.minions = 3; dist.demons = 1; }
        else if (playerCount >= 15) { dist.townsfolk = 9; dist.outsiders = 2; dist.minions = 3; dist.demons = 1; }
        return dist;
    }

    // ======================= Confirmar Bolsa
    public void ConfirmBag()
    {
        if (bagManager == null) return;

        bagSelected = bagManager.GetSelectedRoles();
        bagPanel.SetActive(false);

        Debug.Log($"🎲 Bolsa confirmada: {bagSelected.Count} roles seleccionados");

        int totalSeats = GameConfig.playerCount + GameConfig.travellerCount;
        SpawnSeats(totalSeats);

        var travellers = bagManager.GetSelectedTravellers();
        AssignRolesFromBag(bagSelected, travellers);

        PopulateReminderPanel();
        PopulateTravellerPanel(travellers);

        // 🔹 Inicializar panel de orden nocturno
        if (nightOrderPanel != null)
        {
            nightOrderPanel.Init(this, spawnedSeats, bagSelected, true);
            isFirstNight = false; // la próxima vez será "otras noches"
        }
    }

    // ======================= Seats
    void SpawnSeats(int count)
    {
        ClearSeats();
        for (int i = 0; i < count; i++)
        {
            float angle = (360f / count) * i;
            Vector2 pos = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad) * radius,
                                      Mathf.Sin(angle * Mathf.Deg2Rad) * radius);
            Seat seat = Instantiate(seatPrefab, seatsParent);
            seat.GetComponent<RectTransform>().anchoredPosition = pos;
            seat.Index = i;
            seat.Init(this);
            spawnedSeats.Add(seat);
        }
    }

    void ClearSeats()
    {
        foreach (var s in spawnedSeats)
        {
            if (s != null) Destroy(s.gameObject);
        }
        spawnedSeats.Clear();
    }

    // ======================= Roles desde Bolsa (simplificado)
    void AssignRolesFromBag(List<RoleDefinition> roles, List<RoleDefinition> travellers)
    {
        if (roles == null || roles.Count == 0) return;

        Shuffle(roles);
        List<Seat> shuffledSeats = new List<Seat>(spawnedSeats);
        Shuffle(shuffledSeats);

        int idx = 0;
        foreach (var seat in shuffledSeats)
        {
            if (idx < roles.Count)
            {
                seat.SetRole(roles[idx]);
                idx++;
            }
        }

        // Viajeros → al final
        foreach (var traveller in travellers)
        {
            var seat = spawnedSeats.Find(s => string.IsNullOrEmpty(s.RoleId));
            if (seat != null) seat.SetRole(traveller);
        }
    }

    // ======================= Reminder tokens
    private void PopulateReminderPanel()
    {
        var panel = FindObjectOfType<ReminderPanel>();
        if (panel == null) return;
        panel.Clear();

        foreach (var role in bagSelected)
        {
            if (role == null) continue;
            if (role.team == Team.Traveller) continue;

            if (role.reminderTokens != null && role.reminderTokens.Count > 0)
            {
                foreach (var sprite in role.reminderTokens)
                    panel.AddToken(sprite);
            }
        }
    }

    private void PopulateTravellerPanel(List<RoleDefinition> travellers)
    {
        var panel = FindObjectOfType<TravellerPanel>();
        if (panel == null) return;
        panel.Clear();

        foreach (var traveller in travellers)
        {
            if (traveller == null) continue;
            if (traveller.reminderTokens != null && traveller.reminderTokens.Count > 0)
            {
                foreach (var sprite in traveller.reminderTokens)
                    panel.AddTravellerToken(sprite);
            }
        }
    }

    // ======================= Helpers
    private void Shuffle<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rand = Random.Range(i, list.Count);
            T tmp = list[i];
            list[i] = list[rand];
            list[rand] = tmp;
        }
    }
}
