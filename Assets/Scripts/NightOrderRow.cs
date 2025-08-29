using UnityEngine;
using UnityEngine.UI;
using TMPro;
using BOTC.Grimoire.Model;
using BOTC.Grimoire.UI;

public class NightOrderRow : MonoBehaviour
{
    [Header("UI")]
    public Image icon;
    public TMP_Text label;
    public GameObject deadX;

    private Seat boundSeat;
    private RoleDefinition boundRole;

    public void Bind(Seat seat, RoleDefinition role)
    {
        boundSeat = seat;
        boundRole = role;

        if (icon) icon.sprite = role.icon;
        if (label) label.text = role.displayName;

        UpdateState();
    }

    public void UpdateState()
    {
        // Si no hay Seat (ej: DemonInfo), nunca está muerto
        if (boundSeat == null)
        {
            if (deadX) deadX.SetActive(false);
            return;
        }

        if (deadX) deadX.SetActive(!boundSeat.IsAlive);
    }

    public Seat GetSeat() => boundSeat;
    public RoleDefinition GetRole() => boundRole;
}
