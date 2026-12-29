# Graph Report - Scripts  (2026-12-29)

## Corpus Check
- Corpus is ~5,167 words - fits in a single context window. You may not need a graph.

## Summary
- 308 nodes · 619 edges · 13 communities (9 shown, 4 thin omitted)
- Extraction: 98% EXTRACTED · 2% INFERRED · 0% AMBIGUOUS · INFERRED: 10 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- Namespaces and Shared Types
- Orientation and Scaling
- Tab Panels and Menu
- Leaderboard Data
- Audio Manager
- Leaderboard Tab Buttons
- Obstacle and Star Spawning
- Ball Controller
- Home Panel Animation
- Save Service and Export
- Leaderboard List UI
- Name Entry
- Home Panel Start Flow

## God Nodes (most connected - your core abstractions)
1. `ScriptableObjects.GameEvents` - 20 edges
2. `AudioManager` - 19 edges
3. `NullEvent` - 19 edges
4. `UI` - 19 edges
5. `TabPanel` - 19 edges
6. `ObstacleManager` - 18 edges
7. `LeaderboardData` - 17 edges
8. `LeaderboardUIManager` - 17 edges
9. `BallController` - 16 edges
10. `HomePanelAnimator` - 16 edges

## Surprising Connections (you probably didn't know these)
- `AudioManager` --references--> `NullEvent`  [EXTRACTED]
  AudioManger/AudioManager.cs → Script_ScriptableObjects/GameEvents/NullEvent.cs
- `LeaderboardData` --references--> `LeaderBoardTabType`  [EXTRACTED]
  Data/LeaderBoardData.cs → Enums/UI/LeaderBoardTabType.cs
- `LeaderboardData` --references--> `IntEvent`  [EXTRACTED]
  Data/LeaderBoardData.cs → Script_ScriptableObjects/GameEvents/IntEvent.cs
- `TabButton` --references--> `TabType`  [EXTRACTED]
  Script_UI/TabButton.cs → Enums/UI/TabType.cs
- `BallController` --references--> `IntEvent`  [EXTRACTED]
  GameCore/BallController.cs → Script_ScriptableObjects/GameEvents/IntEvent.cs

## Import Cycles
- None detected.

## Communities (13 total, 4 thin omitted)

### Community 0 - "Namespaces and Shared Types"
Cohesion: 0.14
Nodes (7): ScriptableObjects.Services, GameCore, AudioManger, ScriptableObjects.UIConfigs, UI, ScriptableObjects.GameEvents, Enums

### Community 1 - "Orientation and Scaling"
Cohesion: 0.07
Nodes (8): OrientationLock, GameVisualScaleOnLandscape, OrientationLock, GameOverPanelAnimator, GameOverPanelManager, GameSceneManager, LeaderBoardItem, ShareManager

### Community 2 - "Tab Panels and Menu"
Cohesion: 0.08
Nodes (8): TabType, Game, LeaderBoard, Shop, PanelSequence, Main, CustomizeButton, TabPanel

### Community 3 - "Leaderboard Data"
Cohesion: 0.11
Nodes (8): DataStructure, Data, LeaderboardData, Instance, PlayerScoreComparer, PlayerInfo, NullEvent, LoadingScreen

### Community 4 - "Audio Manager"
Cohesion: 0.10
Nodes (11): AudioManager, SoundClip, SoundType, ButtonClick, Explosion, GameSceneMusic, HighScore, MenuSceneMusic (+3 more)

### Community 5 - "Leaderboard Tab Buttons"
Cohesion: 0.10
Nodes (8): LeaderBoardTabType, AllTime, Daily, Nothing, Weekly, IntEvent, LeaderBoardTabButton, TabButton

### Community 6 - "Obstacle and Star Spawning"
Cohesion: 0.14
Nodes (3): ObstacleManager, GameSceneAnimationManager, RotateLoop

### Community 7 - "Ball Controller"
Cohesion: 0.10
Nodes (3): BallController, LeadeerBoardLoading, SplashScreen

### Community 9 - "Save Service and Export"
Cohesion: 0.16
Nodes (5): Export, PlayerDataJsonExporter, filePath, PlayerPrefsSaveService, Main

## Knowledge Gaps
- **19 isolated node(s):** `Instance`, `ButtonClick`, `Explosion`, `Move`, `UIMove` (+14 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 105 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **4 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `NullEvent` connect `Leaderboard Data` to `Namespaces and Shared Types`, `Orientation and Scaling`, `Tab Panels and Menu`, `Audio Manager`, `Leaderboard Tab Buttons`, `Obstacle and Star Spawning`, `Ball Controller`, `Home Panel Animation`, `Leaderboard List UI`, `Name Entry`, `Home Panel Start Flow`?**
  _High betweenness centrality (0.172) - this node is a cross-community bridge._
- **What connects `Instance`, `ButtonClick`, `Explosion` to the rest of the system?**
  _19 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Namespaces and Shared Types` be split into smaller, more focused modules?**
  _Cohesion score 0.13816425120772946 - nodes in this community are weakly interconnected._
- **Why does `AudioManager` connect `Audio Manager` to `Namespaces and Shared Types`, `Orientation and Scaling`, `Leaderboard List UI`, `Leaderboard Data`?**
  _High betweenness centrality (0.144) - this node is a cross-community bridge._
- **Should `Orientation and Scaling` be split into smaller, more focused modules?**
  _Cohesion score 0.07308377896613191 - nodes in this community are weakly interconnected._
- **Why does `LeaderboardData` connect `Leaderboard Data` to `Namespaces and Shared Types`, `Orientation and Scaling`, `Tab Panels and Menu`, `Audio Manager`, `Leaderboard Tab Buttons`, `Leaderboard List UI`?**
  _High betweenness centrality (0.112) - this node is a cross-community bridge._
- **Should `Tab Panels and Menu` be split into smaller, more focused modules?**
  _Cohesion score 0.08333333333333333 - nodes in this community are weakly interconnected._