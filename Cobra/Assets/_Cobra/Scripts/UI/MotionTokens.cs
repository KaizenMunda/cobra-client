using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Cobra.UI
{
    /// <summary>
    /// Global animation token constants matching the design spec
    /// </summary>
    public static class MotionTokens
    {
        // Durations (in seconds)
        public const float DURATION_XS = 0.120f;   // 120 ms
        public const float DURATION_SM = 0.180f;   // 180 ms
        public const float DURATION_MD = 0.260f;   // 260 ms
        public const float DURATION_LG = 0.420f;   // 420 ms
        public const float DURATION_XL = 0.800f;   // 800 ms

        // Easings
        public const Ease EASE_UI = Ease.OutQuint;
        public const Ease EASE_CARD = Ease.OutCubic;
        public const Ease EASE_OVERSHOOT = Ease.OutBack;
        public const Ease EASE_PULSE = Ease.InOutSine;

        // Screen Transitions
        public const float TRANSITION_DEFAULT_DURATION = 0.260f;
        public const float TRANSITION_MATCHMAKING_IRIS = 0.600f;
        public const float TRANSITION_DEALING_IRIS = 0.800f;
        public const float TRANSITION_DECLARE_VIGNETTE = 0.400f;
        public const float TRANSITION_DECLARE_TEXT = 0.520f;
        public const float TRANSITION_RESULTS_CUT = 0.300f;

        // Button animations
        public const float BUTTON_PRESS_DURATION = 0.080f;
        public const float BUTTON_RELEASE_DURATION = 0.120f;
        public const float BUTTON_PRESS_SCALE = 0.97f;
        public const float BUTTON_OVERSHOOT_VALUE = 1.2f;

        // Splash screen
        public const float SPLASH_LOGO_BREATHE_DURATION = 2.600f;
        public const float SPLASH_LOGO_BREATHE_SCALE = 1.020f;
        public const float SPLASH_WORDMARK_STAGGER = 0.060f;
        public const float SPLASH_WORDMARK_DURATION = 0.320f;
        public const float SPLASH_TAGLINE_DELAY = 0.200f;
        public const float SPLASH_BUTTON_SHIMMER_DURATION = 3.200f;

        // Matchmaking screen
        public const float MATCHMAKING_LOGO_BREATHE_DURATION = 2.600f;
        public const float MATCHMAKING_LOGO_BREATHE_SCALE = 1.015f;
        public const float MATCHMAKING_RING_SCALE = 1.035f;
        public const float MATCHMAKING_DOTS_CYCLE_DURATION = 0.400f;
        public const float MATCHMAKING_AVATAR_FILL_DURATION = 0.360f;
        public const float MATCHMAKING_AVATAR_FILL_SCALE = 0.800f;
        public const float MATCHMAKING_AUTO_TRANSITION_DELAY = 0.600f;

        // Dealing screen
        public const float DEALING_TOTAL_DURATION = 2.800f;
        public const float DEALING_SHUFFLE_DURATION = 0.600f;
        public const float DEALING_DEAL_DURATION = 1.400f;
        public const float DEALING_DEAL_STAGGER = 0.060f;
        public const float DEALING_FLIP_DURATION = 0.300f;
        public const float DEALING_FLIP_STAGGER = 0.040f;
        public const float DEALING_WILD_PILL_DURATION = 0.400f;

        // Game screen
        public const float GAME_TURN_PILL_BREATHE_DURATION = 0.900f;
        public const float GAME_CARD_LIFT_DURATION = 0.160f;
        public const float GAME_CARD_LIFT_DISTANCE = 8f;
        public const float GAME_CARD_LIFT_SCALE = 1.020f;
        public const float GAME_CARD_DIM_ALPHA = 0.700f;
        public const float GAME_DRAW_DURATION = 0.360f;
        public const float GAME_DISCARD_DURATION = 0.260f;
        public const float GAME_OPPONENT_TURN_RING_DURATION = 2.400f;
        public const float GAME_DECLARE_HINT_PULSE_DURATION = 1.100f;

        // Declare screen
        public const float DECLARE_VIGNETTE_ALPHA = 0.750f;
        public const float DECLARE_VIGNETTE_DURATION = 0.400f;
        public const float DECLARE_TEXT_START_SCALE = 1.300f;
        public const float DECLARE_TEXT_END_SCALE = 1.000f;
        public const float DECLARE_RIPPLE_RING_DURATION = 1.200f;
        public const float DECLARE_RIPPLE_RING_STAGGER = 0.400f;
        public const float DECLARE_RIPPLE_START_SCALE = 0.600f;
        public const float DECLARE_RIPPLE_END_SCALE = 1.600f;
        public const float DECLARE_CONFIRM_GLOW_DURATION = 0.900f;

        // Results screen
        public const float RESULTS_ROW_STAGGER = 0.060f;
        public const float RESULTS_ROW_DURATION = 0.280f;
        public const float RESULTS_WINNER_RULE_DURATION = 0.420f;
        public const float RESULTS_DELTA_ROLL_DURATION = 0.600f;
        public const float RESULTS_PIP_WIPE_DURATION = 0.500f;

        // Home screen
        public const float HOME_MODE_CARD_PRESS_SCALE = 0.985f;
        public const float HOME_LIVE_DOT_MIN_ALPHA = 0.400f;
        public const float HOME_LIVE_DOT_MAX_ALPHA = 1.000f;
        public const float HOME_LIVE_DOT_DURATION = 1.100f;
        public const float HOME_COIN_ROLL_DURATION = 0.260f;

        // Lobby screen
        public const float LOBBY_SEAT_ROW_SPACING = 12f;
        public const float LOBBY_READY_CHECK_DURATION = 0.280f;
        public const float LOBBY_START_BUTTON_SHIMMER_DURATION = 0.400f;

        /// <summary>
        /// Helper to create a pulsing loop animation
        /// </summary>
        public static Sequence Pulse(
            Graphic target,
            float minAlpha = 0.4f,
            float maxAlpha = 1.0f,
            float duration = 1.1f
        )
        {
            var seq = DOTween.Sequence();
            seq.Append(target.DOFade(maxAlpha, duration / 2).SetEase(EASE_PULSE));
            seq.Append(target.DOFade(minAlpha, duration / 2).SetEase(EASE_PULSE));
            seq.SetLoops(-1, LoopType.Restart);
            return seq;
        }

        /// <summary>
        /// Helper to create a breathing scale animation
        /// </summary>
        public static Sequence Breathe(
            Transform target,
            float minScale = 1.0f,
            float maxScale = 1.02f,
            float duration = 2.6f
        )
        {
            var seq = DOTween.Sequence();
            seq.Append(target.DOScale(new Vector3(maxScale, maxScale, maxScale), duration / 2).SetEase(EASE_PULSE));
            seq.Append(target.DOScale(new Vector3(minScale, minScale, minScale), duration / 2).SetEase(EASE_PULSE));
            seq.SetLoops(-1, LoopType.Restart);
            return seq;
        }
    }
}
