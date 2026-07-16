using UnityEngine;
using TMPro;

namespace Cobra.UI
{
    public class TournamentScreen : ScreenBase
    {
        [SerializeField] private TextMeshProUGUI titleLabel;
        [SerializeField] private ScreenRouter router;

        public override void OnEnter()
        {
            base.OnEnter();

            if (titleLabel != null)
                titleLabel.text = "Tournament";
        }
    }
}
