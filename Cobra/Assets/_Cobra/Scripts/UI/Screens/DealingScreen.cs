using UnityEngine;
using TMPro;
using DG.Tweening;
using Cobra.Gameplay;

namespace Cobra.UI
{
    public class DealingScreen : ScreenBase
    {
        [SerializeField] private TextMeshProUGUI dealingLabel;
        [SerializeField] private Transform cardContainer;
        [SerializeField] private ScreenRouter router;
        [SerializeField] private DealingController dealingController;

        public override void OnEnter()
        {
            base.OnEnter();

            // Show dealing label
            if (dealingLabel != null)
            {
                dealingLabel.text = "Dealing cards...";
                dealingLabel.alpha = 0;
                dealingLabel.DOFade(1f, MotionTokens.DURATION_MD)
                    .SetEase(MotionTokens.EASE_UI);
            }

            // Start the card dealing animation sequence
            if (dealingController != null)
            {
                dealingController.StartDealingSequence();
            }
            else
            {
                // Fallback: if no controller, auto-advance after duration
                Invoke(nameof(AutoAdvanceToGame), MotionTokens.DEALING_TOTAL_DURATION);
            }
        }

        public override void OnExit()
        {
            CancelInvoke(nameof(AutoAdvanceToGame));
            base.OnExit();
        }

        /// <summary>
        /// Fallback auto-advance to game screen
        /// </summary>
        private void AutoAdvanceToGame()
        {
            if (router != null)
                router.Go(Route.Game);
            else
                Debug.LogWarning("DealingScreen: ScreenRouter not assigned!");
        }
    }
}
