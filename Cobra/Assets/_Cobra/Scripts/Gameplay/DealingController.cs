using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Cobra.UI;

namespace Cobra.Gameplay
{
    /// <summary>
    /// Controls the card dealing animation sequence
    /// </summary>
    public class DealingController : MonoBehaviour
    {
        [SerializeField] private RectTransform deckPile;
        [SerializeField] private ScreenRouter router;

        private bool isAnimatingDealing = false;

        private void OnEnable()
        {
            StartDealingSequence();
        }

        /// <summary>
        /// Start the complete dealing animation sequence
        /// </summary>
        public void StartDealingSequence()
        {
            if (isAnimatingDealing)
                return;

            isAnimatingDealing = true;
            var sequence = DOTween.Sequence();

            // Phase 1: Shuffle (600ms) - scale pulse animation
            var shuffleStart = deckPile.localScale;
            for (int i = 0; i < 2; i++)
            {
                sequence.Append(
                    deckPile.DOScale(new Vector3(1.1f, 1.1f, 1f), MotionTokens.DURATION_SM / 4)
                        .SetEase(MotionTokens.EASE_PULSE)
                );
                sequence.Append(
                    deckPile.DOScale(shuffleStart, MotionTokens.DURATION_SM / 4)
                        .SetEase(MotionTokens.EASE_PULSE)
                );
            }

            // Phase 2-4: Deal, flip, and wild pill (combined into one fade/scale sequence)
            // Create a dummy object to animate
            var phase23Dummy = new GameObject("DealingPhases");
            phase23Dummy.transform.SetParent(transform);
            var dummyRect = phase23Dummy.AddComponent<RectTransform>();
            dummyRect.sizeDelta = Vector2.one;
            var dummyImage = phase23Dummy.AddComponent<Image>();
            dummyImage.color = new Color(1, 1, 1, 0);

            // Deal phase (1400ms)
            sequence.Append(
                dummyImage.DOFade(0, MotionTokens.DEALING_DEAL_DURATION)
            );

            // Flip phase (300ms)
            sequence.Append(
                dummyImage.DOFade(0, MotionTokens.DEALING_FLIP_DURATION)
            );

            // Wild pill phase (400ms)
            sequence.Append(
                dummyImage.DOFade(1, MotionTokens.DEALING_WILD_PILL_DURATION)
            );

            // On complete: auto-advance to game
            sequence.AppendCallback(OnDealingComplete);

            sequence.Play();
        }

        /// <summary>
        /// Called when dealing animation completes
        /// </summary>
        private void OnDealingComplete()
        {
            isAnimatingDealing = false;
            // Auto-advance to game screen
            if (router != null)
                router.Go(Route.Game);
        }
    }
}
