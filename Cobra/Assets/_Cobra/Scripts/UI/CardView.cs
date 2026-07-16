using Cobra.Core.State;
using UnityEngine;
using UnityEngine.UI;

namespace Cobra.UI
{
    /// <summary>
    /// Displays a card with the appropriate sprite based on its Suit and Rank
    /// </summary>
    public class CardView : MonoBehaviour
    {
        [SerializeField] private Image cardImage;
        [SerializeField] private Text cardLabel; // Optional label for debugging
        [SerializeField] private CardDatabase cardDatabase;

        private Cobra.Core.State.Card _currentCard;

        private void OnEnable()
        {
            // Display the card when enabled
            if (cardImage != null && cardImage.sprite != null)
            {
                cardImage.enabled = true;
            }
        }

        /// <summary>
        /// Sets the card to display
        /// </summary>
        public void SetCard(Cobra.Core.State.Card card)
        {
            _currentCard = card;
            UpdateDisplay();
        }

        /// <summary>
        /// Gets the currently displayed card
        /// </summary>
        public Cobra.Core.State.Card GetCard() => _currentCard;

        private void UpdateDisplay()
        {
            if (cardDatabase == null)
            {
                Debug.LogError("CardView is missing a reference to CardDatabase!");
                return;
            }

            Sprite sprite = cardDatabase.GetSprite(_currentCard);

            if (cardImage != null)
            {
                cardImage.sprite = sprite;
            }

            if (cardLabel != null)
            {
                cardLabel.text = _currentCard.ToString();
            }
        }


        /// <summary>
        /// Clears the card display
        /// </summary>
        public void Clear()
        {
            if (cardImage != null)
            {
                cardImage.sprite = null;
            }
            if (cardLabel != null)
            {
                cardLabel.text = "";
            }
        }

        /// <summary>
        /// Gets the CardDatabase reference
        /// </summary>
        public CardDatabase GetCardDatabase() => cardDatabase;

        /// <summary>
        /// Sets the CardDatabase reference
        /// </summary>
        public void SetCardDatabase(CardDatabase database)
        {
            cardDatabase = database;
            // Refresh display if a card is already set
            if (cardImage.sprite != null)
            {
                UpdateDisplay();
            }
        }
    }
}
