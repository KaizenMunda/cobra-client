using UnityEngine;
using TMPro;

namespace Cobra.UI
{
    public class Chip : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI label;

        public void SetLabel(string text)
        {
            if (label != null)
                label.text = text;
        }
    }
}
