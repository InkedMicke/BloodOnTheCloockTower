using UnityEngine;
using UnityEngine.UI;

namespace BOTC.Grimoire.UI
{
    public class ContextMenu : MonoBehaviour
    {
        public static ContextMenu Instance;

        [Header("Buttons")]
        public Button killButton;
        public Button reviveButton;

        private Seat currentSeat;

        void Awake()
        {
            Instance = this;
            gameObject.SetActive(false);

            if (killButton) killButton.onClick.AddListener(OnKill);
            if (reviveButton) reviveButton.onClick.AddListener(OnRevive);
        }

        public static void ShowForSeat(Seat seat)
        {
            if (Instance == null) return;

            Instance.currentSeat = seat;
            Instance.gameObject.SetActive(true);

            // Posicionar cerca del seat
            var rt = Instance.GetComponent<RectTransform>();
            var seatRT = seat.GetComponent<RectTransform>();
            rt.position = seatRT.position + new Vector3(100, 0, 0); // a la derecha del jugador
        }

        public void Close()
        {
            gameObject.SetActive(false);
            currentSeat = null;
        }

        private void OnKill()
        {
            if (currentSeat != null) currentSeat.SetAlive(false);
            Close();
        }

        private void OnRevive()
        {
            if (currentSeat != null) currentSeat.SetAlive(true);
            Close();
        }
    }
}
