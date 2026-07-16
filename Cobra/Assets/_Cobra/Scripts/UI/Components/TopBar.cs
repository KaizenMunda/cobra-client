using UnityEngine;
using TMPro;

namespace Cobra.UI
{
    public class TopBar : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI coinBalanceText;
        [SerializeField] private Avatar avatarComponent;

        public void SetTitle(string title)
        {
            if (titleText != null)
                titleText.text = title;
        }

        public void SetCoinBalance(int coins)
        {
            if (coinBalanceText != null)
                coinBalanceText.text = coins.ToString();
        }

        public Avatar GetAvatar() => avatarComponent;
    }
}
