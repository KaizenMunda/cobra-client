# Cobra UI Components — Complete

## Buttons (3)
- ✅ **BtnGold** — Primary action button (gold gradient, spring press)
- ✅ **BtnGhost** — Ghost button (transparent border, ivory text)
- ✅ **BtnRed** — Danger button (red gradient)

All button scripts extend `Button` with:
- DOTween press animation (0.97x scale, 80ms down, 120ms spring up)
- Serialized references: `labelText`, `background`, `canvasGroup`
- Public `SetLabel(string)` method

## UI Components (7)
- ✅ **Chip** — Small rounded badge (100×22, ivory text on felt bg)
- ✅ **Card** — Container card (200×100, felt bg + gold border)
- ✅ **Avatar** — Circular profile (64×64, image + initials + ring + live dot)
- ✅ **TopBar** — Header bar (1080×56, title + coin balance + avatar)
- ✅ **SectionHead** — Section title (300×60, eyebrow + title + rule)
- ✅ **GoldDivider** — Horizontal rule (300×1, gold gradient alpha 0.5)
- ✅ **ModeCard** — Mode selection card (480×120, icon + title + sub + meta + live)

## Palette
- ✅ **Palette.asset** — All color tokens from tokens.json (61 colors)
  - Felt (6), Ivory (4), Gold (5), Red (3), Ink (4), Status (3)

## File Structure
```
Assets/_Cobra/
├── ScriptableObjects/
│   └── Palette.asset
├── Scripts/UI/
│   ├── Palette.cs
│   ├── Buttons/
│   │   ├── BtnGold.cs
│   │   ├── BtnGhost.cs
│   │   └── BtnRed.cs
│   └── Components/
│       ├── Chip.cs
│       ├── Card.cs
│       ├── Avatar.cs
│       ├── TopBar.cs
│       ├── SectionHead.cs
│       ├── GoldDivider.cs
│       └── ModeCard.cs
└── Prefabs/UI/
    ├── BtnGold.prefab
    ├── BtnGhost.prefab
    ├── BtnRed.prefab
    ├── Chip.prefab
    ├── Card.prefab
    ├── Avatar.prefab
    ├── TopBar.prefab
    ├── SectionHead.prefab
    ├── GoldDivider.prefab
    └── ModeCard.prefab
```

## Next Steps

### Navigation System
- [ ] ScreenRouter.cs — Route-based navigation with stack
- [ ] ScreenBase.cs — Base class for all screens

### MVP Screens
Build in order:
1. [ ] **Splash** — Identity beat with COBRA wordmark
2. [ ] **Home** — Mode selection grid, daily rewards
3. [ ] **Lobby** — Seat management, start round
4. [ ] **Dealing** — Shuffle + deal animation sequence
5. [ ] **Game** — Core play loop (hand, discard, draw, declare)
6. [ ] **Declare** — Confirmation ceremony for COBRA call
7. [ ] **Results** — Round scoreboard with deltas

## Design Tokens
- **1080×1920** portrait, CanvasScaler Match = 0.5
- **Colors**: All from Palette.asset (tokens.json)
- **Typography**: Cormorant Garamond (serif), Inter (sans), JetBrains Mono (mono)
- **Spacing**: xs=4, sm=8, md=12, lg=16, xl=20, 2xl=24, 3xl=32, 4xl=48
- **Radius**: sm=8, md=12, lg=14, xl=18, 2xl=22, pill=999
- **Motion**: See MOTION.md (DOTween: OutQuint for UI, OutCubic for cards, InOutSine for pulses)
