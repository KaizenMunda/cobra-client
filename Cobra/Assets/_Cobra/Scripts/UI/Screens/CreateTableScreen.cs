using UnityEngine;
using TMPro;

namespace Cobra.UI
{
    public class CreateTableScreen : ScreenBase
    {
        [SerializeField] private TextMeshProUGUI titleLabel;
        [SerializeField] private TextMeshProUGUI modeLabel;
        [SerializeField] private TextMeshProUGUI stakesLabel;
        [SerializeField] private TextMeshProUGUI playerCountLabel;
        [SerializeField] private BtnGold createBtn;
        [SerializeField] private BtnGhost backBtn;
        [SerializeField] private ScreenRouter router;

        private string _selectedMode = "Classic";
        private string _selectedStakes = "Low";
        private int _selectedPlayerCount = 4;

        public override void OnEnter()
        {
            base.OnEnter();

            if (titleLabel != null)
                titleLabel.text = "Create Table";

            if (modeLabel != null)
                modeLabel.text = $"Mode: {_selectedMode}";

            if (stakesLabel != null)
                stakesLabel.text = $"Stakes: {_selectedStakes}";

            if (playerCountLabel != null)
                playerCountLabel.text = $"Players: {_selectedPlayerCount}";

            if (router == null)
            {
                Debug.LogWarning("CreateTableScreen: ScreenRouter not assigned!");
                return;
            }

            if (createBtn != null)
                createBtn.onClick.AddListener(() => router.Go(Route.Lobby));

            if (backBtn != null)
                backBtn.onClick.AddListener(() => router.Back());
        }

        public void SetMode(string mode)
        {
            _selectedMode = mode;
            if (modeLabel != null)
                modeLabel.text = $"Mode: {_selectedMode}";
        }

        public void SetStakes(string stakes)
        {
            _selectedStakes = stakes;
            if (stakesLabel != null)
                stakesLabel.text = $"Stakes: {_selectedStakes}";
        }

        public void SetPlayerCount(int count)
        {
            _selectedPlayerCount = count;
            if (playerCountLabel != null)
                playerCountLabel.text = $"Players: {_selectedPlayerCount}";
        }
    }
}
