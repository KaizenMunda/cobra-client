# Cobra Network Layer

This directory contains the WebSocket client and protocol implementations for connecting Unity to the Cobra server.

## Files

- **ProtocolTypes.cs** — JSON-serializable types for all client actions and server events
- **GameClient.cs** — Low-level WebSocket client (connection, send/receive, threading)
- **NetworkManager.cs** — High-level API (bridges GameClient to GameEngine)
- **TestNetworkScene.cs** — Simple test UI for verifying connectivity
- **README.md** — This file

## Architecture

```
GameEngine (Core)
    ↓
NetworkManager (public API)
    ↓
GameClient (low-level WebSocket)
    ↓
Server (ws://localhost:8080)
```

### Flow

1. **Player joins table**
   - UI calls `networkManager.JoinMatchmakingTable("PlayerName")`
   - NetworkManager sends `JoinTableAction` via GameClient
   - Server responds with `StateSnapshot`
   - NetworkManager receives and can forward to GameEngine

2. **Player takes action**
   - UI calls `networkManager.Discard("H7")`
   - GameClient sends `DiscardAction` to server
   - Server validates and broadcasts new `StateSnapshot`
   - All clients receive updated state

3. **Round ends**
   - Server sends `RoundEndEvent` with scores
   - NetworkManager broadcasts to listeners

## Setup in Unity

### Step 1: Create a Test Scene

1. Create a new scene: `Assets/_Cobra/Scenes/TestNetwork.unity`
2. Add a Canvas for UI

### Step 2: Add GameClient

1. Create an empty GameObject named "GameClient"
2. Add the `GameClient` component
3. Set `Server Url` to `ws://localhost:8080`

### Step 3: Add NetworkManager

1. Create another empty GameObject named "NetworkManager"
2. Add the `NetworkManager` component
3. Drag the GameClient GameObject into the `Game Client` field
4. Drag your GameEngine into the `Game Engine` field (if you have one)

### Step 4: Add Test UI

1. Create a Panel with buttons:
   - "Join Matchmaking"
   - "Create Table"
   - "Start Game"
   - "Pick Deck"
   - "Pick Discard"
   - "Discard H7"
   - "Declare H7"

2. Add a Text element for logs

3. Add the `TestNetworkScene` component to a GameObject:
   - Drag the GameClient into `Game Client`
   - Drag the NetworkManager into `Network Manager`
   - Drag the status text into `Status Text`
   - Drag the log text into `Log Text`

### Step 5: Wire Button Clicks

For each button, set the OnClick listener:
- Button → TestNetworkScene → OnJoinMatchmakingClicked()
- Button → TestNetworkScene → OnStartGameClicked()
- etc.

## Running the Test

### Terminal 1: Start the server

```bash
cd cobra-server
npm run dev
# Output: 🐍 Cobra server starting on ws://localhost:8080
```

### Terminal 2: Open the Unity test scene

1. Open `TestNetwork.unity`
2. Press Play
3. You should see "🟢 Connected" in the status text
4. Click buttons to test actions

### Expected Output

```
✅ Connected to server
Joining matchmaking table as TestPlayer...
📊 Table [ID] Phase: WAITING (Round 0)
  Player: TestPlayer (player-uuid) - Cards: 7, Score: 0, Connected: true
  ...
Starting game...
📊 Table [ID] Phase: IN_PROGRESS (Round 1)
  ⏱️ Current turn: TestPlayer (PICK)
Picking from deck...
```

## API Reference

### NetworkManager Public Methods

```csharp
// Join an open table (matchmaking)
void JoinMatchmakingTable(string playerName, int avatarId = 0)

// Join a specific private table
void JoinPrivateTable(string tableId, string playerName, int avatarId = 0)

// Create a private table
void CreatePrivateTable(int maxPlayers = 4, int turnTimerSec = 30)

// Start the game
void StartGame()

// Pick from closed deck
void PickFromDeck()

// Pick from discard pile
void PickFromDiscard()

// Discard a card
void Discard(string cardId)  // e.g. "H7", "SQ", "JK1"

// Declare (with discard)
void Declare(string discardCardId)

// Send an emoji reaction
void SendEmoji(string emojiId)

// Check connection status
bool IsConnected { get; }
```

### GameClient Events

```csharp
gameClient.OnStateSnapshot += (snapshot) => { /* Handle full state */ };
gameClient.OnRoundEnd += (roundEnd) => { /* Handle round end */ };
gameClient.OnError += (error) => { /* Handle server error */ };
gameClient.OnConnected += () => { /* Handle connection */ };
gameClient.OnDisconnected += () => { /* Handle disconnect */ };
```

## Common Issues

### "Connection failed: Invalid SSL certificate"
- You're connecting to HTTPS instead of WS
- Check `serverUrl` is `ws://localhost:8080`, not `https://`

### "Not connected to server"
- Make sure the server is running (`npm run dev` in cobra-server)
- Check the port matches (default: 8080)

### "StateSnapshot not received"
- Check server console for errors
- Verify action was sent (check Debug.Log output)
- Make sure you called `StartGame()` to transition from WAITING

### "Null reference exception in NetworkManager"
- Make sure GameEngine is assigned in the inspector
- Or initialize it manually: `networkManager.gameEngine = FindObjectOfType<GameEngine>();`

## Next Steps

1. **Integrate with GameEngine** — Convert StateSnapshot → game actions
2. **Build real UI** — Cards, hand display, player list, etc.
3. **Handle disconnects** — Implement reconnect logic
4. **Test multiplayer** — Run 2+ clients and play a full game
