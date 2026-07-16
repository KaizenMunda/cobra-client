using UnityEngine;
using UnityEngine.UI;

namespace Cobra.UI
{
    public class Card : MonoBehaviour
    {
        [SerializeField] private Image background;
        [SerializeField] private Image border;

        public void SetBackgroundColor(Color color)
        {
            if (background != null)
                background.color = color;
        }

        public void SetBorderColor(Color color)
        {
            if (border != null)
                border.color = color;
        }
    }
}
