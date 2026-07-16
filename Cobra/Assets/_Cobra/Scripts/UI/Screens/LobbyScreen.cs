using UnityEngine;
using TMPro;

namespace Cobra.UI
{
    public class LobbyScreen : ScreenBase
    {
        [SerializeField] private TextMeshProUGUI modeLabel;
        [SerializeField] private TextMeshProUGUI seatCountLabel;
        [SerializeField] private Transform seatRowContainer;
        [SerializeField] private BtnGold startRoundBtn;
        [SerializeField] private TextMeshProUGUI readyCountLabel;
        [SerializeField] private ScreenRouter router;

        private int _seatsReady = 2;
        private int _totalSeats = 4;

        public override void OnEnter()
        {
            base.OnEnter();

            if (modeLabel != null)
                modeLabel.text = "Classic";

            if (seatCountLabel != null)
                seatCountLabel.text = "4 seats";

            UpdateReadyCount();

            if (router == null)
            {
                Debug.LogWarning("LobbyScreen: ScreenRouter not assigned!");
                return;
            }

            if (startRoundBtn != null)
            {
                startRoundBtn.interactable = _seatsReady >= 2;
                startRoundBtn.onClick.AddListener(() => router.Go(Route.Dealing));
            }
        }

        public void SetSeatReady(int seatIndex, bool isReady)
        {
            if (isReady)
                _seatsReady++;
            else
                _seatsReady--;

            UpdateReadyCount();

            if (startRoundBtn != null)
                startRoundBtn.interactable = _seatsReady >= 2;
        }

        private void UpdateReadyCount()
        {
            if (readyCountLabel != null)
                readyCountLabel.text = $"{_seatsReady} of {_totalSeats} seats ready";
        }
    }
}
