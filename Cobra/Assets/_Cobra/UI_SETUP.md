# Cobra UI Setup

## What's been created

### 1. Palette System
- **Script**: `Scripts/UI/Palette.cs`
- A ScriptableObject that holds all design tokens from `tokens.json`
- Colors for: Felt (9 shades), Ivory, Gold, Red, Ink, Status

### 2. BtnGold Button Component
- **Script**: `Scripts/UI/Buttons/BtnGold.cs`
- Extends `Button` with smooth press/release animations
- Handles scale tweening with DOTween (press: 0.97x, release: spring back)
- Exposes `labelText`, `background`, and `canvasGroup` for serialization

### 3. Editor Scripts

#### CreatePalette.cs
Menu: `Cobra → Create Assets → Palette`
- Generates `Palette.asset` in `ScriptableObjects/` folder
- Initializes all color values from tokens.json

#### PrefabFactory.cs
Menu: `Cobra → Create Prefabs → BtnGold`
- Generates complete `BtnGold.prefab` hierarchy:
  - Root: RectTransform (280×48), Image, Button, BtnGold script, CanvasGroup
  - Child: Label (TextMeshProUGUI, center-aligned)
- Automatically assigns references to the BtnGold script

## Setup Instructions

1. **Open the Unity Project** (cobra-client/Cobra)
2. **Create the Palette Asset**:
   - Go to menu: `Cobra → Create Assets → Palette`
   - This creates `Assets/_Cobra/ScriptableObjects/Palette.asset`
3. **Create BtnGold Prefab**:
   - Go to menu: `Cobra → Create Prefabs → BtnGold`
   - This creates `Assets/_Cobra/Prefabs/UI/BtnGold.prefab`

## Testing

Create a test scene with a Canvas and drag BtnGold onto it:

```
Canvas (Screen Space - Overlay)
├── CanvasScaler (Reference 1080×1920, Match 0.5)
└── BtnGold (prefab instance)
```

The button should:
- ✓ Display "BUTTON" label text
- ✓ Scale down to 0.97x on press
- ✓ Spring back on release
- ✓ Show in editor preview with gold-ish background

## Next Steps

1. **Material Setup**: Create a gold gradient material for the button background
2. **Additional Buttons**: BtnGhost, BtnRed following the same pattern
3. **UI Prefabs**: Chip, Card, Avatar, TopBar, SectionHead, ModeCard
4. **Screen Router**: Navigation system between screens
5. **Test Screens**: Splash, Home, Lobby, etc.

## Notes

- All colors are from `handoff/tokens.json` and converted to RGB (0-1 range)
- The button uses DOTween for animations (ensure it's imported in your project)
- TextMeshPro fonts must be set up separately in the project
- The canvas is configured per SPEC.md: 1080×1920 portrait, CanvasScaler Match=0.5
