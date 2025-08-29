using UnityEngine;
using UnityEngine.UI;
using BOTC.Grimoire.Model;

public class BagItemUI : MonoBehaviour
{
    public Image roleIcon;
    public Toggle toggle;

    private RoleDefinition role;
    private System.Action<RoleDefinition, bool> onToggle;
    private bool suppressCallback = false;

    public void Setup(RoleDefinition def, System.Action<RoleDefinition, bool> callback)
    {
        role = def;
        onToggle = callback;

        if (roleIcon)
        {
            roleIcon.sprite = def.icon;
            roleIcon.preserveAspect = true;
        }

        if (toggle)
        {
            toggle.onValueChanged.RemoveAllListeners();
            toggle.isOn = false; // reset por defecto (todos empiezan desmarcados)
            toggle.onValueChanged.AddListener(OnToggleChanged);
        }
    }

    private void OnToggleChanged(bool value)
    {
        if (suppressCallback)
        {
            suppressCallback = false;
            return;
        }
        onToggle?.Invoke(role, value);
    }

    public RoleDefinition GetRole() => role;

    public bool IsOn() => toggle != null && toggle.isOn;

    public void SetInteractable(bool value)
    {
        if (toggle) toggle.interactable = value;
    }

    public void SetOn(bool value, bool silent = false)
    {
        if (!toggle) return;
        if (silent)
        {
            suppressCallback = true;
            toggle.isOn = value;
        }
        else
        {
            toggle.isOn = value;
        }
    }
}
