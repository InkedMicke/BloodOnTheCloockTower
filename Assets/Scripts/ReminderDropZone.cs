using UnityEngine;
using UnityEngine.EventSystems;

namespace BOTC.Grimoire.UI
{
    public class ReminderDropZone : MonoBehaviour, IDropHandler
    {
        public Seat seat;

        public void OnDrop(PointerEventData eventData)
        {
            var token = eventData.pointerDrag?.GetComponent<DraggableToken>();
            if (token != null && seat != null)
            {
                // Reparentar el token al reminderParent del Seat
                token.transform.SetParent(seat.reminderParent, false);
            }
        }
    }
}