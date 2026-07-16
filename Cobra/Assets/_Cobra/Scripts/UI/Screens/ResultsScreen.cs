using UnityEngine;
using TMPro;
using DG.Tweening;

namespace Cobra.UI
{
    public class ResultsScreen : ScreenBase
    {
        [SerializeField] private TextMeshProUGUI roundLabel;
        [SerializeField] private TextMeshProUGUI outcomeLabel;
        [SerializeField] private Transform playerRowContainer;
        [SerializeField] private BtnGold nextRoundBtn;
        [SerializeField] private BtnGhost leaveTableBtn;
        [SerializeField] private ScreenRouter router;

        public override void OnEnter()
        {
            base.OnEnter();

            if (roundLabel != null)
                roundLabel.text = "Round 3";

            if (outcomeLabel != null)
                outcomeLabel.text = "You called COBRA — you won.";

            if (router == null)
            {
                Debug.LogWarning("ResultsScreen: ScreenRouter not assigned!");
                return;
            }

            if (nextRoundBtn != null)
                nextRoundBtn.onClick.AddListener(() => router.Go(Route.Game));

            if (leaveTableBtn != null)
                leaveTableBtn.onClick.AddListener(() => router.Go(Route.Home));

            // Animate rows staggered
            if (playerRowContainer != null)
            {
                int rowIndex = 0;
                foreach (Transform row in playerRowContainer)
                {
                    CanvasGroup cg = row.GetComponent<CanvasGroup>();
                    if (cg != null)
                    {
                        cg.alpha = 0;
                        float staggerDelay = rowIndex * 0.06f; // 60ms stagger
                        cg.DOFade(1f, 0.28f)
                            .SetEase(Ease.OutQuint)
                            .SetDelay(staggerDelay);
                        rowIndex++;
                    }
                }
            }
        }
    }
}
