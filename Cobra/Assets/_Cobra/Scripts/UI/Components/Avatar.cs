using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Cobra.UI
{
    public class Avatar : MonoBehaviour
    {
        [SerializeField] private Image avatarImage;
        [SerializeField] private TextMeshProUGUI initialsText;
        [SerializeField] private Image ring;
        [SerializeField] private Image liveDot;

        public void SetAvatar(Sprite sprite)
        {
            if (avatarImage != null)
                avatarImage.sprite = sprite;
        }

        public void SetInitials(string initials)
        {
            if (initialsText != null)
                initialsText.text = initials;
        }

        public void SetLive(bool isLive)
        {
            if (liveDot != null)
                liveDot.gameObject.SetActive(isLive);
        }

        public void SetRingColor(Color color)
        {
            if (ring != null)
                ring.color = color;
        }
    }
}
