# Code Dictionary

40 scripts: 38 in `Assets/Scripts`, 2 in `Assets/Editor`.

| Part | What is in it | Status |
|---|---|---|
| 1 | Events, saving, data, audio (14 scripts) | done |
| 2 | Game scene (10 scripts) | done |
| 3 | Splash, Loading, Menu and Editor tools (16 scripts) | done |
| 4 | PlayerPrefs keys and bug list | done |

**Bug** marks a problem in the script. The number is its place in the bug list in part 4.

---

# Part 1: Events, saving, data, audio

## Scene order

`Scene_Splash` → `Scene_Loading` → `Scene_Menu` → `Scene_Game`

`Scene_Game` opens on top of the menu, then the menu is removed. Retry does not reload the scene.

## How events work

An event is an asset file. One script calls `Raise()` on it, and every script that listens to the same asset reacts. The scripts do not know each other. They only share the asset, set in the Inspector.

### Game events

| Event asset | Raised by | Heard by |
|---|---|---|
| `OnStartGameEvent` | HomePanel (Start button), GameOverPanelAnimator (after Retry) | HomePanel, HomePanelAnimator, TabButtonsPanelAnimator, GameSceneManager, GameSceneAnimationManager |
| `OnStartMovingBallEvent` (**run starts**) | GameSceneAnimationManager | BallController, ObstacleManager, RunCoinCounter |
| `OnScoreChangeEveent` (new score) | BallController | ObstacleManager, GameSceneManager, GameOverPanelManager, RunCoinCounter |
| `OnGameEndEvent` (**run ends**) | BallController | BallController, ObstacleManager, GameSceneAnimationManager, GameOverPanelAnimator, RunCoinCounter |
| `OnCoinsEarnedEvent` (coins of this run) | RunCoinCounter | CoinText |
| `OnRestartGameButtonClickEvent` | Retry button (Inspector) | GameOverPanelAnimator |
| `OnGoMenuButtonClickEvent` | Menu button on game over (Inspector) | GameOverPanelAnimator |

### Menu and shared events

| Event asset | Raised by | Heard by |
|---|---|---|
| `LoadingEnd` | LoadingScreen | NameChecker |
| `PanelShowEvent` (tab number) | TabButton, TabPanel | TabButton, TabPanel, LeaderboardData |
| `LeaderBoardPanelShowEvent` (tab number) | LeaderBoardTabButton, LeaderboardData | LeaderBoardTabButton, LeaderboardData |
| `OnLoadingPanelShow` | LeaderboardData | LeadeerBoardLoading, LeaderboardUIManager |
| `OnDataLoaded` | LeaderboardData | LeadeerBoardLoading, LeaderboardUIManager |
| `OnSceneMenuAnimationEnd` | HomePanelAnimator | HomePanel |
| `OnButtonClickEvent` | Start, Retry, Menu, Share, name Save, leaderboard tabs, hidden Pause button (Inspector) | AudioManager |
| `OnUiMoveSoundEvent` | The 3 bottom tab buttons (Inspector) | AudioManager |

---

## Events

### NullEvent.cs
- **Attached to:** nothing. It is the type of the 11 event assets that carry no value.
- **Logic:** a bell. Ring it, and all listeners react.
- **Methods:**
  - `Raise()`: tells all listeners. Called by scripts and by buttons in the Inspector.
  - `RaiseTest()`: same thing, from a test button in the Inspector. No script calls it.
- **Events:** it is the event.
- **Inspector:** nothing to set.

### IntEvent.cs
- **Attached to:** nothing. It is the type of 4 event assets: `OnScoreChangeEveent`, `OnCoinsEarnedEvent`, `PanelShowEvent`, `LeaderBoardPanelShowEvent`.
- **Logic:** the same bell, but it also sends one whole number.
- **Methods:**
  - `Raise(value)`: tells all listeners the number. Called by scripts.
  - `RaiseTest()`: sends the `test` number, from a test button in the Inspector.
- **Events:** it is the event.
- **Inspector:** `test`, only for the test button.

---

## Saving

### PlayerPrefsSaveService.cs
- **Attached to:** nothing. It is one asset, `PlayerPrefsSaveService`, in a `Resources` folder.
- **Logic:** the only door to saved data for the game. Every save goes to PlayerPrefs, then `info.json` is written again.
- **Methods:**
  - `Main`: finds the asset the first time, then remembers it. Used by every script that saves or loads.
  - `SaveInt`: called by Wallet, GameSceneManager, LeaderBoardItem, NameChecker.
  - `SaveString`: called by NameChecker.
  - `LoadInt`, `LoadString`: called by the scripts that show or use saved values. You give a default for when nothing is saved.
  - `SaveFloat`, `LoadFloat`: nobody calls them.
- **Events:** none.
- **Inspector:** nothing to set.

### PlayerDataJsonExporter.cs
- **Attached to:** nothing. It is a static class.
- **Logic:** writes the player's rank, name and score to `info.json` in the app's data folder. No script reads this file back.
- **Methods:**
  - `SaveJsonFromPlayerPrefs()`: builds and writes the file. Called by PlayerPrefsSaveService after every save.
- **Events:** none.
- **Inspector:** nothing.
- **Bug 12:** it loads the score from the wrong key, so the file always says 6000.

### Wallet.cs (new, from the coins step)
- **Attached to:** nothing. It is a static class.
- **Logic:** holds the player's coins.
- **Methods:**
  - `Coins`: gives the saved total. Used by CoinText.
  - `Add(amount)`: adds coins and saves. Ignores 0 or less. Called by RunCoinCounter when a run ends.
- **Events:** none.
- **Inspector:** nothing.

---

## Data

### LeaderBoardData.cs (class `LeaderboardData`)
- **Attached to:** `LeaderBourdPanel` in `Scene_Menu` (`Prefab_LeaderBoardPanel`).
- **Logic:** makes a fake leaderboard. It reads about 5,100 names from a text file, gives each a random score, sorts them, then puts you in the right place. The work is spread over several frames so the game does not freeze. Daily, Weekly and All Time have no real data of their own. Each load makes new random scores.
- **Methods:**
  - `Awake`: stores itself in `Instance`, so LeaderboardUIManager can read `players`.
  - `OnEnable` / `OnDisable`: start and stop listening.
  - `CheckForFirstShow(tab)`: when the leaderboard tab opens, asks for Daily. Called by `PanelShowEvent`.
  - `CheckForLoad(tab)`: starts a load, unless this tab is already loaded or a load is running. Called by `LeaderBoardPanelShowEvent`.
  - `LoadLeaderboardCoroutine`: makes and sorts the list. Called by `CheckForLoad`.
  - `InsertUserCoroutine`: adds you, sets the ranks, then says the data is ready. Called by `LoadLeaderboardCoroutine`.
- **Raises:** `LeaderBoardPanelShowEvent`, `OnLoadingPanelShow`, `OnDataLoaded`.
- **Listens to:** `PanelShowEvent`, `LeaderBoardPanelShowEvent`.
- **Inspector:** names file = `common_names.txt`, `loadFrameCount` = 15, `insertChunkSize` = 500, and the 4 events above.
- **Bugs 9 and 11:** ranks are one too low, and the first row shows a wrong, random-looking rank. If you press another tab while it is loading, the tab lights up but the old tab's data stays, until you press it again.

### PlayerScoreComparer.cs
- **Attached to:** nothing.
- **Logic:** says which of two players comes first. The higher score wins.
- **Methods:**
  - `Compare(a, b)`: called by the list search in LeaderboardData when it looks for your place.
- **Events:** none.
- **Inspector:** nothing.

### PlayerInfo.cs
- **Attached to:** nothing.
- **Logic:** one leaderboard row: `name`, `rank`, `score`, `isUser`. It has no methods.
- **Used by:** LeaderboardData, PlayerScoreComparer, LeaderboardUIManager, PlayerDataJsonExporter.
- **Events and Inspector:** none.

### PanelSeqence.cs (class `PanelSequence`)
- **Attached to:** nothing. It is one asset, `ScriptableObject_Panel_Sequence`, in a `Resources` folder.
- **Logic:** the order of the menu tabs, and which one opens first.
- **Methods:**
  - `Main`: finds the asset the first time, then remembers it. Used by TabPanel.
- **Events:** none.
- **Inspector:** `sequence` = Shop, Game, LeaderBoard. `firstActiveTab` = Game.

---

## Enums (lists of names, no logic)

They are not attached to anything and have no methods, events or Inspector fields.

| File | Values | Used by |
|---|---|---|
| `SoundType.cs` | ButtonClick, Explosion, Move, UIMove, Score, HighScore, GameSceneMusic, MenuSceneMusic | AudioManager, BallController, GameSceneManager |
| `TabType.cs` | Shop 0, Game 1, LeaderBoard 2 | TabButton, TabPanel, PanelSequence, LeaderboardData |
| `LeaderBoardTabType.cs` | Daily 0, Weekly 1, AllTime 2, Nothing 3 | LeaderBoardTabButton, LeaderboardData |

---

## Audio and screen

### AudioManager.cs
- **Attached to:** `Prefab_Audio_Manager`, placed in 3 scenes: `Scene_Splash` and `Scene_Loading` (object `Prefab_Auudio_Manager`) and `Scene_Game` (object `AuudioManager`). It is not in `Scene_Menu`.
- **Logic:** plays all sounds and music. The first one stays alive through all scenes. Later copies delete themselves.
- **Methods:**
  - `Awake`: keeps only one manager, and builds the sound list.
  - `OnEnable` / `OnDisable`: start and stop listening.
  - `PlayButtonSound`: called by `OnButtonClickEvent`.
  - `PlayMoveUISound`: called by `OnUiMoveSoundEvent`.
  - `PlaySFX(type)`: plays one short sound. Called by the two methods above, BallController and GameSceneManager.
  - `OnSceneLoaded`: picks game music for `Scene_Game` and menu music for all other scenes. Called by Unity.
  - `FadeMusicTo`: starts a music change, unless that music is already playing. Called by `OnSceneLoaded`.
  - `FadeRoutine`: old music fades out for 1 second, new music fades in for 1 second. Called by `FadeMusicTo`.
- **Raises:** nothing.
- **Listens to:** `OnButtonClickEvent`, `OnUiMoveSoundEvent`, and Unity's own "scene loaded" event.
- **Inspector:** the 2 events, 2 audio sources (`AudioSourceMusic`, `AudioSourceSfx`), and one clip for each of the 8 sound types.

`SoundClip`, in the same file, is a pair: one sound type and its clip.

### OrientationLock.cs
- **Attached to:** `OrititionalLock` in `Scene_Splash` (`Prefab_OrititionalLock`).
- **Logic:** looks at how you hold the phone when the game opens. Portrait stays portrait, landscape stays landscape, until the game is closed.
- **Methods:**
  - `Start`: does all of it, once. Called by Unity.
- **Events:** none.
- **Inspector:** nothing.

---

# Part 2: Game scene

All of these live in `Scene_Game`.

## One run, step by step

1. The scene opens, or Retry raises `OnStartGameEvent`. The texts, ring and ball slide in for 3 seconds.
2. `OnStartMovingBallEvent`: the ball moves. Half a second later, 4 obstacles and 1 star appear.
3. The ball touches a star: `OnScoreChangeEveent`, +1000 points. Some obstacles change place and a new star appears.
4. The ball touches an obstacle: `OnGameEndEvent`. The ball shrinks, the ring is cleared, coins are paid, and the game over panel slides in.
5. Retry goes back to step 1. Menu opens `Scene_Menu`.

---

## Gameplay

### BallController.cs
- **Attached to:** `ball` (`Prefab_ball`), under `GameLogicVisuals`.
- **Logic:** moves the ball in a circle, a little faster every second. A tap switches it between the outside and the inside of the ring. Anything it touches with the tag `Obsticle` ends the run. Anything else counts as a star.
- **Methods:**
  - `Start`: remembers the ball's first speed, colour and size, to put them back after death.
  - `OnEnable` / `OnDisable`: start and stop listening.
  - `StartMovement`: lets the ball move. Called by `OnStartMovingBallEvent`.
  - `Update`: speed, tap and position, every frame.
  - `OnTriggerEnter2D`: the ball touched something. Called by Unity.
  - `Die`: plays the sound and death animation, then hides and resets the ball. Called by `OnGameEndEvent`.
- **Raises:** `OnScoreChangeEveent`, `OnGameEndEvent`.
- **Listens to:** `OnStartMovingBallEvent`, `OnGameEndEvent`.
- **Inspector:** the 3 events, `center` = Ring, `dieParticle`, radius 1.36 outside and 1.13 inside, `moveTime` 0.2, speed 60 (max 1200, +1 per second), 1000 points per star, death times 0.5.

### ObstacleManager.cs
- **Attached to:** `Ring` (`Prefab_Ring`), under `GameLogicVisuals`.
- **Logic:** puts obstacles and the star on the ring. After each star, 40% of the obstacles are replaced. Every 5000 points it adds one more obstacle.
- **Methods:**
  - `OnEnable` / `OnDisable`: start and stop listening.
  - `OnBallStartMoving`: after 0.5 seconds, makes 4 obstacles and a star. Called by `OnStartMovingBallEvent`.
  - `OnScoreEvent(score)`: adds an obstacle if it is time, then calls the two refresh methods. Called by `OnScoreChangeEveent`.
  - `RefreshObstacles`: replaces 40% of the obstacles. Called by `OnScoreEvent`.
  - `RefreshScoreItem`: removes the old star and makes a new one. Called by `OnBallStartMoving` and `OnScoreEvent`.
  - `SpawnNewObstacle`: makes one obstacle. Called by `OnBallStartMoving`, `OnScoreEvent` and `RefreshObstacles`.
  - `GetValidSpawnPosition`: tries up to 50 random places until one is not too close to the others. Called by both spawn methods.
  - `CleaningRing`: removes everything. Called by `OnGameEndEvent`.
  - `RemoveWithAnimation`, `RemoveScoreItem`: shrink one object, then delete it. Called by the methods above.
- **Raises:** nothing.
- **Listens to:** `OnStartMovingBallEvent`, `OnScoreChangeEveent`, `OnGameEndEvent`.
- **Inspector:** the 3 events, `center` = Ring, `Prefab_Obsticle`, `Prefab_Score`, radius 1.1 inside and 1.35 outside, `scoreStep` 5000, `spawnAnimationTime` 0.2, `removeAnimTime` 0.25, `minDistanceBetweenObjects` 0.5.
- **Bugs 2, 3 and 4:** a new obstacle can appear right on the ball. In landscape, two obstacles can be too close to dodge. After Retry, the extra obstacles come too late or not at all.

### GameVisualScaleOnLandscape.cs
- **Attached to:** `GameLogicVisuals`, the parent of the ball and the ring.
- **Logic:** makes the ball and ring 1.75 times bigger when the screen is wide.
- **Methods:**
  - `Awake`: calls `ApplyScale` once.
  - `OnRectTransformDimensionsChange`: should call it again when the screen changes. Unity only calls this on UI objects, and this is not one, so it never runs. OrientationLock hides the problem on a phone.
  - `ApplyScale`: sets the size.
- **Events and Inspector:** none.

### RunCoinCounter.cs (new, from the coins step)
- **Attached to:** `RunCoinCounter`.
- **Logic:** counts the stars of one run and pays 1 coin for each when the run ends.
- **Methods:**
  - `OnEnable` / `OnDisable`: start and stop listening.
  - `StartRun`: count goes to 0. Called by `OnStartMovingBallEvent`.
  - `CountStar`: adds 1. Called by `OnScoreChangeEveent`.
  - `EndRun`: pays once, through Wallet. Called by `OnGameEndEvent`.
- **Raises:** `OnCoinsEarnedEvent`.
- **Listens to:** `OnStartMovingBallEvent`, `OnScoreChangeEveent`, `OnGameEndEvent`.
- **Inspector:** the 4 events.

---

## Texts and panels

### GameSceneManager.cs
- **Attached to:** `GameSceneManager`.
- **Logic:** fills the name, score and high score at the top of the screen during a run. It saves a new high score as soon as you beat the old one.
- **Methods:**
  - `Start`: loads the name and high score (5000 if nothing is saved).
  - `OnEnable` / `OnDisable`: start and stop listening.
  - `OnGameStart`: sets the score text to 0. Called by `OnStartGameEvent`.
  - `OnScoreChange(score)`: shows the score, and saves the high score and plays its sound once per run. Called by `OnScoreChangeEveent`.
- **Raises:** nothing.
- **Listens to:** `OnScoreChangeEveent`, `OnStartGameEvent`.
- **Inspector:** 3 texts from `GameUi`, and 3 events. `OnGameEnded` is set, but the script never uses it.

### GameSceneAnimationManager.cs
- **Attached to:** `GameSceneAnimationManager`.
- **Logic:** slides the texts, ring and ball in at the start and out at the end. The run starts when the slide-in is finished.
- **Methods:**
  - `Awake`: remembers where everything belongs.
  - `OnEnable` / `OnDisable`: start and stop listening.
  - `Start`: plays the slide-in for the first run.
  - `HandleGameStart`: shows the ball again and plays the slide-in. Called by `OnStartGameEvent` (Retry).
  - `PlayStartAnimation`: the slide-in. Called by the two methods above.
  - `PlayEndAnimation`: waits 1 second, then slides out. Called by `OnGameEndEvent`.
- **Raises:** `OnStartMovingBallEvent`.
- **Listens to:** `OnStartGameEvent`, `OnGameEndEvent`.
- **Inspector:** the 3 events, 3 texts from `GameUi`, `ball`, `Ring`, `moveDuration` 0.75, `scaleDuration` 0.6. `staggerDelay` is not used.

### GameOverPanelManager.cs
- **Attached to:** `GameOverPanelManager`.
- **Logic:** fills the name, score and high score on the game over panel.
- **Methods:**
  - `Start`: loads the name and high score, score 0.
  - `OnEnable` / `OnDisable`: start and stop listening.
  - `OnScoreChange(score)`: updates score and high score. Called by `OnScoreChangeEveent`.
- **Raises:** nothing.
- **Listens to:** `OnScoreChangeEveent`.
- **Inspector:** 1 event, and 3 texts from `GameOverUI`.
- **Bug 6:** if you retry and die without a star, it shows the score of the run before.

### GameOverPanelAnimator.cs
- **Attached to:** `GameOverAnimationManager`.
- **Logic:** slides the game over panel in and out, then does what the button asked for.
- **Methods:**
  - `Start`: remembers where everything belongs.
  - `OnEnable` / `OnDisable`: start and stop listening.
  - `PlayShowAnimation`: turns the panel on, waits 1.5 seconds, slides it in. Called by `OnGameEndEvent`.
  - `GameReset`: slides out, then starts a new run. Called by `OnRestartGameButtonClickEvent`.
  - `GoHome`: slides out, then opens `Scene_Menu`. Called by `OnGoMenuButtonClickEvent`.
  - `PlayHideAnimation`: the slide-out. Called by `GameReset` and `GoHome`.
- **Raises:** `OnStartGameEvent` (after Retry).
- **Listens to:** `OnGameEndEvent`, `OnRestartGameButtonClickEvent`, `OnGoMenuButtonClickEvent`.
- **Inspector:** the 4 events, the `GameOverUI` panel, its 3 texts, its 3 buttons, `moveDuration` 0.4, `staggerDelay` 0.1.

### CoinText.cs (new, from the coins step)
- **Attached to:** two places. `RunCoinCounter` in `Scene_Game`, for the game over panel. `Coins` in `Prefab_HomePanel`, for the menu.
- **Logic:** shows your coins, for example "Coins : 3  +3".
- **Methods:**
  - `OnEnable`: starts listening and shows the total.
  - `OnDisable`: stops listening.
  - `ShowEarned(earned)`: shows the total and what you just earned. Called by `OnCoinsEarnedEvent`.
- **Raises:** nothing.
- **Listens to:** `OnCoinsEarnedEvent`.
- **Inspector:** 1 text and 1 event.
- **Bug 8 (mine, from the coins step):** on very tall, sharp screens (1440 x 3120 or more), the game over coin text does not slide out far enough, so it stays visible at the top during the next run.

### ShareManager.cs
- **Attached to:** `ShareManager`, under `GameOverUI`.
- **Logic:** takes a screenshot and opens the phone's share menu. The message is always "My new high score in the game!", even when it was not a high score (bug 17).
- **Methods:**
  - `ShareButton`: starts the work. Called by the Share button (Inspector).
  - `CaptureAndShare`: takes the picture, saves it, opens the share menu. Called by `ShareButton`.
- **Events and Inspector:** none.

---

# Part 3: Splash, Loading, Menu and Editor tools

## From opening the app to the first run

1. `Scene_Splash`: the logo fades in and out, then `Scene_Loading` opens.
2. `Scene_Loading`: a bar fills for 1 second. It is only an animation, nothing is really loading.
3. First time only: the game asks for your name.
4. `Scene_Menu`: 3 panels side by side, Shop, Home and Leaderboard. Tabs or a swipe move between them.
5. Start: `Scene_Game` opens on top of the menu, the menu slides away, then the menu is removed.

---

## Splash and Loading

### SplashScreen.cs
- **Attached to:** `Spalsh` in `Scene_Splash` (`Prefab_Spalsh`).
- **Logic:** sets the game to 60 frames per second, shows the logo, opens the next scene.
- **Methods:**
  - `Start`: sets the frame rate and calls the next method.
  - `PlaySplashSequence`: fade in, wait, fade out, next scene.
- **Events:** none.
- **Inspector:** `canvasGroup`, `fadeDuration` 0.5, `splashDuration` 1.

### LoadingScreen.cs
- **Attached to:** `Loading` in `Scene_Loading` (`Prefab_Loading`).
- **Logic:** shows a loading bar from 0% to 100%, then says it is finished.
- **Methods:**
  - `Start`: calls `ShowLoadingBar`.
  - `ShowLoadingBar`: starts `LoadingRoutine`.
  - `LoadingRoutine`: runs the 4 steps below in order, then raises the event.
  - `SetupInitialState`, `DoIntro`, `FillBarOverTime`, `DoOutro`: reset, slide in, fill the bar, slide out.
- **Raises:** `LoadingEnd`.
- **Listens to:** nothing.
- **Inspector:** 1 event, the logo, the bar and its text, `introDuration` 0.5, `fillDuration` 1, `outroDuration` 0.5, `moveOffset` 150.

### NameChecker.cs
- **Attached to:** `NameChecker` in `Scene_Loading` (`Prefab_NameChecker`).
- **Logic:** the first time you play, it asks for your name. After that it goes straight to the menu.
- **Methods:**
  - `Awake`: remembers positions, starts listening, connects the Save button to `SaveName`.
  - `OnDisable`: stops listening.
  - `CheckForFirstTimeLogin`: shows the name form, or opens the menu. Called by `LoadingEnd`.
  - `AnimateMessageUI`: slides the form in. Called by `CheckForFirstTimeLogin`.
  - `SaveName`: saves the name ("Honey Drops" if empty) and remembers that you were here. Called by the Save button.
  - `ReverseAnimationsCoroutine`: slides the form out, then opens the menu. Called by `SaveName`.
  - `ReverseAnimations`: does the same. Nobody calls it.
  - `LoadNextScene`: opens `Scene_Menu`. Called by `CheckForFirstTimeLogin` and `ReverseAnimationsCoroutine`.
- **Raises:** nothing.
- **Listens to:** `LoadingEnd`.
- **Inspector:** 1 event, the message, the name field, the Save button (object `StartButton`), `moveDistance` 1000, `moveDuration` 1, `bounceDuration` 0.8, `shakeStrength` 5, `buttonScaleDuration` 0.8.
- **Bugs 7 and 16:** a name made only of spaces is accepted, so your name is blank everywhere. There is also no length limit, and Persian letters do not show.

---

## Menu: home and tabs

### HomePanel.cs
- **Attached to:** `HomePanel` in `Scene_Menu` (`Prefab_HomePanel`).
- **Logic:** shows your name and high score, and starts the game.
- **Methods:**
  - `Start`: fills the texts and connects the Start button to `StartGame`.
  - `OnEnable` / `OnDisable`: start and stop listening.
  - `StartGame`: deletes the menu's camera and EventSystem (the game scene has its own), then raises the event. Called by the Start button.
  - `NextScene`: opens `Scene_Game` on top of the menu. Called by `OnStartGameEvent`.
  - `UnloadMenuScene`: removes the menu. Called by `OnSceneMenuAnimationEnd`.
- **Raises:** `OnStartGameEvent`.
- **Listens to:** `OnStartGameEvent`, `OnSceneMenuAnimationEnd`.
- **Inspector:** 2 events, 2 texts, the Start button.
- **Bugs 5 and 1:** the high score is always 5000, because it is loaded from the wrong key. If the game scene needs more than 1 second to load, the menu is never removed, and Retry then opens a second game on top of the first.

### HomePanelAnimator.cs
- **Attached to:** `HomePanel`, the same object.
- **Logic:** slides the name, the title and the Start button in, and out again when you start.
- **Methods:**
  - `Awake`: remembers where everything belongs.
  - `OnEnable` / `OnDisable`: start and stop listening.
  - `Start`: calls the 3 methods below.
  - `AnimatePlayerName`, `AnimateGameName`, `AnimateStartButton`: slide one thing in.
  - `PlayExitAnimation`: slides all out in 1 second, then raises the event. Called by `OnStartGameEvent`, and by a test button in the Inspector.
- **Raises:** `OnSceneMenuAnimationEnd`.
- **Listens to:** `OnStartGameEvent`.
- **Inspector:** 2 events, the background, 3 objects to move, `moveDistance` 1000, `moveDuration` 1, `flipRotation` -90.

### TabPanel.cs
- **Attached to:** `ShopPanel`, `HomePanel` and `LeaderBourdPanel` in `Scene_Menu`.
- **Logic:** one page of the menu. The chosen page is in the middle, the others wait left or right.
- **Methods:**
  - `Awake`: reads the page order and the first page from PanelSequence.
  - `OnEnable` / `OnDisable`: start and stop listening.
  - `Start`: opens the first page.
  - `OnDrag`: empty, but Unity needs it for swipes.
  - `OnEndDrag`: checks if the swipe was long enough. Called by Unity.
  - `SwipeLeft`, `SwipeRight`: go to the next or previous page. Called by `OnEndDrag`.
  - `HandleTabSelected(index)`: remembers the page and moves. Called by `PanelShowEvent`.
  - `UpdatePosition`: slides this page to its place. Called by `HandleTabSelected`.
- **Raises:** `PanelShowEvent`.
- **Listens to:** `PanelShowEvent`.
- **Inspector:** 1 event, `tab` (Shop, Game or LeaderBoard), `animDuration` 0.4, `swipeThreshold` 50.
- **Bug 13:** if you swipe left on the leaderboard page, which is already the last page, the list jumps back to Daily.

### TabButton.cs
- **Attached to:** the 3 bottom buttons `TabButtonShop`, `TabButtonGame` and `TabButtonLeaderBourd`, inside `Prefab_TabPanel` in `Scene_Menu`.
- **Logic:** opens its page. The active button grows and changes colour.
- **Methods:**
  - `Awake`: connects the button to `OnClick`.
  - `OnEnable` / `OnDisable`: start and stop listening.
  - `OnClick`: raises the event with its tab number. Called by the button.
  - `HandleTabSelected(index)`: is it me? Called by `PanelShowEvent`.
  - `Animate`: size and colours. Called by `HandleTabSelected`.
- **Raises:** `PanelShowEvent`.
- **Listens to:** `PanelShowEvent`.
- **Inspector:** 1 event, `tab`, the button, the icon, `scaleDuration` 0.15, `activeScale` 1.1, `inactiveScale` 1, 4 colours. The button itself also raises `OnUiMoveSoundEvent` for the sound.

### TabButtonsPanelAnimator.cs
- **Attached to:** `TabPanel` in `Scene_Menu` (`Prefab_TabPanel`), the bar with the 3 buttons.
- **Logic:** slides the bar up when the menu opens, and down when a game starts.
- **Methods:**
  - `Awake`: remembers the position.
  - `OnEnable` / `OnDisable`: start and stop listening.
  - `Start`: calls `AnimateForward`.
  - `AnimateForward`: slides the bar up.
  - `ReverseAnimation`: plays it backwards. Called by `OnStartGameEvent`, and by a test button in the Inspector.
- **Raises:** nothing.
- **Listens to:** `OnStartGameEvent`.
- **Inspector:** 1 event, the bar, `moveDuration` 0.4, `moveOffsetY` -250.

### CustomizeButton.cs
- **Attached to:** the Start button in `Prefab_HomePanel`, the Save button in `Prefab_NameChecker`, Retry, Menu and Share in `Prefab_GameOverUI`, and the hidden Pause button in `Prfab_GameUi`.
- **Logic:** a normal Unity button whose text moves down while you press it.
- **Methods:**
  - `Start`: finds the text, which must be the first child.
  - `OnPointerDown` / `OnPointerUp`: move the text down and back up. Called by Unity.
  - `ActivateInteractableAfterDelay`: starts `ReEnableAfterDelay` if the button is switched off. Called by the Retry button (Inspector).
  - `ReEnableAfterDelay`: waits, then switches the button on again.
- **Raises:** in the Inspector, all of them raise `OnButtonClickEvent`. Retry and Menu also raise their own event.
- **Listens to:** nothing.
- **Inspector:** `reactivateDelay`, 2 seconds (3 on Save). Start, Retry and Menu switch themselves off when pressed, so you cannot press twice. The Pause button only makes a sound.

---

## Menu: leaderboard

These four live in `LeaderBourdPanel` in `Scene_Menu` (`Prefab_LeaderBoardPanel`). LeaderboardData from part 1 makes the list, and these show it.

### LeaderboardUIManager.cs
- **Attached to:** `LeaderBourdPanel`.
- **Logic:** the list has about 5,100 rows, but only 25 row objects exist. While you scroll, those 25 move and get new texts.
- **Methods:**
  - `Start`: calls `EnsurePoolSize`.
  - `EnsurePoolSize`: makes the 25 rows.
  - `OnEnable` / `OnDisable`: start and stop listening.
  - `DisableScrollRect` / `EnableScrollRect`: no scrolling while loading. Called by `OnLoadingPanelShow` and `OnDataLoaded`.
  - `LoadUIFromData`: sets the list height, then goes to your row. Called by `OnDataLoaded`.
  - `AutoScrollToUser`: finds you and scrolls there. Called by `LoadUIFromData`.
  - `OnScrollValueChanged`: works out which rows are needed. Called by the scroll view.
  - `UpdateItems(startIndex)`: moves and fills the 25 rows. Called by the two methods above.
- **Raises:** nothing.
- **Listens to:** `OnDataLoaded`, `OnLoadingPanelShow`.
- **Inspector:** 2 events, the scroll view and its content, `Prefab_TableRecord`, `visibleCount` 25, `itemHeight` 80.
- **Bug 10:** the first 5 places are blank when you scroll to the top. A few rows are also blank at the top of the screen in the upper half of the list.

### LeaaderBoardItem.cs (class `LeaderBoardItem`)
- **Attached to:** `Prefab_TableRecord`, one row of the list. LeaderboardUIManager makes 25 of them.
- **Logic:** shows rank, name and score. Your own row is yellow.
- **Methods:**
  - `Initialize`: fills the row. If it is your row, it also saves your rank. Called by `UpdateItems` in LeaderboardUIManager.
- **Events:** none.
- **Inspector:** 3 texts and 3 box images.
- **Bug 14:** while your row is on the list and you scroll, it saves to the phone again and again. This can make scrolling jerky.

### LeaderBoardTabButton.cs
- **Attached to:** `DailyTab`, `WeeklyTab` and `AllTimeTab`.
- **Logic:** chooses which list to show. The active tab gets another picture and colour.
- **Methods:**
  - `Awake`: connects the button to `OnClick`.
  - `OnEnable` / `OnDisable`: start and stop listening.
  - `OnClick`: raises the event with its tab number. Called by the button.
  - `HandleTabSelected(index)`: is it me? Called by `LeaderBoardPanelShowEvent`.
  - `Animate`: picture and colour. Called by `HandleTabSelected`.
- **Raises:** `LeaderBoardPanelShowEvent`.
- **Listens to:** `LeaderBoardPanelShowEvent`.
- **Inspector:** 1 event, `tab` (Daily, Weekly or AllTime), the button, 2 colours, 2 pictures. The button itself also raises `OnButtonClickEvent` for the sound.

### LeadeerBoardLoading.cs
- **Attached to:** `LeaderBoardLoading`.
- **Logic:** shows a turning icon while the list is being made.
- **Methods:**
  - `Awake`: hides the icon.
  - `OnEnable` / `OnDisable`: start and stop listening.
  - `ShowLoading`: shows and turns the icon. Called by `OnLoadingPanelShow`.
  - `HideLoading`: fades it out. Called by `OnDataLoaded`.
- **Raises:** nothing.
- **Listens to:** `OnLoadingPanelShow`, `OnDataLoaded`.
- **Inspector:** 2 events, the icon, the `canvasGroup` of its background.

---

## Not used

### RotateLoop.cs
- **Attached to:** nothing. No scene or prefab uses it.
- **Logic:** turns an object around forever.
- **Methods:**
  - `Start`: starts the turning.
- **Events:** none.
- **Inspector:** `rotationAmount` (one full turn), `duration` 2.

---

## Editor tools

These two work only inside the Unity Editor. They are not in the APK and not attached to anything.

### DefaultSceneLoader.cs
- **Logic:** when you press Play, it opens the scene you chose, for example Splash. When you stop, it brings back the scene you were in. Settings are under **Tools > Build Pipeline > Default Scene Loader Settings**, and are saved on your computer only.
- **Methods:**
  - `DefaultSceneLoader()`: starts listening for Play. Called by Unity when scripts load.
  - `HandlePlayModeChanged`: changes the scene on Play and on Stop. Called by Unity.
  - `IsEnabled`, `SetEnabled`, `GetDefaultScene`, `SetDefaultScene`: read and save the settings. Called by the settings window.
  - `ShowWindow`: opens the settings window. Called by the menu item.
  - `OnGUI`: draws the settings window. Called by Unity.
- **Events:** only Unity's own "play mode changed".

### PlayerPrefsManager.cs
- **Logic:** a window that lists all saved values, so you can search, edit or delete them. Open it with **Tools > PlayerPrefs Manager**. Windows only.
- **Methods:**
  - `ShowWindow`: opens the window. Called by the menu item.
  - `OnEnable`: loads the list when the window opens.
  - `LoadPlayerPrefsFromRegistry`: reads the saved values. Called by `OnEnable`, Refresh, Save and Delete.
  - `OnGUI`: draws the window. Called by Unity.
  - `InitEditState`: prepares the box when you press Edit. Called by `OnGUI`.
  - `GetValueDisplay`, `GetPrefType`: turn a value into text. Called by `OnGUI`.
  - `SaveValueInternal`: saves your change. Called by Save.
- **Events:** none.
- **Bug 15:** when you edit a number, the box starts empty. If you press Save with an empty or wrong value, you get an error message, but the key is already deleted.

---

# Part 4: PlayerPrefs keys and bugs

## PlayerPrefs keys

| Key | Saved by | Read by | If nothing is saved |
|---|---|---|---|
| `PlayerName` | NameChecker | HomePanel, GameSceneManager, GameOverPanelManager, LeaderboardData, PlayerDataJsonExporter | Honey Drops |
| `FirstLogin` | NameChecker | NameChecker | 0 |
| `PlayerScore` (the real high score) | GameSceneManager | GameSceneManager, GameOverPanelManager, LeaderboardData | 5000 |
| `PlayerRank` | LeaderBoardItem | PlayerDataJsonExporter | 4510 |
| `PlayerCoins` | Wallet | Wallet | 0 |
| `PlayerHighScore` | **nobody** | HomePanel | 5000 |
| `Score` | **nobody** | PlayerDataJsonExporter | 6000 |

**Two keys are read but never saved:** `PlayerHighScore` (bug 5) and `Score` (bug 12). Both should be `PlayerScore`.

All saves go through PlayerPrefsSaveService. The PlayerPrefs window in the Editor can change or delete any key. DefaultSceneLoader does not use PlayerPrefs. It keeps its settings in the Editor.

---

## Bugs

The most important are first. I tried the fixes for bugs 1 to 15 in a separate copy of the project, not in yours. "Checked" says what I saw.

### Gameplay

**1. Two games at the same time**
- **Where:** `HomePanel.cs:38` and `:53`
- **You see:** after Retry there are two balls, two rings and two sets of texts.
- **How:** press Start on a phone where the game scene needs more than 1 second to load. Then die and press Retry.
- **Why:** the menu tries to remove itself after 1 second. Unity refuses, because no other scene is open yet.
- **Fix:** keep the result of `LoadSceneAsync` in a field `_gameLoad`. In `UnloadMenuScene`, write `_gameLoad.completed += _ => SceneManager.UnloadSceneAsync("Scene_Menu");`
- **Checked:** I forced a slow load. Bug seen, and gone with the fix. How often it happens on a real phone is unknown.

**2. An obstacle appears on the ball**
- **Where:** `ObstacleManager.cs:158`, `GetValidSpawnPosition`
- **You see:** you die at once and could do nothing.
- **How:** keep playing. It can happen at the start of a run and after every star.
- **Fix:** add a `ball` field, set it in `Scene_Game`, and also refuse places closer than 1 unit to the ball (1.75 in landscape).
- **Checked:** 5 of 31 deaths before the fix, 0 of 23 after it.

**3. In landscape, two obstacles can be too close to dodge**
- **Where:** `ObstacleManager.cs:175` and `:182`
- **You see:** one obstacle inside and one outside, almost side by side. There is no time to switch.
- **How:** play in landscape. The ring is 1.75 times bigger there, but the smallest distance between obstacles stays the same.
- **Fix:** multiply `minDistanceBetweenObjects` by `transform.parent.localScale.x` in both lines.
- **Checked:** the smallest gap was 6 degrees of the ring before, and 20 after, the same as in portrait.

**4. Retry is easier than the first run**
- **Where:** `ObstacleManager.cs:42`
- **You see:** after Retry, no extra obstacle comes at 5000 points.
- **How:** reach 5000 points, die, press Retry, reach 5000 again.
- **Fix:** add `_lastScoreStep = 0;` after `_isGameOver = false;`
- **Checked:** 5 obstacles in run 1 but 4 in run 2. With the fix, 5 in both.

### Menu and texts

**5. The menu always shows high score 5000**
- **Where:** `HomePanel.cs:21`
- **How:** beat 5000 and go back to the menu.
- **Fix:** change the key `"PlayerHighScore"` to `"PlayerScore"`.
- **Checked:** seen, and gone with the fix.

**6. Game over shows the old score**
- **Where:** `GameOverPanelManager.cs:36`
- **How:** get some points and die. Press Retry and die without a star.
- **Fix:** also listen to `OnStartGameEvent` and set the text to "Score : 0". The new event field must be set in `Scene_Game`.
- **Checked:** seen, and gone with the fix.

**7. A blank name, or a very long one**
- **Where:** `NameChecker.cs:49`
- **How:** on the first start, type only spaces and press Save.
- **Fix:** write `nameInputField.text.Trim()`. In the Inspector, set a Character Limit on the name field, for example 16.
- **Checked:** the blank name was seen. `Trim()` runs without errors, but I did not type a name with it. The limit is not tried.

**8. Coin text stays at the top during the next run (my bug)**
- **Where:** `GameOverPanelAnimator.cs`, the number `1500`, used 12 times
- **How:** die and press Retry on a portrait screen of 1440 x 3120 or more.
- **Why:** 1500 pixels is not enough to leave a screen that tall. My coin text sits lower than the others, so it shows first.
- **Fix:** replace each `1500` with the longer side of the screen, `Mathf.Max(Screen.width, Screen.height)`.
- **Checked:** found by calculation. The fix runs without errors, but I have not looked at it on a tall screen.

### Leaderboard

**9. Wrong ranks**
- **Where:** `LeaderBoardData.cs:123` and `:128`
- **You see:** the first row has a strange rank, such as 4630. The second row has rank 1. Your own rank is one too low a number.
- **How:** open the leaderboard.
- **Fix:** start the loop at `i = 0` and write `rank = j + 1`.
- **Checked:** seen, and gone with the fix.

**10. Blank rows at the top**
- **Where:** `LeaderboardUIManager.cs:97`
- **How:** scroll to the top. The first 5 places are empty.
- **Fix:** remove the `+5`.
- **Checked:** seen, and gone with the fix at 7 scroll positions.

**11. A tab lights up but the list does not change**
- **Where:** `LeaderBoardData.cs:58`
- **How:** open the leaderboard and press Weekly at once, while it is loading.
- **Fix:** delete `if (_isLoading) return;`. The code below it already stops the old load.
- **Checked:** seen, and gone with the fix.

**12. `info.json` always has score 6000**
- **Where:** `PlayerDataJsonExporter.cs:22`
- **You see:** nothing in the game, only in the file.
- **How:** beat 5000 and open the file.
- **Fix:** change `"Score", 6000` to `"PlayerScore", 5000`.
- **Checked:** seen, and gone with the fix.

**13. The list jumps back to Daily**
- **Where:** `LeaderBoardData.cs:45`
- **How:** choose Weekly, then swipe left on the leaderboard page.
- **Fix:** add `&& _loadingTab == LeaderBoardTabType.Nothing` to the `if`. The leaderboard then also remembers your tab when you come back to it.
- **Checked:** seen, and gone with the fix.

**14. Too many saves while scrolling**
- **Where:** `LeaaderBoardItem.cs:27`
- **You see:** maybe jerky scrolling on a slow phone.
- **How:** scroll near your own row.
- **Fix:** save only if the saved `PlayerRank` is different from `rank`.
- **Checked:** found by reading. The fix runs without errors. Speed was not measured.

### Other

**15. The PlayerPrefs window can lose a value (Editor only)**
- **Where:** `PlayerPrefsManager.cs:139` and `:145`
- **How:** press Edit on a number. The box is empty. Press Save. You get an error message, and the key is gone.
- **Fix:** in line 139, pass `playerPrefsData[key].ToString()` instead of `editValue`. Delete line 145.
- **Checked:** found by reading. The fix compiles, but I did not click through the window.

**16. Names in Persian or Arabic letters**
- **Where:** the font `Font_Schluber SDF`
- **You see:** empty boxes instead of letters.
- **How:** on the first start, type a name in Persian.
- **Fix:** the smallest is to set Content Type to Alphanumeric on the name field, but then spaces are not allowed either. Real Persian text needs another font and more work.
- **Checked:** the font does not have these letters. The fix is not tried.

**17. The share text is not always true**
- **Where:** `ShareManager.cs:28`
- **You see:** "My new high score in the game!", even after a bad run.
- **How:** die with a low score and press Share.
- **Fix:** change the text, for example to "My score in TrickyRing!"
- **Checked:** found by reading.

---

## Small things, no fix needed now

1. A new player starts with high score 5000. Scores below that are never saved.
2. The leaderboard makes new random scores on each load, so your rank changes each time.
3. For half a second after death, a tap still plays the move sound. A star touched in that time would still count for the score. I did not see this in 31 deaths.
4. The ring size is set only once, when the game scene opens. The screen direction is locked, so you should not notice on a phone.
5. If you press Play directly in `Scene_Menu`, there is no sound until the game starts. This happens only in the Editor.
6. Not used: `RotateLoop.cs`, `SaveFloat`, `LoadFloat`, `NameChecker.ReverseAnimations`, the `OnGameEnded` field in GameSceneManager, and the hidden Pause button.

*End of the code dictionary.*
