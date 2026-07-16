using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Cobra.UI
{
    public class ModeCard : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI subText;
        [SerializeField] private TextMeshProUGUI metaText;
        [SerializeField] private Image liveIndicator;

        public void SetIcon(Sprite sprite)
        {
            if (iconImage != null)
                iconImage.sprite = sprite;
        }

        public void SetTitle(string text)
        {
            if (titleText != null)
                titleText.text = text;
        }

        public void SetSubtitle(string text)
        {
            if (subText != null)
                subText.text = text;
        }

        public void SetMeta(string text)
        {
            if (metaText != null)
                metaText.text = text;
        }

        public void SetLive(bool isLive)
        {
            if (liveIndicator != null)
                liveIndicator.gameObject.SetActive(isLive);
        }
    }
}
