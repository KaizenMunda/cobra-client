using Cobra.Core.State;
using UnityEngine;

namespace Cobra.UI
{
    /// <summary>
    /// Factory for creating and displaying card instances
    /// </summary>
    public class CardFactory : MonoBehaviour
    {
        [SerializeField] private GameObject cardPrefab;
        [SerializeField] private CardDatabase cardDatabase;
        [SerializeField] private Transform containerParent; // Optional: parent transform for spawned cards

        /// <summary>
        /// Creates a card GameObject displaying the given card
        /// </summary>
        public GameObject CreateCard(Cobra.Core.State.Card card, Transform parent = null)
        {
            if (cardPrefab == null)
            {
                Debug.LogError("CardFactory: cardPrefab is not assigned!");
                return null;
            }

            GameObject cardObj = Instantiate(cardPrefab, parent ?? containerParent);
            CardView cardView = cardObj.GetComponent<CardView>();

            if (cardView == null)
            {
                Debug.LogError("CardFactory: cardPrefab does not have a CardView component!");
                Destroy(cardObj);
                return null;
            }

            if (cardDatabase != null)
            {
                // Assign the database if not already set
                if (cardView.GetCardDatabase() == null)
                {
                    cardView.SetCardDatabase(cardDatabase);
                }
            }

            cardView.SetCard(card);
            return cardObj;
        }

        /// <summary>
        /// Creates a hand of cards
        /// </summary>
        public GameObject[] CreateHand(Cobra.Core.State.Card[] cards, Transform parent = null)
        {
            GameObject[] hand = new GameObject[cards.Length];
            for (int i = 0; i < cards.Length; i++)
            {
                hand[i] = CreateCard(cards[i], parent);
            }
            return hand;
        }
    }
}
