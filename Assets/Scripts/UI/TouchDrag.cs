
using UnityEngine;
using UnityEngine.EventSystems;

namespace BOTC.Grimoire.UI
{
    public class TouchDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private RectTransform rect;
        private Canvas canvas;
        private Vector2 startPos;

        void Awake(){ rect = GetComponent<RectTransform>(); canvas = GetComponentInParent<Canvas>(); }

        public void OnBeginDrag(PointerEventData e){ startPos = rect.anchoredPosition; }
        public void OnDrag(PointerEventData e){ rect.anchoredPosition += e.delta / canvas.scaleFactor; }
        public void OnEndDrag(PointerEventData e){}
    }
}
