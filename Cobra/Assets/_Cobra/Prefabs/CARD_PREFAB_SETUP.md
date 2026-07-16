# Card Prefab Setup Guide

## Overview
This guide explains how to set up card prefabs for your card game.

## Step 1: Prepare Card Sprites (✓ Already Done)
- All card images are located in: `Assets/_Cobra/Art/Cards/`
- 52 card images with suit symbols: `2♥.png`, `10♠.png`, etc.
- Joker image: `JOKER.png`

## Step 2: Set Up CardDatabase
1. Open Unity Editor
2. Go to menu: **Cobra → Setup → Populate Card Database**
3. This will automatically:
   - Create a CardDatabase ScriptableObject at `Assets/_Cobra/Art/CardDatabase.asset`
   - Parse all card image filenames
   - Map each image to its Suit and Rank
   - Set up the Joker sprite

## Step 3: Create Card UI Prefab
Follow these steps in the Unity Editor:

### Create a New Canvas/UI Prefab:
1. Right-click in the Prefabs folder
2. Create → UI (Legacy) → Image Panel (or create a new GameObject)
3. Name it "CardPrefab"
4. Structure:
   ```
   CardPrefab (root)
   ├── CardImage (Image component)
   └── CardLabel (Text component, optional)
   ```

### Configure Components:
1. **Select the root CardPrefab object**:
   - Add Component → CardView script
   - Assign CardDatabase reference: drag `Assets/_Cobra/Art/CardDatabase.asset` into the field

2. **Select CardImage (the Image component)**:
   - Drag this into the CardView's "Card Image" field

3. **Select CardLabel (the Text component, optional)**:
   - Drag this into the CardView's "Card Label" field
   - Set text color to white/readable
   - Set font size to 12-16

4. **Adjust sizing**:
   - Set RectTransform size to desired card dimensions (e.g., 200×300 pixels)
   - Center the image on the card
   - Use Aspect Ratio Fitter if needed to maintain card proportions

### Save the Prefab:
1. Drag the CardPrefab from Hierarchy into `Assets/_Cobra/Prefabs/` folder
2. Delete the instance from the scene
3. You're done!

## Step 4: Using the Card Prefab in Code

```csharp
// Instantiate a card
GameObject cardObj = Instantiate(cardPrefabPrefab);
CardView cardView = cardObj.GetComponent<CardView>();

// Set which card to display
var card = new Card(Suit.Hearts, Rank.Queen);
cardView.SetCard(card);

// Get the current card
Card displayedCard = cardView.GetCard();

// Clear the card
cardView.Clear();
```

## Troubleshooting

### "CardDatabase is missing"
- Make sure you ran: Cobra → Setup → Populate Card Database
- Assign the database manually to the CardView component

### Sprites not showing
1. Ensure card images are imported as Sprites
2. Check CardDatabase has all 52 cards + joker
3. Verify CardView has CardDatabase reference assigned

### Filename parsing issues
- Card filenames must follow pattern: `{Rank}{SuitSymbol}.png`
- Valid examples: `2♥.png`, `10♠.png`, `K♣.png`, `JOKER.png`
- Suit symbols: ♥ (Hearts), ♦ (Diamonds), ♣ (Clubs), ♠ (Spades)

## Files Created
- `Scripts/UI/CardView.cs` - Component to display a card
- `Scripts/UI/CardDatabase.cs` - ScriptableObject mapping cards to sprites
- `Scripts/Editor/CardDatabaseSetup.cs` - Helper to populate database
- `Art/CardDatabase.asset` - The populated database (auto-created)
- `Prefabs/CardPrefab.prefab` - The reusable card prefab (create manually)
