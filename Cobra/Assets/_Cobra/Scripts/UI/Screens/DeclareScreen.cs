using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

namespace Cobra.UI
{
    public class DeclareScreen : ScreenBase
    {
        [SerializeField] private TextMeshProUGUI cobraText;
        [SerializeField] private TextMeshProUGUI handTotalLabel;
        [SerializeField] private BtnRed confirmBtn;
        [SerializeField] private BtnGhost cancelBtn;
        [SerializeField] private ScreenRouter router;
        [SerializeField] private Image vignette;

        public override void OnEnter()
        {
            base.OnEnter();

            // Vignette fade in
            if (vignette != null)
            {
                vignette.color = new Color(0, 0, 0, 0);
                vignette.DOFade(0.75f, 0.4f).SetEase(Ease.OutQuint);
            }

            // COBRA text pop-in
            if (cobraText != null)
            {
                cobraText.transform.localScale = Vector3.one * 1.3f;
                cobraText.transform.DOScale(Vector3.one, 0.52f).SetEase(Ease.OutBack);
                cobraText.DOFade(1f, 0.32f);
            }

            if (handTotalLabel != null)
                handTotalLabel.text = "HAND · 8";

            // Ripple rings (would need separate GameObjects for full effect)

            if (router == null)
            {
                Debug.LogWarning("DeclareScreen: ScreenRouter not assigned!");
                return;
            }

            if (confirmBtn != null)
                confirmBtn.onClick.AddListener(() => router.Go(Route.Results));

            if (cancelBtn != null)
                cancelBtn.onClick.AddListener(() => router.Back());
        }

        public override void OnExit()
        {
            if (vignette != null)
                vignette.DOFade(0, 0.2f);

            base.OnExit();
        }
    }
}
