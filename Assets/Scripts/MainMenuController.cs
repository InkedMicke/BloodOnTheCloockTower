using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("UI References")]
    public Slider playerSlider;
    public TMP_Text playerLabel;
    public Slider travellerSlider;
    public TMP_Text travellerLabel;

    [Header("Scripts List")]
    public RectTransform scriptContentParent; // Content del ScrollView
    public Button scriptItemPrefab;           // Prefab de ScriptItemButton

    private string selectedScript;

    void Start()
    {
        // Inicializar sliders
        playerSlider.onValueChanged.AddListener(UpdatePlayers);
        travellerSlider.onValueChanged.AddListener(UpdateTravellers);

        UpdatePlayers(playerSlider.value);
        UpdateTravellers(travellerSlider.value);

        LoadScripts();
    }

    public void UpdatePlayers(float val)
    {
        GameConfig.playerCount = (int)val;
        playerLabel.text = $"{val} jugadores";
    }

    public void UpdateTravellers(float val)
    {
        GameConfig.travellerCount = (int)val;
        travellerLabel.text = $"{val} viajeros";
    }

    void LoadScripts()
    {
        var scripts = PresetManager.LoadAllScripts();
        foreach (var s in scripts)
        {
            var btn = Instantiate(scriptItemPrefab, scriptContentParent);
            btn.GetComponentInChildren<TMP_Text>().text = s.scriptName;
            btn.onClick.AddListener(() => SelectScript(s.scriptName));
        }
    }

    void SelectScript(string script)
    {
        selectedScript = script;
        GameConfig.scriptName = script;
        Debug.Log("Guion seleccionado: " + script);
    }

    public void StartGame()
    {
        if (string.IsNullOrEmpty(selectedScript))
        {
            Debug.LogWarning("No hay guion seleccionado");
            return;
        }

        Debug.Log($"Iniciando partida con {GameConfig.playerCount} jugadores, {GameConfig.travellerCount} viajeros, guion: {GameConfig.scriptName}");
        SceneManager.LoadScene("GrimoireScene");
    }
}
