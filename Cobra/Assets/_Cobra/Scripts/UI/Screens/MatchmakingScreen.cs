using UnityEngine;
using TMPro;

namespace Cobra.UI
{
    public class MatchmakingScreen : ScreenBase
    {
        [SerializeField] private TextMeshProUGUI statusLabel;
        [SerializeField] private BtnGhost cancelBtn;
        [SerializeField] private ScreenRouter router;

        private float _searchTimer = 0f;

        public override void OnEnter()
        {
            base.OnEnter();

            _searchTimer = 0f;

            if (statusLabel != null)
                statusLabel.text = "Searching for players...";

            if (router == null)
            {
                Debug.LogWarning("MatchmakingScreen: ScreenRouter not assigned!");
                return;
            }

            if (cancelBtn != null)
                cancelBtn.onClick.AddListener(() => router.Back());

            InvokeRepeating(nameof(UpdateSearchStatus), 1f, 1f);
        }

        public override void OnExit()
        {
            CancelInvoke(nameof(UpdateSearchStatus));
            base.OnExit();
        }

        private void UpdateSearchStatus()
        {
            _searchTimer += 1f;
            if (statusLabel != null)
            {
                int dots = (int)_searchTimer % 4;
                string dotsStr = new string('.', dots);
                statusLabel.text = $"Searching for players{dotsStr}";
            }
        }
    }
}
