# Card System Documentation

## Overview
The card system provides components for displaying and managing playing cards in your game. All card images are located in `Assets/_Cobra/Art/Cards/` and are automatically mapped to game logic through the `CardDatabase` ScriptableObject.

## Components

### 1. CardView
**File**: `CardView.cs`

Displays a card sprite on a UI Image component based on the card's Suit and Rank.

**Usage**:
```csharp
CardView cardView = GetComponent<CardView>();
cardView.SetCard(new Card(Suit.Hearts, Rank.King));
Card currentCard = cardView.GetCard();
cardView.Clear();
```

**Inspector Fields**:
- `Card Image` (required) - The Image component to display the card sprite
- `Card Label` (optional) - A Text component to show the card name
- `Card Database` (required) - Reference to the populated CardDatabase asset

### 2. CardDatabase
**File**: `CardDatabase.cs`

ScriptableObject that maps Card structs to Sprite assets. Automatically populated by the setup tool.

**Features**:
- Maps each Suit/Rank combination to its sprite
- Special handling for Joker
- Caches sprites for fast lookup

**Creating/Populating**:
```
Menu: Cobra → Setup → Populate Card Database
```

This will:
1. Create `Assets/_Cobra/Art/CardDatabase.asset`
2. Scan `Assets/_Cobra/Art/Cards/` for sprites
3. Parse filenames (e.g., "2♥.png", "10♠.png")
4. Map each to the correct Suit and Rank

### 3. CardFactory
**File**: `CardFactory.cs`

Helper component to instantiate card GameObjects from prefabs.

**Usage**:
```csharp
// Instantiate a single card
GameObject cardObj = cardFactory.CreateCard(new Card(Suit.Spades, Rank.Ace));

// Create a hand of cards
Card[] hand = new Card[] {
    new Card(Suit.Hearts, Rank.King),
    new Card(Suit.Diamonds, Rank.Queen)
};
GameObject[] cardObjects = cardFactory.CreateHand(hand);

// Instantiate with custom parent
GameObject cardObj = cardFactory.CreateCard(myCard, myParent);
```

**Inspector Fields**:
- `Card Prefab` (required) - The CardPrefab to instantiate
- `Card Database` (optional) - Auto-assigns to created cards if not set
- `Container Parent` (optional) - Default parent for spawned cards

### 4. CardDatabaseSetup (Editor)
**File**: `Scripts/Editor/CardDatabaseSetup.cs`

Helper script for populating the CardDatabase from sprite files.

**Menu Access**:
```
Cobra → Setup → Populate Card Database
```

**What it does**:
- Creates CardDatabase asset if it doesn't exist
- Loads all sprites from `Assets/_Cobra/Art/Cards/`
- Parses sprite names to extract Rank and Suit
- Automatically maps sprites to card data

## File Structure
```
Assets/_Cobra/
├── Art/
│   ├── Cards/               ← All card sprites (52 + Joker)
│   │   ├── 2♥.png
│   │   ├── 10♠.png
│   │   ├── K♣.png
│   │   ├── A♦.png
│   │   └── ... (52 cards + JOKER.png)
│   └── CardDatabase.asset   ← Created by setup tool
├── Prefabs/
│   └── CardPrefab.prefab    ← Create this in Unity Editor
├── Scripts/
│   ├── UI/
│   │   ├── CardView.cs
│   │   ├── CardDatabase.cs
│   │   ├── CardFactory.cs
│   │   └── README_CARDS.md
│   └── Editor/
│       └── CardDatabaseSetup.cs
```

## Setup Instructions

### 1. Populate Card Database
- Open Unity Editor
- Go to: **Cobra → Setup → Populate Card Database**
- Check the Console for success message

### 2. Create Card Prefab
In the Unity Editor:
1. Create a new UI Image or Canvas
2. Add a `CardView` component
3. Assign fields:
   - Card Image: (drag the Image component)
   - Card Label: (optional, drag a Text component)
   - Card Database: (drag `Assets/_Cobra/Art/CardDatabase.asset`)
4. Save as prefab: drag to `Assets/_Cobra/Prefabs/CardPrefab.prefab`
5. Delete the scene instance

### 3. Create CardFactory (Optional)
1. Create an empty GameObject in your scene
2. Add `CardFactory` component
3. Assign fields:
   - Card Prefab: (drag `CardPrefab.prefab`)
   - Card Database: (drag CardDatabase.asset)
   - Container Parent: (optional, your cards container)

## Quick Start Example

```csharp
using Cobra.Core.State;
using Cobra.UI;
using UnityEngine;

public class GameUI : MonoBehaviour
{
    [SerializeField] private CardFactory cardFactory;

    void Start()
    {
        // Create a card
        Card myCard = new Card(Suit.Hearts, Rank.King);
        GameObject cardUI = cardFactory.CreateCard(myCard);
        
        // Update the card display
        CardView view = cardUI.GetComponent<CardView>();
        view.SetCard(new Card(Suit.Spades, Rank.Ace));
        
        // Create multiple cards
        Card[] hand = new Card[] {
            new Card(Suit.Clubs, Rank.Two),
            new Card(Suit.Diamonds, Rank.Five),
            new Card(Suit.Hearts, Rank.Ten)
        };
        GameObject[] handUI = cardFactory.CreateHand(hand, transform);
    }
}
```

## Card Data Structure

From `Models.cs`:
```csharp
public enum Suit { Clubs, Diamonds, Hearts, Spades }
public enum Rank {
    Ace = 1, Two, Three, Four, Five, Six, Seven, Eight, Nine, Ten,
    Jack, Queen, King, Joker = 99
}

public struct Card {
    public Suit Suit;
    public Rank Rank;
    
    public Card(Suit suit, Rank rank) { ... }
}
```

## Image Filename Mapping

Card images must follow this naming convention:
```
{Rank}{SuitSymbol}.png

Examples:
- 2♥.png      → Two of Hearts
- 10♠.png     → Ten of Spades
- K♣.png      → King of Clubs
- A♦.png      → Ace of Diamonds
- J♥.png      → Jack of Hearts
- Q♠.png      → Queen of Spades
- JOKER.png   → Joker

Suit Symbols:
- ♥ = Hearts
- ♦ = Diamonds
- ♣ = Clubs
- ♠ = Spades

Ranks:
- A = Ace
- 2-9 = Number cards
- 10 = Ten
- J = Jack
- Q = Queen
- K = King
```

## Troubleshooting

### Sprites Not Showing
1. Run: Cobra → Setup → Populate Card Database
2. Check CardView has CardDatabase assigned
3. Verify card images are in `Assets/_Cobra/Art/Cards/`
4. Ensure images are imported as Sprite type

### "CardDatabase is missing"
- Go to: Cobra → Setup → Populate Card Database
- Or manually assign CardDatabase to CardView

### Prefab Not Found
- Make sure you created `CardPrefab.prefab` in the Prefabs folder
- Assign it to CardFactory's `cardPrefab` field

### Wrong Sprites Showing
- Check that card filenames match the pattern
- Valid: `2♥.png`, `10♠.png`, `K♣.png`
- Invalid: `2h.png`, `two_hearts.png`, `card_2_heart.png`
- Run setup tool again to repopulate

## Performance Notes

- CardDatabase caches sprites in memory for O(1) lookup
- CardFactory uses object pooling (via Instantiate)
- Consider using an object pool for frequently created/destroyed cards
- All 52 cards + joker sprites load on demand

## Future Enhancements

Potential additions:
- Card animations (flip, move, shuffle)
- Card sound effects
- Card hover/selection states
- Back-of-card sprite for deck display
- Card sorting/layout managers for hands
