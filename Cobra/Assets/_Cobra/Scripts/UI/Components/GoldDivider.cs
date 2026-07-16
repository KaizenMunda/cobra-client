using UnityEngine;
using UnityEngine.UI;

namespace Cobra.UI
{
    public class GoldDivider : MonoBehaviour
    {
        [SerializeField] private Image ruleImage;

        public void SetAlpha(float alpha)
        {
            if (ruleImage != null)
            {
                Color c = ruleImage.color;
                c.a = alpha;
                ruleImage.color = c;
            }
        }
    }
}
