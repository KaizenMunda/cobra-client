using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Cobra.UI
{
    public class SectionHead : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI eyebrowText;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private Image ruleImage;

        public void SetEyebrow(string text)
        {
            if (eyebrowText != null)
                eyebrowText.text = text;
        }

        public void SetTitle(string text)
        {
            if (titleText != null)
                titleText.text = text;
        }
    }
}
