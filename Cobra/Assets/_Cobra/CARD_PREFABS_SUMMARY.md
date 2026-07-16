# Card Prefabs Setup - Summary

## What's Been Created ✓

Your card images have been moved to the correct location and a complete prefab system has been set up.

### 1. Card Images Location ✓
- **Path**: `Assets/_Cobra/Art/Cards/`
- **Files**: 52 playing cards + Joker (PNG images with suit symbols)
- **Format**: `{Rank}{SuitSymbol}.png` (e.g., "2♥.png", "10♠.png", "K♣.png")

### 2. Scripts Created ✓

#### Core Components:
- `Scripts/UI/CardView.cs` - Displays a card on a UI Image
- `Scripts/UI/CardDatabase.cs` - Maps cards to sprites (ScriptableObject)
- `Scripts/UI/CardFactory.cs` - Instantiates card GameObjects

#### Helper Tools:
- `Scripts/Editor/CardDatabaseSetup.cs` - Auto-populates database (menu tool)

#### Documentation:
- `Scripts/UI/README_CARDS.md` - Complete API documentation
- `Prefabs/CARD_PREFAB_SETUP.md` - Step-by-step setup guide

## Next Steps (In Unity Editor)

### Step 1: Populate Card Database
1. Open the project in Unity Editor
2. Go to menu: **Cobra → Setup → Populate Card Database**
3. This creates `Assets/_Cobra/Art/CardDatabase.asset` with all card mappings
4. Check Console for success message

### Step 2: Create CardPrefab
1. Create a new UI panel:
   - Right-click in Hierarchy → UI (Legacy) → Image
   - Or create a Canvas if you don't have one
2. Rename it to "CardPrefab"
3. Add Component: `CardView`
4. Set up the fields:
   - **Card Image**: Drag the Image component from the prefab itself
   - **Card Database**: Drag `Assets/_Cobra/Art/CardDatabase.asset`
   - **Card Label**: (Optional) Drag a Text component if you created one
5. Adjust the RectTransform size (e.g., 200×300 pixels)
6. Drag the prefab from Hierarchy to `Assets/_Cobra/Prefabs/` folder
7. Delete the instance from the scene

### Step 3: Test the System
```csharp
// In any script, test with:
var testCard = new Card(Suit.Hearts, Rank.King);
var cardView = GetComponent<CardView>();
cardView.SetCard(testCard);
```

## Usage Examples

### Basic Usage
```csharp
using Cobra.Core.State;
using Cobra.UI;

// Create a single card
CardView cardView = GetComponent<CardView>();
cardView.SetCard(new Card(Suit.Spades, Rank.Ace));

// Update display
Card newCard = new Card(Suit.Diamonds, Rank.King);
cardView.SetCard(newCard);

// Get the current card
Card current = cardView.GetCard();

// Clear the display
cardView.Clear();
```

### With CardFactory
```csharp
[SerializeField] private CardFactory cardFactory;

void CreatePlayerHand()
{
    Card[] hand = new Card[] {
        new Card(Suit.Hearts, Rank.Two),
        new Card(Suit.Clubs, Rank.Queen),
        new Card(Suit.Diamonds, Rank.Ten)
    };
    
    GameObject[] handUI = cardFactory.CreateHand(hand, handContainer);
}
```

## File Structure
```
Assets/_Cobra/
├── Art/
│   ├── Cards/                    ← Card images (52 + Joker)
│   │   ├── 2♥.png
│   │   ├── 10♠.png
│   │   ├── JOKER.png
│   │   └── ...
│   └── CardDatabase.asset        ← Auto-created by setup tool
├── Prefabs/
│   ├── CardPrefab.prefab         ← You'll create this
│   ├── CARD_PREFAB_SETUP.md
│   └── CARD_PREFABS_SUMMARY.md   ← You are here
└── Scripts/
    ├── UI/
    │   ├── CardView.cs
    │   ├── CardDatabase.cs
    │   ├── CardFactory.cs
    │   └── README_CARDS.md       ← Full documentation
    └── Editor/
        └── CardDatabaseSetup.cs
```

## Key Classes

### CardView
- Displays a Card on a UI Image
- Automatically fetches the right sprite from CardDatabase
- Methods: `SetCard()`, `GetCard()`, `Clear()`

### CardDatabase
- ScriptableObject storing the sprite mappings
- Parses card filenames to extract Suit and Rank
- Created automatically by the setup tool

### CardFactory
- Helper for instantiating card GameObjects
- Handles linking CardView to CardDatabase
- Methods: `CreateCard()`, `CreateHand()`

## Troubleshooting Checklist

- [ ] Ran "Cobra → Setup → Populate Card Database" in Unity
- [ ] CardDatabase.asset was created successfully
- [ ] Created CardPrefab with CardView component
- [ ] Assigned all fields in CardView inspector
- [ ] Card images are in `Assets/_Cobra/Art/Cards/`
- [ ] Sprite filenames follow pattern: `{Rank}{SuitSymbol}.png`

## Notes

- All 52 cards + Joker are pre-loaded from images
- The CardDatabase caches sprites for fast lookup
- CardView can be used standalone or with CardFactory
- Prefabs can be instantiated multiple times for showing multiple cards
- The system integrates with your existing Card struct from Models.cs

## Next Considerations

Once the prefabs are working:
1. Add card animations (flip, move, shuffle)
2. Implement drag-and-drop for card selection
3. Create a hand layout manager
4. Add visual effects (shadows, hover states)
5. Implement card sorting/organization
6. Add sound effects for card actions

---

**For detailed API documentation, see**: `Scripts/UI/README_CARDS.md`
**For step-by-step setup guide, see**: `Prefabs/CARD_PREFAB_SETUP.md`
