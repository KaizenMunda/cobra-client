using UnityEngine;

namespace Cobra.UI
{
    [CreateAssetMenu(menuName = "Cobra/UI/Palette", fileName = "Palette")]
    public class Palette : ScriptableObject
    {
        [System.Serializable]
        public class ColorGroup
        {
            public Color primary;
            public Color secondary;
            public Color tertiary;
            public Color quaternary;
        }

        [Header("Felt")]
        public Color felt900 = new Color(0.03f, 0.13f, 0.10f);  // #07201A
        public Color felt800 = new Color(0.04f, 0.16f, 0.13f);  // #0A2A20
        public Color felt700 = new Color(0.06f, 0.23f, 0.18f);  // #0E3B2E
        public Color felt600 = new Color(0.08f, 0.31f, 0.24f);  // #14503E
        public Color felt500 = new Color(0.11f, 0.42f, 0.32f);  // #1B6B53
        public Color feltEdge = new Color(0.03f, 0.13f, 0.09f); // #052017

        [Header("Ivory")]
        public Color ivory50 = new Color(0.98f, 0.96f, 0.90f);   // #FAF5E6
        public Color ivory100 = new Color(0.96f, 0.92f, 0.82f);  // #F4EBD0
        public Color ivory200 = new Color(0.91f, 0.86f, 0.70f);  // #E8DBB3
        public Color ivory300 = new Color(0.78f, 0.72f, 0.54f);  // #C8B789

        [Header("Gold")]
        public Color gold300 = new Color(0.91f, 0.81f, 0.53f);   // #E7CF88
        public Color gold400 = new Color(0.83f, 0.69f, 0.40f);   // #D4B065
        public Color gold500 = new Color(0.79f, 0.63f, 0.29f);   // #C9A04A
        public Color gold600 = new Color(0.65f, 0.50f, 0.19f);   // #A77F30
        public Color gold700 = new Color(0.44f, 0.32f, 0.11f);   // #6F521B

        [Header("Red")]
        public Color redOx500 = new Color(0.55f, 0.15f, 0.21f);  // #8B2635
        public Color redOx600 = new Color(0.43f, 0.11f, 0.16f);  // #6E1B28
        public Color redEmber = new Color(0.85f, 0.36f, 0.24f);  // #D95C3C

        [Header("Ink")]
        public Color ink900 = new Color(0.04f, 0.04f, 0.04f);    // #0B0B0C
        public Color ink800 = new Color(0.10f, 0.10f, 0.11f);    // #1A1A1D
        public Color ink700 = new Color(0.17f, 0.17f, 0.18f);    // #2A2A2E
        public Color ink500 = new Color(0.33f, 0.33f, 0.35f);    // #54545A

        [Header("Status")]
        public Color statusReady = new Color(0.29f, 0.84f, 0.48f);   // #4AD67A
        public Color statusWaiting = new Color(0.78f, 0.72f, 0.54f); // #C8B789
        public Color statusWarn = new Color(0.85f, 0.36f, 0.24f);    // #D95C3C

        public static Palette Instance { get; private set; }

        private void OnEnable()
        {
            Instance = this;
        }
    }
}
