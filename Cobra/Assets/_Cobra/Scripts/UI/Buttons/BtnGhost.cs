using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using DG.Tweening;

namespace Cobra.UI
{
    public class BtnGhost : Button
    {
        [SerializeField] private TextMeshProUGUI labelText;
        [SerializeField] private Image background;
        [SerializeField] private CanvasGroup canvasGroup;

        private Vector3 _originalScale;
        private Tweener _pressTween;

        // Public accessor for canvasGroup
        public CanvasGroup CanvasGroup => canvasGroup;

        protected override void OnEnable()
        {
            base.OnEnable();
            _originalScale = transform.localScale;

            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();
        }

        public override void OnPointerDown(PointerEventData eventData)
        {
            base.OnPointerDown(eventData);
            if (!IsActive() || !IsInteractable()) return;

            _pressTween?.Kill();
            _pressTween = transform.DOScale(_originalScale * 0.97f, 0.08f)
                .SetEase(Ease.OutQuint);
        }

        public override void OnPointerUp(PointerEventData eventData)
        {
            base.OnPointerUp(eventData);

            _pressTween?.Kill();
            _pressTween = transform.DOScale(_originalScale, 0.12f)
                .SetEase(Ease.OutBack);
        }

        public void SetLabel(string text)
        {
            if (labelText != null)
                labelText.text = text;
        }

        protected override void OnDestroy()
        {
            _pressTween?.Kill();
            base.OnDestroy();
        }
    }
}
