using UnityEngine;

namespace Cobra.UI
{
    public class ScreenBase : MonoBehaviour
    {
        public Route Route { get; set; }

        [SerializeField] protected CanvasGroup canvasGroup;
        [SerializeField] protected RectTransform rectTransform;

        protected virtual void Awake()
        {
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();
            if (rectTransform == null)
                rectTransform = GetComponent<RectTransform>();
        }

        public virtual void OnEnter()
        {
            gameObject.SetActive(true);
            if (canvasGroup != null)
                canvasGroup.alpha = 1f;
        }

        public virtual void OnExit()
        {
            gameObject.SetActive(false);
        }
    }
}
