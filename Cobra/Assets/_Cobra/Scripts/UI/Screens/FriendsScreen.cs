using UnityEngine;
using TMPro;

namespace Cobra.UI
{
    public class FriendsScreen : ScreenBase
    {
        [SerializeField] private TextMeshProUGUI titleLabel;
        [SerializeField] private ScreenRouter router;

        public override void OnEnter()
        {
            base.OnEnter();

            if (titleLabel != null)
                titleLabel.text = "Friends";
        }
    }
}
