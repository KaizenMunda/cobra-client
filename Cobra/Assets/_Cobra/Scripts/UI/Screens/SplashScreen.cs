using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

namespace Cobra.UI
{
    public class SplashScreen : ScreenBase
    {
        [SerializeField] private TextMeshProUGUI wordmark;
        [SerializeField] private Image cobraLogo;
        [SerializeField] private TextMeshProUGUI tagline;
        [SerializeField] private BtnGold enterButton;
        [SerializeField] private ScreenRouter router;

        public override void OnEnter()
        {
            base.OnEnter();

            if (wordmark != null)
                AnimateWordmark();

            if (cobraLogo != null)
                AnimateLogo();

            if (tagline != null)
                AnimateTagline();

            if (enterButton != null)
                AnimateButton();

        }

        public override void OnExit()
        {
            base.OnExit();
            // Tweens will complete naturally as screen transitions
        }

        private void AnimateWordmark()
        {
            if (wordmark != null)
            {
                wordmark.alpha = 0f;
                wordmark.DOFade(1f, 0.32f).SetEase(Ease.OutQuint);
            }
        }

        private void AnimateLogo()
        {
            if (cobraLogo != null)
            {
                cobraLogo.transform.localScale = Vector3.one;
                cobraLogo.DOFade(0.95f, 0.95f)
                    .SetLoops(-1, LoopType.Yoyo)
                    .SetEase(Ease.InOutSine);

                cobraLogo.transform.DOScale(Vector3.one * 1.015f, 2.6f)
                    .SetLoops(-1, LoopType.Yoyo)
                    .SetEase(Ease.InOutSine);
            }
        }

        private void AnimateTagline()
        {
            if (tagline != null)
            {
                tagline.alpha = 0f;
                tagline.DOFade(1f, 0.32f).SetEase(Ease.OutQuint).SetDelay(0.1f);
            }
        }

        private void AnimateButton()
        {
            if (router == null)
            {
                Debug.LogWarning("SplashScreen: ScreenRouter not assigned!");
                return;
            }

            // If enterButton is a BtnGold, use its CanvasGroup
            if (enterButton != null && enterButton.CanvasGroup != null)
            {
                enterButton.CanvasGroup.alpha = 0f;
                enterButton.CanvasGroup.DOFade(1f, 0.26f).SetEase(Ease.OutQuint).SetDelay(0.2f);
                enterButton.onClick.AddListener(() => router.Go(Route.Home));
            }
            // Otherwise, try to find a button in the hierarchy and wire it
            else if (enterButton != null)
            {
                enterButton.onClick.AddListener(() => router.Go(Route.Home));
            }
            else
            {
                // Fallback: find button by name
                Button btn = GetComponentInChildren<Button>();
                if (btn != null)
                {
                    btn.onClick.AddListener(() => router.Go(Route.Home));
                }
            }
        }
    }
}
