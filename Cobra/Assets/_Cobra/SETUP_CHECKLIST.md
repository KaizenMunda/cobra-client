# Cobra UI Implementation Checklist

## ✅ Foundation (Completed)

- [x] Folder scaffolding created
- [x] Palette.cs script (all color tokens)
- [x] Palette creation editor script
- [x] BtnGold.cs script with DOTween animations
- [x] BtnGold prefab factory script
- [x] Documentation

## 🚀 Next: Quick Test

### In Unity Editor:

1. **Create Palette Asset**
   - Menu: `Cobra → Create Assets → Palette`
   - Verify: `Assets/_Cobra/ScriptableObjects/Palette.asset` exists

2. **Create BtnGold Prefab**
   - Menu: `Cobra → Create Prefabs → BtnGold`
   - Verify: `Assets/_Cobra/Prefabs/UI/BtnGold.prefab` exists

3. **Test in Scene**
   - Create a new test scene or use existing Main.unity
   - Add Canvas (Screen Space - Overlay)
     - CanvasScaler: Reference 1080×1920, Match = 0.5
   - Drag BtnGold.prefab onto canvas
   - Press Play
   - Click the button → should scale down/up smoothly
   - Check console for any errors

## 📋 Build Order (After BtnGold proof)

1. **Additional Button Prefabs**
   - [ ] BtnGhost (similar to BtnGold, different styling)
   - [ ] BtnRed (danger button variant)

2. **Shared UI Prefabs**
   - [ ] Chip (small rounded badge with label)
   - [ ] Card (container with felt bg + gold border)
   - [ ] Avatar (circular masked image + gold ring)
   - [ ] TopBar (COBRA wordmark + coin balance + avatar)
   - [ ] SectionHead (serif title + gold rule)
   - [ ] GoldDivider (horizontal rule with gradient)
   - [ ] ModeCard (icon + title + sub + right stack)

3. **Screen Navigation**
   - [ ] ScreenRouter.cs (enum-based route management)
   - [ ] ScreenBase.cs (base class for all screens)
   - [ ] Screen transition animations

4. **MVP Screens (in order)**
   - [ ] Splash
   - [ ] Home
   - [ ] Matchmaking (or Lobby if skipping quick-match)
   - [ ] Lobby
   - [ ] Dealing
   - [ ] Game
   - [ ] Declare
   - [ ] Results

## 🎨 Design System Reference

- **Colors**: All in Palette.asset (ref: tokens.json)
- **Typography**: Cormorant Garamond, Inter, JetBrains Mono (SDF)
- **Spacing**: xs=4, sm=8, md=12, lg=16, xl=20, 2xl=24, 3xl=32, 4xl=48
- **Radius**: sm=8, md=12, lg=14, xl=18, 2xl=22, pill=999
- **Motion**: See `handoff/MOTION.md` (DURATION_XS=120ms, EASE_UI=OutQuint, etc.)

## 🔗 Key Files

- Design Spec: `handoff/SPEC.md`
- Tokens: `handoff/tokens.json`
- Motion: `handoff/MOTION.md`
- Unity Notes: `handoff/UNITY_NOTES.md`
- Screens: `handoff/screens/*.png` (15 reference renders)
