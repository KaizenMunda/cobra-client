using System.Collections.Generic;
using Cobra.Core.State;
using UnityEngine;

namespace Cobra.UI
{
    /// <summary>
    /// Maps Card data to sprite assets
    /// This ScriptableObject stores the relationship between card suits/ranks and their visual sprites
    /// </summary>
    [CreateAssetMenu(menuName = "Cobra/Card Database", fileName = "CardDatabase")]
    public class CardDatabase : ScriptableObject
    {
        [System.Serializable]
        public class CardSpritePair
        {
            public Suit Suit;
            public Rank Rank;
            public Sprite Sprite;
        }

        [SerializeField] private List<CardSpritePair> cardSprites = new();
        [SerializeField] private Sprite jokerSprite;

        private Dictionary<(Suit, Rank), Sprite> _spriteCache;

        private void OnEnable()
        {
            RebuildCache();
        }

        private void RebuildCache()
        {
            _spriteCache = new Dictionary<(Suit, Rank), Sprite>();
            foreach (var pair in cardSprites)
            {
                _spriteCache[(pair.Suit, pair.Rank)] = pair.Sprite;
            }
        }

        /// <summary>
        /// Gets the sprite for a given card
        /// </summary>
        public Sprite GetSprite(Cobra.Core.State.Card card)
        {
            if (card.Rank == Rank.Joker)
            {
                return jokerSprite;
            }

            if (_spriteCache == null)
            {
                RebuildCache();
            }

            if (_spriteCache.TryGetValue((card.Suit, card.Rank), out var sprite))
            {
                return sprite;
            }

            Debug.LogWarning($"Sprite not found for card: {card}");
            return null;
        }

        /// <summary>
        /// Gets all card sprites (useful for preloading)
        /// </summary>
        public List<CardSpritePair> GetAllCardSprites() => cardSprites;

        /// <summary>
        /// Sets card sprites (useful for editor tools)
        /// </summary>
        public void SetCardSprites(List<CardSpritePair> sprites)
        {
            cardSprites = sprites;
            RebuildCache();
        }

        public Sprite GetJokerSprite() => jokerSprite;

        public void SetJokerSprite(Sprite sprite)
        {
            jokerSprite = sprite;
        }
    }
}
