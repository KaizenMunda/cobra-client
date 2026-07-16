using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Cobra.UI
{
    /// <summary>
    /// Lightweight code-first UI builder used to reconstruct Figma Make screens in Unity
    /// without hand-authoring prefab YAML. Uses Unity's built-in UI sprites (rounded rect +
    /// circle) so no image assets are required. Reusable across all screens.
    ///
    /// Fonts: assign DisplayFont / UiFont / MonoFont once the Playfair Display, DM Sans and
    /// DM Mono TMP font assets exist (see FIGMA_MAKE_TO_UNITY.md). Until then everything
    /// falls back to the TMP default font.
    /// </summary>
    public static class UIFactory
    {
        // ── Built-in sprites (ship with Unity, no assets needed) ──────────────────
        private static Sprite _rounded;
        private static Sprite _circle;
        public static Sprite RoundedSprite =>
            _rounded != null ? _rounded : (_rounded = Resources.GetBuiltinResource<Sprite>("UI/Skin/UISprite.psd"));
        public static Sprite CircleSprite =>
            _circle != null ? _circle : (_circle = Resources.GetBuiltinResource<Sprite>("UI/Skin/Knob.psd"));

        // ── Optional brand fonts (assign in bootstrap once TMP assets exist) ───────
        public static TMP_FontAsset DisplayFont; // Playfair Display
        public static TMP_FontAsset UiFont;       // DM Sans
        public static TMP_FontAsset MonoFont;     // DM Mono

        // ── Element creation ──────────────────────────────────────────────────────
        public static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.localScale = Vector3.one;
            return rt;
        }

        public static Image Panel(string name, Transform parent, Color color, bool rounded = true)
        {
            var rt = Rect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            if (rounded)
            {
                img.sprite = RoundedSprite;
                img.type = Image.Type.Sliced;
            }
            img.raycastTarget = false;
            return img;
        }

        public static Image Circle(string name, Transform parent, Color color)
        {
            var rt = Rect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = CircleSprite;
            img.type = Image.Type.Simple;
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        public static TextMeshProUGUI Label(
            string name, Transform parent, string text, float size, Color color,
            TMP_FontAsset font = null, FontStyles style = FontStyles.Normal,
            TextAlignmentOptions align = TextAlignmentOptions.Center)
        {
            var rt = Rect(name, parent);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.fontStyle = style;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.raycastTarget = false;
            if (font != null) t.font = font;
            return t;
        }

        public static Button MakeButton(GameObject go, Action onClick)
        {
            // Any Graphic (Image or TMP text) must be a raycast target to receive clicks.
            var gfx = go.GetComponent<Graphic>();
            if (gfx != null) gfx.raycastTarget = true;
            var btn = go.GetComponent<Button>();
            if (btn == null) btn = go.AddComponent<Button>();
            if (onClick != null) btn.onClick.AddListener(() => onClick());
            return btn;
        }

        // ── Layout helpers ────────────────────────────────────────────────────────
        public static HorizontalLayoutGroup HGroup(
            RectTransform rt, float spacing, TextAnchor align = TextAnchor.MiddleCenter,
            bool controlSize = false, bool forceExpand = false)
        {
            var g = rt.gameObject.AddComponent<HorizontalLayoutGroup>();
            g.spacing = spacing;
            g.childAlignment = align;
            g.childControlWidth = controlSize;
            g.childControlHeight = controlSize;
            g.childForceExpandWidth = forceExpand;
            g.childForceExpandHeight = false;
            return g;
        }

        public static VerticalLayoutGroup VGroup(
            RectTransform rt, float spacing, TextAnchor align = TextAnchor.MiddleCenter)
        {
            var g = rt.gameObject.AddComponent<VerticalLayoutGroup>();
            g.spacing = spacing;
            g.childAlignment = align;
            g.childControlWidth = false;
            g.childControlHeight = false;
            g.childForceExpandWidth = false;
            g.childForceExpandHeight = false;
            return g;
        }

        public static LayoutElement Sized(RectTransform rt, float w, float h)
        {
            var le = rt.gameObject.AddComponent<LayoutElement>();
            le.preferredWidth = w;
            le.preferredHeight = h;
            le.minWidth = w;
            le.minHeight = h;
            rt.sizeDelta = new Vector2(w, h);
            return le;
        }

        // ── Anchoring ─────────────────────────────────────────────────────────────
        /// <summary>Stretch to fill parent, with optional per-side insets (l, t, r, b).</summary>
        public static RectTransform Stretch(RectTransform rt, float l = 0, float t = 0, float r = 0, float b = 0)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(l, b);
            rt.offsetMax = new Vector2(-r, -t);
            return rt;
        }

        /// <summary>Full-width horizontal band pinned `topInset` below the parent's top.</summary>
        public static RectTransform BandTop(RectTransform rt, float topInset, float height, float side = 0)
        {
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.offsetMin = new Vector2(side, 0);
            rt.offsetMax = new Vector2(-side, 0);
            rt.sizeDelta = new Vector2(rt.sizeDelta.x, height);
            rt.anchoredPosition = new Vector2(0, -topInset);
            return rt;
        }

        /// <summary>Full-width horizontal band pinned to the parent's bottom.</summary>
        public static RectTransform BandBottom(RectTransform rt, float height, float bottomInset = 0, float side = 0)
        {
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(1, 0);
            rt.pivot = new Vector2(0.5f, 0);
            rt.offsetMin = new Vector2(side, 0);
            rt.offsetMax = new Vector2(-side, 0);
            rt.sizeDelta = new Vector2(rt.sizeDelta.x, height);
            rt.anchoredPosition = new Vector2(0, bottomInset);
            return rt;
        }

        /// <summary>Region that fills vertically between topInset and bottomInset (full width).</summary>
        public static RectTransform Fill(RectTransform rt, float topInset, float bottomInset, float side = 0)
        {
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(side, bottomInset);
            rt.offsetMax = new Vector2(-side, -topInset);
            return rt;
        }

        public static RectTransform Center(RectTransform rt, float w, float h, float x = 0, float y = 0)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(x, y);
            return rt;
        }

        // ── Color parsing (matches the Figma Make hex tokens) ─────────────────────
        public static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out var c);
            return c;
        }

        public static Color RGBA(float r, float g, float b, float a) => new Color(r, g, b, a);
    }
}
