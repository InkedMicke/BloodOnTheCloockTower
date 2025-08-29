using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using BOTC.Grimoire.Model;

public class BagManager : MonoBehaviour
{
    [Header("UI References")]
    public RectTransform bagContentParent;
    public BagItemUI bagItemPrefab;
    public TMP_Text sectionHeaderPrefab;
    public Button confirmButton;

    [Header("Tabs")]
    public Button tabRolesButton;
    public Button tabTravellersButton;
    public Button tabFablesButton;

    [Header("Grid Settings")]
    public int columns = 4;
    public Vector2 cellSize = new Vector2(200, 200);
    public Vector2 spacing = new Vector2(20, 20);

    // Selección persistente (IDs)
    private readonly HashSet<string> selectedRoleIds = new HashSet<string>();
    private readonly HashSet<string> selectedTravellerIds = new HashSet<string>();
    private readonly HashSet<string> selectedFableIds = new HashSet<string>();

    private readonly Dictionary<string, RoleDefinition> roleIndex = new Dictionary<string, RoleDefinition>();

    private RoleDistribution expectedDistribution;
    private int travellerLimit = 0;

    private Dictionary<Team, List<RoleDefinition>> cachedGroups;
    private List<RoleDefinition> cachedTravellers;
    private List<RoleDefinition> cachedFables;

    // ===== Init =====

    public void Init(RoleDistribution distribution, int travellers)
    {
        expectedDistribution = distribution;
        travellerLimit = travellers;
        if (confirmButton) confirmButton.interactable = false;

        if (tabTravellersButton) tabTravellersButton.gameObject.SetActive(travellers > 0);
    }
    void Awake()
    {
        if (tabRolesButton) tabRolesButton.onClick.AddListener(OnTabRoles);
        if (tabTravellersButton) tabTravellersButton.onClick.AddListener(OnTabTravellers);
        if (tabFablesButton) tabFablesButton.onClick.AddListener(OnTabFables);
    }
    public void SetData(Dictionary<Team, List<RoleDefinition>> groups, List<RoleDefinition> travellers, List<RoleDefinition> fables)
    {
        cachedGroups = groups;
        cachedTravellers = travellers;
        cachedFables = fables;

        // Construir índice global por ID
        roleIndex.Clear();
        void AddToIndex(IEnumerable<RoleDefinition> defs)
        {
            foreach (var def in defs)
                if (def != null && !string.IsNullOrEmpty(def.id))
                    roleIndex[def.id] = def;
        }
        if (cachedGroups != null) foreach (var kv in cachedGroups) AddToIndex(kv.Value);
        if (cachedTravellers != null) AddToIndex(cachedTravellers);
        if (cachedFables != null) AddToIndex(cachedFables);

        OnTabRoles();
    }

    // ===== Tabs =====
    public void OnTabRoles()
    {
        ClearContent();
        BuildRolesUI();
        UpdateTabVisual("roles");
        RecomputeAndApplyState();
    }

    public void OnTabTravellers()
    {
        ClearContent();
        BuildTravellersUI();
        UpdateTabVisual("travellers");
        RecomputeAndApplyState();
    }

    public void OnTabFables()
    {
        ClearContent();
        BuildFablesUI();
        UpdateTabVisual("fables");
        RecomputeAndApplyState();
    }

    private void UpdateTabVisual(string activeTab)
    {
        if (tabRolesButton) tabRolesButton.interactable = (activeTab != "roles");
        if (tabTravellersButton) tabTravellersButton.interactable = (activeTab != "travellers");
        if (tabFablesButton) tabFablesButton.interactable = (activeTab != "fables");
    }

    private void ClearContent()
    {
        foreach (Transform c in bagContentParent) Destroy(c.gameObject);
    }

    // ===== Builders =====
    private RectTransform BuildGrid(string name)
    {
        GameObject gridObj = new GameObject(name, typeof(RectTransform));
        gridObj.transform.SetParent(bagContentParent, false);

        var grid = gridObj.AddComponent<GridLayoutGroup>();
        grid.cellSize = cellSize;
        grid.spacing = spacing;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = columns;
        grid.childAlignment = TextAnchor.UpperCenter;

        var fitter = gridObj.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        return gridObj.GetComponent<RectTransform>();
    }

    private void BuildRolesUI()
    {
        if (cachedGroups == null) return;

        Team[] order = { Team.Townsfolk, Team.Outsider, Team.Minion, Team.Demon };

        foreach (var team in order)
        {
            if (!cachedGroups.TryGetValue(team, out var list) || list == null || list.Count == 0) continue;

            var header = Instantiate(sectionHeaderPrefab, bagContentParent);
            header.text = team.ToString();

            var grid = BuildGrid("Grid_" + team);

            foreach (var role in list)
            {
                var ui = Instantiate(bagItemPrefab, grid);

                ui.Setup(role, (def, isOn) =>
                {
                    if (isOn) selectedRoleIds.Add(def.id);
                    else selectedRoleIds.Remove(def.id);

                    RecomputeAndApplyState();
                });

                if (selectedRoleIds.Contains(role.id))
                    ui.SetOn(true, silent: true);
            }
        }
    }

    private void BuildTravellersUI()
    {
        if (cachedTravellers == null) return;

        var header = Instantiate(sectionHeaderPrefab, bagContentParent);
        header.text = "Viajeros";

        var grid = BuildGrid("Grid_Travellers");

        foreach (var role in cachedTravellers)
        {
            var ui = Instantiate(bagItemPrefab, grid);

            ui.Setup(role, (def, isOn) =>
            {
                if (isOn) selectedTravellerIds.Add(def.id);
                else selectedTravellerIds.Remove(def.id);

                RecomputeAndApplyState();
            });

            if (selectedTravellerIds.Contains(role.id))
                ui.SetOn(true, silent: true);
        }
    }

    private void BuildFablesUI()
    {
        if (cachedFables == null) return;

        var header = Instantiate(sectionHeaderPrefab, bagContentParent);
        header.text = "Fábulas";

        var grid = BuildGrid("Grid_Fables");

        foreach (var role in cachedFables)
        {
            var ui = Instantiate(bagItemPrefab, grid);

            ui.Setup(role, (def, isOn) =>
            {
                if (isOn) selectedFableIds.Add(def.id);
                else selectedFableIds.Remove(def.id);

                RecomputeAndApplyState();
            });

            if (selectedFableIds.Contains(role.id))
                ui.SetOn(true, silent: true);
        }
    }

    // ===== Conteo =====
    private void CountSelected(out int t, out int o, out int m, out int d)
    {
        t = o = m = d = 0;
        foreach (var id in selectedRoleIds)
        {
            if (!roleIndex.TryGetValue(id, out var def) || def == null) continue;
            switch (def.team)
            {
                case Team.Townsfolk: t++; break;
                case Team.Outsider: o++; break;
                case Team.Minion: m++; break;
                case Team.Demon: d++; break;
            }
        }
    }

    // ===== Validación =====
    private void RecomputeAndApplyState()
    {
        CountSelected(out int t, out int o, out int m, out int d);
        var dist = expectedDistribution;

        // Barón modifica
        if (selectedRoleIds.Contains("baron"))
        {
            dist.townsfolk = Mathf.Max(0, dist.townsfolk - 2);
            dist.outsiders += 2;
        }

        // Centinela
        bool sentinelActive = selectedFableIds.Contains("fabsentinel");
        int oMin = Mathf.Max(0, dist.outsiders - (sentinelActive ? 1 : 0));
        int oMax = dist.outsiders + (sentinelActive ? 1 : 0);

        bool outsiderOk = (o >= oMin && o <= oMax);
        bool okRoles = (t == dist.townsfolk && outsiderOk && m == dist.minions && d == dist.demons);
        bool okTravs = (selectedTravellerIds.Count == travellerLimit);

        Debug.Log($"[BagManager] Counts T:{t}/{dist.townsfolk}, O:{o}/{oMax}, M:{m}/{dist.minions}, D:{d}/{dist.demons}, Trav:{selectedTravellerIds.Count}/{travellerLimit}");

        foreach (var ui in bagContentParent.GetComponentsInChildren<BagItemUI>())
        {
            var def = ui.GetRole();
            if (def == null) continue;

            bool canSelect = true; // por defecto

            switch (def.team)
            {
                case Team.Townsfolk:
                    canSelect = (t < dist.townsfolk) || ui.IsOn();
                    break;
                case Team.Outsider:
                    canSelect = (o < oMax) || ui.IsOn();
                    break;
                case Team.Minion:
                    canSelect = (m < dist.minions) || ui.IsOn();
                    break;
                case Team.Demon:
                    canSelect = (d < dist.demons) || ui.IsOn();
                    break;
                case Team.Traveller:
                    canSelect = (selectedTravellerIds.Count < travellerLimit) || ui.IsOn();
                    break;
                case Team.Fable:
                    canSelect = true;
                    break;
                default:
                    Debug.LogWarning($"[BagManager] Role {def.displayName} tiene un Team desconocido: {def.team}");
                    canSelect = true;
                    break;
            }

            ui.SetInteractable(canSelect);
        }

        if (confirmButton) confirmButton.interactable = okRoles && okTravs;
    }

    // ===== Getters =====
    public List<RoleDefinition> GetSelectedRoles()
    {
        var list = new List<RoleDefinition>();
        foreach (var id in selectedRoleIds)
            if (roleIndex.TryGetValue(id, out var def) && def != null)
                list.Add(def);
        return list;
    }

    public List<RoleDefinition> GetSelectedTravellers()
    {
        var list = new List<RoleDefinition>();
        foreach (var id in selectedTravellerIds)
            if (roleIndex.TryGetValue(id, out var def) && def != null)
                list.Add(def);
        return list;
    }

    public List<RoleDefinition> GetSelectedFables()
    {
        var list = new List<RoleDefinition>();
        foreach (var id in selectedFableIds)
            if (roleIndex.TryGetValue(id, out var def) && def != null)
                list.Add(def);
        return list;
    }
}
