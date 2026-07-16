using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

namespace Cobra.UI
{
    /// <summary>
    /// GameScreen rebuilt to match the Figma Make design (see design-reference/figma-make/App.tsx).
    /// The entire layout is constructed in code via UIFactory — no prefab authoring required.
    /// Use this as the template pattern for rebuilding the other screens.
    ///
    /// Colours are the exact Figma Make tokens; fonts fall back to TMP default until the
    /// Playfair Display / DM Sans / DM Mono TMP assets are imported and assigned on UIFactory.
    /// </summary>
    public class GameScreen : ScreenBase
    {
        // ── Palette (Figma Make tokens) ───────────────────────────────────────────
        static readonly Color Felt900   = UIFactory.Hex("#07201A");
        static readonly Color Felt800   = UIFactory.Hex("#0A2A20");
        static readonly Color Felt700   = UIFactory.Hex("#0E3B2E");
        static readonly Color Felt500   = UIFactory.Hex("#14503E");
        static readonly Color FeltEdge  = UIFactory.Hex("#052017");
        static readonly Color Ivory50   = UIFactory.Hex("#FAF5E6");
        static readonly Color Ivory200  = UIFactory.Hex("#E8DBB3");
        static readonly Color Ivory300  = UIFactory.Hex("#C8B789");
        static readonly Color Gold300   = UIFactory.Hex("#E7CF88");
        static readonly Color Gold400   = UIFactory.Hex("#D4B065");
        static readonly Color Oxblood   = UIFactory.Hex("#8B2635");
        static readonly Color Ember     = UIFactory.Hex("#D95C3C");
        static readonly Color Ink       = UIFactory.Hex("#0B0B0C");
        static readonly Color GoldFaint = new Color(0.831f, 0.690f, 0.396f, 0.15f);
        static readonly Color GoldLine  = new Color(0.831f, 0.690f, 0.396f, 0.25f);

        // ── Mock data (mirrors App.tsx constants; swap for TableState later) ───────
        struct Opp { public string initials; public int score; public int cards; public bool active; }
        static readonly Opp[] Opponents =
        {
            new Opp { initials = "OK", score = 32, cards = 5, active = false },
            new Opp { initials = "PV", score = 61, cards = 7, active = false },
            new Opp { initials = "LM", score = 18, cards = 4, active = false },
        };
        static readonly (string name, int score, bool active)[] ScoreRow =
        {
            ("Margaux", 47, true), ("Osei", 32, false), ("Priya", 61, false), ("Luca", 18, false),
        };
        static readonly (string rank, string suit, bool red)[] MyHand =
        {
            ("A", "♠", false), ("7", "♥", true), ("K", "♦", true),
            ("3", "♣", false), ("J", "♠", false), ("9", "♥", true),
        };
        const string WildRank = "7";

        // ── Runtime refs ──────────────────────────────────────────────────────────
        ScreenRouter _router;
        TextMeshProUGUI _timerText;
        Image _timerFill;
        RectTransform _discardBtnRect;
        TextMeshProUGUI _discardBtnLabel;
        readonly List<RectTransform> _handCards = new();
        readonly HashSet<int> _selected = new();
        float _timer = 28f;
        bool _built;

        protected override void Awake()
        {
            base.Awake();
            _router = FindFirstObjectByType<ScreenRouter>();
            if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
            Build();
        }

        public override void OnEnter()
        {
            base.OnEnter();
            _timer = 28f;
            UpdateTimerVisual();
            CancelInvoke(nameof(Tick));
            InvokeRepeating(nameof(Tick), 1f, 1f);
        }

        public override void OnExit()
        {
            CancelInvoke(nameof(Tick));
            base.OnExit();
        }

        // ── Build ─────────────────────────────────────────────────────────────────
        void Build()
        {
            if (_built) return;
            _built = true;

            // Clear any placeholder children from the prefab so only our layout shows.
            for (int i = transform.childCount - 1; i >= 0; i--)
                Destroy(transform.GetChild(i).gameObject);

            var root = (RectTransform)transform;

            // Background (radial-ish felt: base fill + soft center glow)
            var bg = UIFactory.Panel("BG", root, Felt900, rounded: false);
            UIFactory.Stretch(bg.rectTransform);
            var glow = UIFactory.Circle("CenterGlow", root, new Color(Felt500.r, Felt500.g, Felt500.b, 0.55f));
            UIFactory.Center(glow.rectTransform, 1200, 1200, 0, 260);

            BuildTopBar(root);
            BuildOpponentRow(root);
            BuildCenter(root);
            BuildHandPanel(root);
        }

        void BuildTopBar(RectTransform root)
        {
            var bar = UIFactory.Rect("TopBar", root);
            UIFactory.BandTop(bar, 0, 96, side: 28);

            // left: RND 3 · Classic
            var left = UIFactory.Rect("Left", bar);
            left.anchorMin = new Vector2(0, 0.5f); left.anchorMax = new Vector2(0, 0.5f);
            left.pivot = new Vector2(0, 0.5f); left.anchoredPosition = new Vector2(0, 0);
            left.sizeDelta = new Vector2(360, 60);
            UIFactory.HGroup(left, 14, TextAnchor.MiddleLeft);
            var rnd = UIFactory.Label("Rnd", left, "RND 3", 24, Ivory300, UIFactory.MonoFont, FontStyles.Normal, TextAlignmentOptions.Left);
            UIFactory.Sized(rnd.rectTransform, 90, 40);
            var div = UIFactory.Panel("Div", left, new Color(Gold400.r, Gold400.g, Gold400.b, 0.2f));
            UIFactory.Sized(div.rectTransform, 2, 28);
            var cls = UIFactory.Label("Classic", left, "Classic", 24, Ivory300, UIFactory.UiFont, FontStyles.Normal, TextAlignmentOptions.Left);
            UIFactory.Sized(cls.rectTransform, 120, 40);

            // center: Wild pill
            var pill = UIFactory.Panel("WildPill", bar, GoldFaint);
            UIFactory.Center(pill.rectTransform, 190, 56, 0, 0);
            UIFactory.HGroup(pill.rectTransform, 10, TextAnchor.MiddleCenter);
            var wl = UIFactory.Label("WildLbl", pill.rectTransform, "Wild:", 22, Ivory300, UIFactory.UiFont);
            UIFactory.Sized(wl.rectTransform, 70, 36);
            var wv = UIFactory.Label("WildVal", pill.rectTransform, WildRank, 30, Gold300, UIFactory.DisplayFont, FontStyles.Bold);
            UIFactory.Sized(wv.rectTransform, 30, 40);

            // right: close ×
            var close = UIFactory.Label("Close", bar, "×", 44, new Color(Ivory300.r, Ivory300.g, Ivory300.b, 0.5f));
            close.rectTransform.anchorMin = new Vector2(1, 0.5f);
            close.rectTransform.anchorMax = new Vector2(1, 0.5f);
            close.rectTransform.pivot = new Vector2(1, 0.5f);
            close.rectTransform.sizeDelta = new Vector2(60, 60);
            close.rectTransform.anchoredPosition = Vector2.zero;
            UIFactory.MakeButton(close.gameObject, () => Navigate(Route.Home));

            // hairline under the bar
            var hair = UIFactory.Panel("Hairline", root, new Color(Gold400.r, Gold400.g, Gold400.b, 0.1f), rounded: false);
            UIFactory.BandTop(hair, 96, 2);
        }

        void BuildOpponentRow(RectTransform root)
        {
            var row = UIFactory.Rect("OpponentRow", root);
            UIFactory.BandTop(row, 110, 210, side: 24);
            UIFactory.HGroup(row, 0, TextAnchor.MiddleCenter, controlSize: true, forceExpand: true);

            foreach (var o in Opponents)
            {
                var seat = UIFactory.Rect("Seat_" + o.initials, row);
                var seatLE = seat.gameObject.AddComponent<LayoutElement>();
                seatLE.flexibleWidth = 1;
                UIFactory.VGroup(seat, 8, TextAnchor.UpperCenter);

                BuildAvatar(seat, o.initials, 72, o.active);

                var mini = UIFactory.Rect("MiniHand", seat);
                UIFactory.Sized(mini, Mathf.Min(o.cards, 6) * 22, 56);
                UIFactory.HGroup(mini, 3, TextAnchor.MiddleCenter);
                for (int i = 0; i < Mathf.Min(o.cards, 6); i++)
                {
                    var cb = UIFactory.Panel("cb", mini, Felt800);
                    var o2 = cb.gameObject.AddComponent<Outline>();
                    o2.effectColor = new Color(Gold400.r, Gold400.g, Gold400.b, 0.3f);
                    o2.effectDistance = new Vector2(1, -1);
                    UIFactory.Sized(cb.rectTransform, 18, 50);
                }

                var sc = UIFactory.Label("Score", seat, o.score.ToString(), 22, Ivory300, UIFactory.MonoFont);
                UIFactory.Sized(sc.rectTransform, 60, 30);
            }
        }

        void BuildCenter(RectTransform root)
        {
            var center = UIFactory.Rect("Center", root);
            UIFactory.Fill(center, 340, 400, side: 24);
            UIFactory.VGroup(center, 34, TextAnchor.MiddleCenter);

            // score banner
            var banner = UIFactory.Panel("ScoreBanner", center, new Color(FeltEdge.r, FeltEdge.g, FeltEdge.b, 0.7f));
            var bannerBorder = banner.gameObject.AddComponent<Outline>();
            bannerBorder.effectColor = GoldLine;
            bannerBorder.effectDistance = new Vector2(1, -1);
            UIFactory.Sized(banner.rectTransform, 760, 64);
            UIFactory.HGroup(banner.rectTransform, 34, TextAnchor.MiddleCenter);
            foreach (var p in ScoreRow)
            {
                var cell = UIFactory.Rect("Cell_" + p.name, banner.rectTransform);
                UIFactory.Sized(cell, 150, 44);
                UIFactory.HGroup(cell, 8, TextAnchor.MiddleCenter);
                var nm = UIFactory.Label("n", cell, p.name, 22, p.active ? Gold300 : Ivory300, UIFactory.UiFont);
                UIFactory.Sized(nm.rectTransform, 100, 36);
                var sv = UIFactory.Label("s", cell, p.score.ToString(), 26, p.active ? Gold400 : Ivory300, UIFactory.MonoFont, FontStyles.Bold);
                UIFactory.Sized(sv.rectTransform, 40, 40);
            }

            // deck · timer · discard
            var mid = UIFactory.Rect("DeckTimerDiscard", center);
            UIFactory.Sized(mid, 620, 220);
            UIFactory.HGroup(mid, 60, TextAnchor.MiddleCenter);

            BuildLabeledPile(mid, "Draw", isBack: true);
            BuildTimer(mid);
            BuildLabeledPile(mid, "Discard", isBack: false);
        }

        void BuildLabeledPile(RectTransform parent, string label, bool isBack)
        {
            var col = UIFactory.Rect(label + "Pile", parent);
            UIFactory.Sized(col, 130, 210);
            UIFactory.VGroup(col, 10, TextAnchor.UpperCenter);

            if (isBack)
            {
                var stackImg = UIFactory.Panel("Stack", col, new Color(0, 0, 0, 0)); // clear, but clickable
                var stack = stackImg.rectTransform;
                UIFactory.Sized(stack, 118, 168);
                // three offset backs for depth
                for (int i = 2; i >= 0; i--)
                {
                    var b = UIFactory.Panel("back" + i, stack, i == 0 ? Felt800 : FeltEdge);
                    var bo = b.gameObject.AddComponent<Outline>();
                    bo.effectColor = new Color(Gold400.r, Gold400.g, Gold400.b, 0.3f);
                    bo.effectDistance = new Vector2(1, -1);
                    UIFactory.Center(b.rectTransform, 112, 160, -i * 4, i * 6);
                }
                UIFactory.MakeButton(stack.gameObject, () => Debug.Log("Draw from deck"));
            }
            else
            {
                BuildCardFace(col, "Q", "♦", true, 118, 168, selectable: false, index: -1);
            }

            var lbl = UIFactory.Label("lbl", col, label, 22, Ivory300, UIFactory.UiFont);
            UIFactory.Sized(lbl.rectTransform, 120, 30);
        }

        void BuildTimer(RectTransform parent)
        {
            var wrap = UIFactory.Rect("TimerWrap", parent);
            UIFactory.Sized(wrap, 130, 210);
            UIFactory.VGroup(wrap, 0, TextAnchor.MiddleCenter);

            var ring = UIFactory.Rect("Ring", wrap);
            UIFactory.Sized(ring, 120, 120);

            var track = UIFactory.Circle("Track", ring, new Color(Felt800.r, Felt800.g, Felt800.b, 0.6f));
            UIFactory.Stretch(track.rectTransform);

            _timerFill = UIFactory.Circle("Fill", ring, Ivory200);
            UIFactory.Stretch(_timerFill.rectTransform);
            _timerFill.type = Image.Type.Filled;
            _timerFill.fillMethod = Image.FillMethod.Radial360;
            _timerFill.fillOrigin = (int)Image.Origin360.Top;
            _timerFill.fillClockwise = true;
            _timerFill.fillAmount = _timer / 30f;

            var inner = UIFactory.Circle("Inner", ring, Felt900);
            UIFactory.Center(inner.rectTransform, 104, 104);

            _timerText = UIFactory.Label("TimerText", inner.rectTransform, "28", 34, Ivory200, UIFactory.MonoFont, FontStyles.Bold);
            UIFactory.Stretch(_timerText.rectTransform);
        }

        void BuildHandPanel(RectTransform root)
        {
            var panel = UIFactory.Rect("HandPanel", root);
            UIFactory.BandBottom(panel, 380, 0, side: 0);

            var scrim = UIFactory.Panel("Scrim", panel, new Color(FeltEdge.r, FeltEdge.g, FeltEdge.b, 0.95f), rounded: false);
            UIFactory.Stretch(scrim.rectTransform);
            var topLine = UIFactory.Panel("TopLine", panel, new Color(Gold400.r, Gold400.g, Gold400.b, 0.1f), rounded: false);
            UIFactory.BandTop(topLine, 0, 2);

            // my info bar
            var info = UIFactory.Rect("MyInfo", panel);
            UIFactory.BandTop(info, 22, 76, side: 32);
            var youWrap = UIFactory.Rect("YouWrap", info);
            youWrap.anchorMin = new Vector2(0, 0.5f); youWrap.anchorMax = new Vector2(0, 0.5f);
            youWrap.pivot = new Vector2(0, 0.5f); youWrap.sizeDelta = new Vector2(300, 72);
            UIFactory.HGroup(youWrap, 12, TextAnchor.MiddleLeft);
            BuildAvatar(youWrap, "MD", 64, true);
            var youText = UIFactory.Rect("YouText", youWrap);
            UIFactory.Sized(youText, 120, 60);
            UIFactory.VGroup(youText, 2, TextAnchor.MiddleLeft);
            var youLbl = UIFactory.Label("You", youText, "You", 22, Ivory50, UIFactory.UiFont, FontStyles.Bold, TextAlignmentOptions.Left);
            UIFactory.Sized(youLbl.rectTransform, 120, 28);
            var youPts = UIFactory.Label("Pts", youText, "47 pts", 22, Gold400, UIFactory.MonoFont, FontStyles.Normal, TextAlignmentOptions.Left);
            UIFactory.Sized(youPts.rectTransform, 120, 28);

            var hand = UIFactory.Rect("HandCount", info);
            hand.anchorMin = new Vector2(1, 0.5f); hand.anchorMax = new Vector2(1, 0.5f);
            hand.pivot = new Vector2(1, 0.5f); hand.sizeDelta = new Vector2(220, 40);
            UIFactory.HGroup(hand, 8, TextAnchor.MiddleRight);
            var h1 = UIFactory.Label("h1", hand, "Hand:", 22, Ivory300, UIFactory.UiFont, FontStyles.Normal, TextAlignmentOptions.Right);
            UIFactory.Sized(h1.rectTransform, 70, 36);
            var h2 = UIFactory.Label("h2", hand, MyHand.Length + " cards", 22, Ivory200, UIFactory.MonoFont, FontStyles.Normal, TextAlignmentOptions.Right);
            UIFactory.Sized(h2.rectTransform, 110, 36);

            // cards row
            var cards = UIFactory.Rect("Cards", panel);
            UIFactory.BandTop(cards, 118, 176, side: 24);
            UIFactory.HGroup(cards, 12, TextAnchor.MiddleCenter);
            _handCards.Clear();
            for (int i = 0; i < MyHand.Length; i++)
            {
                var (rank, suit, red) = MyHand[i];
                var card = BuildCardFace(cards, rank, suit, red, 118, 168, selectable: true, index: i);
                _handCards.Add(card);
            }

            // action buttons
            var actions = UIFactory.Rect("Actions", panel);
            UIFactory.BandBottom(actions, 96, 24, side: 32);
            UIFactory.HGroup(actions, 16, TextAnchor.MiddleCenter, controlSize: true, forceExpand: true);

            var draw = BuildActionButton(actions, "Draw", Felt700, Ivory200, hasBorder: true);
            UIFactory.MakeButton(draw.gameObject, () => Debug.Log("Draw"));

            var discard = BuildActionButton(actions, "Discard", Gold400, Ink, hasBorder: false);
            _discardBtnRect = (RectTransform)discard.transform;
            _discardBtnLabel = discard.GetComponentInChildren<TextMeshProUGUI>();
            UIFactory.MakeButton(discard.gameObject, OnDiscard);
            _discardBtnRect.gameObject.SetActive(false);

            var cobra = BuildActionButton(actions, "🐍  Cobra!", Oxblood, Ivory50, hasBorder: true);
            UIFactory.MakeButton(cobra.gameObject, () => Navigate(Route.Declare));
        }

        // ── Reusable pieces ───────────────────────────────────────────────────────
        void BuildAvatar(Transform parent, string initials, float size, bool active)
        {
            var wrap = UIFactory.Rect("Avatar_" + initials, parent);
            UIFactory.Sized(wrap, size, size);
            if (active)
            {
                var ring = UIFactory.Circle("Ring", wrap, Gold400);
                UIFactory.Stretch(ring.rectTransform, -4, -4, -4, -4);
                ring.DOFade(0.4f, 1.5f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
            }
            var disc = UIFactory.Circle("Disc", wrap, Felt700);
            UIFactory.Stretch(disc.rectTransform);
            var txt = UIFactory.Label("Init", wrap, initials, size * 0.36f, Ivory200, UIFactory.UiFont, FontStyles.Bold);
            UIFactory.Stretch(txt.rectTransform);
        }

        RectTransform BuildCardFace(Transform parent, string rank, string suit, bool red, float w, float h, bool selectable, int index)
        {
            var card = UIFactory.Panel("Card_" + rank + suit, parent, Ivory50);
            UIFactory.Sized(card.rectTransform, w, h);
            var rankLbl = UIFactory.Label("Rank", card.rectTransform, rank, h * 0.20f, red ? Oxblood : Ink, UIFactory.DisplayFont, FontStyles.Bold, TextAlignmentOptions.TopLeft);
            UIFactory.Stretch(rankLbl.rectTransform, 10, 8, 0, 0);
            var suitLbl = UIFactory.Label("Suit", card.rectTransform, suit, h * 0.26f, red ? Oxblood : Ink, null, FontStyles.Normal, TextAlignmentOptions.Center);
            UIFactory.Stretch(suitLbl.rectTransform);

            if (selectable)
            {
                int i = index;
                UIFactory.MakeButton(card.gameObject, () => ToggleCard(i, card.rectTransform, card));
            }
            return card.rectTransform;
        }

        RectTransform BuildActionButton(Transform parent, string label, Color bg, Color fg, bool hasBorder)
        {
            var btn = UIFactory.Panel("Btn_" + label, parent, bg);
            UIFactory.Sized(btn.rectTransform, 220, 84);
            var le = btn.GetComponent<LayoutElement>();
            le.flexibleWidth = 1;
            if (hasBorder)
            {
                var o = btn.gameObject.AddComponent<Outline>();
                o.effectColor = new Color(Gold400.r, Gold400.g, Gold400.b, 0.5f);
                o.effectDistance = new Vector2(1.5f, -1.5f);
            }
            var t = UIFactory.Label("Label", btn.rectTransform, label, 26, fg, UIFactory.DisplayFont, FontStyles.Bold);
            UIFactory.Stretch(t.rectTransform);
            return btn.rectTransform;
        }

        // ── Interaction ───────────────────────────────────────────────────────────
        void ToggleCard(int index, RectTransform rt, Image card)
        {
            bool nowSelected;
            if (_selected.Contains(index)) { _selected.Remove(index); nowSelected = false; }
            else { _selected.Add(index); nowSelected = true; }

            rt.DOAnchorPosY(nowSelected ? 22f : 0f, 0.14f).SetEase(Ease.OutQuint);
            var outline = card.GetComponent<Outline>();
            if (nowSelected)
            {
                if (outline == null) outline = card.gameObject.AddComponent<Outline>();
                outline.effectColor = Gold400;
                outline.effectDistance = new Vector2(2, -2);
            }
            else if (outline != null)
            {
                Destroy(outline);
            }

            bool any = _selected.Count > 0;
            _discardBtnRect.gameObject.SetActive(any);
            if (any && _discardBtnLabel != null)
                _discardBtnLabel.text = $"Discard ({_selected.Count})";
        }

        void OnDiscard()
        {
            Debug.Log($"Discard {_selected.Count} card(s)");
            foreach (var i in _selected)
                if (i >= 0 && i < _handCards.Count)
                    _handCards[i].DOAnchorPosY(0f, 0.1f);
            _selected.Clear();
            _discardBtnRect.gameObject.SetActive(false);
        }

        // ── Timer ─────────────────────────────────────────────────────────────────
        void Tick()
        {
            _timer = Mathf.Max(0, _timer - 1);
            UpdateTimerVisual();
            if (_timer <= 0) Debug.Log("Turn timer expired");
        }

        void UpdateTimerVisual()
        {
            Color c = _timer > 10 ? Ivory200 : _timer > 5 ? Ember : Oxblood;
            if (_timerText != null) { _timerText.text = Mathf.CeilToInt(_timer).ToString(); _timerText.color = c; }
            if (_timerFill != null) { _timerFill.fillAmount = _timer / 30f; _timerFill.color = c; }
        }

        void Navigate(Route route)
        {
            if (_router != null) _router.Go(route);
            else Debug.LogWarning("GameScreen: ScreenRouter not found in scene.");
        }
    }
}
