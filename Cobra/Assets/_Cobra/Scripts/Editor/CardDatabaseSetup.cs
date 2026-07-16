using System.Collections.Generic;
using System.Linq;
using Cobra.Core.State;
using Cobra.UI;
using UnityEditor;
using UnityEngine;

namespace Cobra.Editor
{
    /// <summary>
    /// Helper to auto-populate CardDatabase with sprites from the Art/Cards folder
    /// </summary>
    public class CardDatabaseSetup
    {
        [MenuItem("Cobra/Setup/Populate Card Database")]
        public static void PopulateCardDatabase()
        {
            // Find or create the CardDatabase asset
            CardDatabase database = AssetDatabase.LoadAssetAtPath<CardDatabase>(
                "Assets/_Cobra/Art/CardDatabase.asset");

            if (database == null)
            {
                database = ScriptableObject.CreateInstance<CardDatabase>();
                AssetDatabase.CreateAsset(database, "Assets/_Cobra/Art/CardDatabase.asset");
                Debug.Log("Created new CardDatabase at Assets/_Cobra/Art/CardDatabase.asset");
            }

            // Load all sprites from the Cards folder
            Sprite[] allSprites = Resources.LoadAll<Sprite>("Cards");
            if (allSprites.Length == 0)
            {
                // Fallback: load directly from the Art/Cards folder
                Object[] allAssets = AssetDatabase.LoadAllAssetsAtPath("Assets/_Cobra/Art/Cards");
                var spriteList = new List<Sprite>();
                foreach (Object asset in allAssets)
                {
                    if (asset is Sprite sprite)
                    {
                        spriteList.Add(sprite);
                    }
                }
                allSprites = spriteList.ToArray();
            }

            var cardSprites = new List<CardDatabase.CardSpritePair>();
            Sprite jokerSprite = null;

            foreach (Sprite sprite in allSprites)
            {
                if (sprite == null) continue;

                // Parse the sprite filename to determine suit and rank
                string spriteName = sprite.name;

                if (spriteName.Contains("JOKER") || spriteName.Contains("Joker"))
                {
                    jokerSprite = sprite;
                    continue;
                }

                // Extract rank and suit from filename like "2♥.png", "10♠.png", "J♣.png", etc.
                var pair = ParseCardSprite(sprite, spriteName);
                if (pair != null)
                {
                    cardSprites.Add(pair);
                }
            }

            // Set the data on the database
            database.SetCardSprites(cardSprites);
            if (jokerSprite != null)
            {
                database.SetJokerSprite(jokerSprite);
            }

            EditorUtility.SetDirty(database);
            AssetDatabase.SaveAssets();

            Debug.Log($"CardDatabase populated with {cardSprites.Count} cards and joker sprite");
        }

        private static CardDatabase.CardSpritePair ParseCardSprite(Sprite sprite, string spriteName)
        {
            // Expected format: "2♥", "10♠", "J♣", "Q♦", "K♠", "A♥"
            if (string.IsNullOrEmpty(spriteName))
                return null;

            // Extract rank (can be 1-2 characters)
            Rank rank = ParseRank(spriteName);
            Suit suit = ParseSuit(spriteName);

            if (rank == Rank.Ace && suit == Suit.Clubs) // Invalid default
            {
                Debug.LogWarning($"Could not parse card sprite: {spriteName}");
                return null;
            }

            return new CardDatabase.CardSpritePair
            {
                Rank = rank,
                Suit = suit,
                Sprite = sprite
            };
        }

        private static Rank ParseRank(string spriteName)
        {
            return spriteName switch
            {
                string s when s.StartsWith("A") => Rank.Ace,
                string s when s.StartsWith("2") => Rank.Two,
                string s when s.StartsWith("3") => Rank.Three,
                string s when s.StartsWith("4") => Rank.Four,
                string s when s.StartsWith("5") => Rank.Five,
                string s when s.StartsWith("6") => Rank.Six,
                string s when s.StartsWith("7") => Rank.Seven,
                string s when s.StartsWith("8") => Rank.Eight,
                string s when s.StartsWith("9") => Rank.Nine,
                string s when s.StartsWith("10") => Rank.Ten,
                string s when s.StartsWith("J") => Rank.Jack,
                string s when s.StartsWith("Q") => Rank.Queen,
                string s when s.StartsWith("K") => Rank.King,
                _ => Rank.Ace // Default
            };
        }

        private static Suit ParseSuit(string spriteName)
        {
            return spriteName switch
            {
                string s when s.Contains("♥") => Suit.Hearts,
                string s when s.Contains("♦") => Suit.Diamonds,
                string s when s.Contains("♣") => Suit.Clubs,
                string s when s.Contains("♠") => Suit.Spades,
                _ => Suit.Clubs // Default
            };
        }
    }
}
