# Findings & Decisions

Source: reading all of Assets/Scripts, plus scene, prefab and project settings files. Nothing here was run by Claude in Unity. The one runtime source is the user's own Editor.log from 2026-12-29.

## 1. Scene flow

Build order: Splash 0, Loading 1, Menu 2, Game 3. `BootStrap` is listed but disabled, and the file does not exist.

1. **Scene_Splash**: fades the logo, then loads the next build index. OrientationLock fixes portrait or landscape here.
2. **Scene_Loading**: fake loading bar, then raises `LoadingEnd`. NameChecker asks for a name on first launch only, then loads the next index.
3. **Scene_Menu**: three swipe tabs: Shop (0), Game (1), LeaderBoard (2). Shop only shows "Coming Soon ...".
4. **Start button**: destroys the menu EventSystem and Camera, raises `OnStartGameEvent`, and loads Scene_Game additively. When the 1 s exit animation ends, `OnSceneMenuAnimationEnd` unloads Scene_Menu.
5. **Scene_Game**: intro animation (about 3 s), then the run.
6. **Retry**: same scene, no reload, so script fields keep their values between runs. **Home**: loads Scene_Menu normally.

AudioManager is the only object that survives scene changes.

## 2. Events

Each event is an asset holding a C# `Action`. A sender calls `Raise()`; listeners add themselves in `OnEnable` and leave in `OnDisable`. Both sides point to the same asset in the Inspector. If one listener throws, the listeners after it are skipped.

| Event asset | Type | Raised by | Listened to by |
|---|---|---|---|
| OnStartGameEvent | Null | HomePanel (Start), GameOverPanelAnimator (after Retry) | Menu: HomePanel, HomePanelAnimator, TabButtonsPanelAnimator. Game: GameSceneManager, GameSceneAnimationManager |
| **OnStartMovingBallEvent** | Null | GameSceneAnimationManager, when the intro ends | BallController, ObstacleManager |
| OnScoreChangeEveent | Int (total score this run) | BallController | GameSceneManager, GameOverPanelManager, ObstacleManager |
| **OnGameEndEvent** | Null | BallController, on an obstacle hit | BallController, ObstacleManager, GameSceneAnimationManager, GameOverPanelAnimator |
| OnRestartGameButtonClickEvent | Null | Retry button | GameOverPanelAnimator |
| OnGoMenuButtonClickEvent | Null | Menu button | GameOverPanelAnimator |
| OnSceneMenuAnimationEnd | Null | HomePanelAnimator | HomePanel |
| LoadingEnd | Null | LoadingScreen | NameChecker |
| PanelShowEvent | Int (tab) | TabButton, TabPanel | TabButton, TabPanel, LeaderboardData |
| LeaderBoardPanelShowEvent | Int (tab) | LeaderBoardTabButton, LeaderboardData | LeaderBoardTabButton, LeaderboardData |
| OnLoadingPanelShow / OnDataLoaded | Null | LeaderboardData | LeadeerBoardLoading, LeaderboardUIManager |
| OnButtonClickEvent / OnUiMoveSoundEvent | Null | Buttons (Inspector) | AudioManager |

### Run start and end

- **Start: `OnStartMovingBallEvent`.** Fires on the first run and on every retry.
- **Not `OnStartGameEvent`.** On the first run it fires in the menu, before Scene_Game is loaded, so nothing in Scene_Game hears it.
- **End: `OnGameEndEvent`.** Carries no score. The run's score is the last OnScoreChangeEveent value, or 0 if none was raised.

Values: one star = 1000 points (prefab value). One extra obstacle every 5000 points.

## 3. Saving

`PlayerPrefsSaveService` is an asset in a Resources folder, reached with `PlayerPrefsSaveService.Main`. Every Save call writes PlayerPrefs, calls `PlayerPrefs.Save()`, then rewrites `info.json` in persistentDataPath. Nothing in the game reads `info.json` back.

| Key | Written by | Read by |
|---|---|---|
| PlayerName, FirstLogin | NameChecker | several / NameChecker |
| PlayerScore (the real high score) | GameSceneManager | GameSceneManager, GameOverPanelManager, LeaderboardData |
| PlayerRank | LeaderBoardItem | exporter |
| PlayerHighScore | **nobody** | HomePanel |
| Score | **nobody** | exporter |

## 4. Smallest set of existing files

| Feature | Existing scripts | Existing assets (edited in the Unity Editor) |
|---|---|---|
| Currency | none | Scene_Game or a prefab in it, Prefab_GameOverUI, Prefab_HomePanel |
| Shop | none | Prefab_ShopPanel |
| Themes | none | Prefab_ball, Prefab_Ring |
| Powerups | **BallController.cs** | Scene_Game or Prefab_Ring, Prfab_GameUi (only for an on-screen indicator) |

Traps:

1. BallController treats every trigger that is not tagged `Obsticle` as a star (+1000). Pickups need a check there.
2. A shield must not destroy the obstacle it hits. ObstacleManager keeps it in a list and would then fail on a missing object. Let the ball pass through for a moment instead.
3. BallController saves its colour in `Start` and restores it after death. A theme colour must be set in `Awake`.
4. The ball reacts to any tap, including taps on UI. In-run buttons would also move the ball.
5. Slow motion through `Time.timeScale` must be reset at run end and when leaving to the menu.
6. ObstacleManager.cs is optional: only needed if new obstacles must avoid pickups.

## 5. Bugs

### Clear from the code

1. HomePanel.cs:21 reads `PlayerHighScore`, which is never written. The menu always shows 5000.
2. PlayerDataJsonExporter.cs:22 reads `Score`, which is never written. info.json always says 6000.
3. ObstacleManager.cs:31 `_lastScoreStep` is not reset on Retry. Later runs get no extra obstacles until they pass the earlier best step.
4. GameOverPanelManager.cs:36 only updates when the score changes. A run with 0 stars after a Retry shows the previous run's score.
5. LeaderBoardData.cs:123-128: ranks are one too low, and first place keeps an unrelated number.
6. LeaaderBoardItem.cs:27 saves the rank (plus info.json) on every scroll step while the player's row is in the visible set. Likely stutter on phones.
7. LeaderboardUIManager.cs:97 adds 5 to the start row. Scrolled to the top, the first 5 rows are blank.
8. ObstacleManager.cs:158 never checks the ball's path. New obstacles keep 0.5 units from the collected star (where the ball is), so one can appear just ahead of the ball. If all 50 tries fail, the last position is used anyway.

### Suspected, needs a Play Mode check

9. BallController.cs:95-108: `canMove` stays true for 0.5 s after death, and taps still move the ball. A second hit could raise `OnGameEndEvent` again and pay coins twice.
10. GameOverPanelManager may show the old high score, depending on whether it hears the score event before GameSceneManager saves.

### Checked and ruled out

- Duplicate AudioManager causing null errors: the Editor.log session (Splash, Loading, Menu, Game, Menu) has no exceptions.
- CS0234 errors from com.unity.2d.pixel-perfect: Unity's script updater fixed them and the next build succeeded.

## 6. Android notes

1. No Android package name is stored in ProjectSettings (only a Standalone one). Check it in Player Settings before the first build.
2. Active Input Handling is "Both". Keep it: the ball uses the old `Input` class and the UI uses the new Input System. Unity may warn about this when building for Android.
3. Android is set to IL2CPP, ARM64 only, minimum API 23.

## 7. graphify

- Output: `graphify-out/` (308 nodes, 619 edges, 13 groups). It covers scripts only, not Inspector wiring.
- Health check: 90 links to outside types were not kept, and 65 repeated links were merged.
- A rebuild with Assets/Scripts as the cache root creates `Assets/Scripts/graphify-out`. Delete it, or set the cache root to the project folder.

## Task document (Paeezan, 2026) and design facts

- Shop contents must be configurable through a JSON file. Themes: owning and equipping are separate. Buying without enough coins must fail visibly. The system must be open to later additions.
- Hand-in: git link (no Library/ or Temp/), README.md, architecture note (max 1 page), /ai-log with an index, /demo capture, APK. Meaningful commits are graded.
- The CanvasScaler is 1920x1080, match 0.5, so 1 px in the design = 1 canvas unit in both orientations. The game runs in portrait and landscape.
- TabPanel uses horizontal swipes, so the shop scrolls vertically only.
- Font_Schluber has one letter case and no "/", "(", ")" or "%". Coin, shield, double-score and check icons need small new UI sprites.
- Game colours: buttons #5EC9FF, dark blue #1C4571, active tab #007EBE, star #FE5F97, ball and trail #397FA0, ring and obstacles black, background white.

## Code dictionary run (2026-12-29, test copy, from Scene_Splash)

- Confirmed: home high score shows 5000 with 60000 saved; info.json score always 6000.
- Confirmed: leaderboard ranks one too low (user at index 2020 shows 2020) and the first row keeps its line number from the names file (26, 4630).
- Confirmed: a leaderboard tab pressed during a load lights up but loads nothing. Scrolling to the top starts at row 5 (first row y = -400), so 5 rows are blank.
- Ruled out: errors from duplicate AudioManagers. Only one exists after each scene load. Scene_Menu has none now.
- Before parts 2 and 3: check if RotateLoop is attached anywhere (not in the wiring dump); test the Share button (saved call names an old type, UI.Share.ShareManager); describe the bottom tab buttons as wired in Prefab_TabPanel (move sound), not in the base prefabs (PanelShowEvent).
- Part 4: mark each bug "seen in a test run" or "from reading the code"; note that DefaultSceneLoader uses EditorPrefs, not PlayerPrefs.
- RotateLoop: attached to nothing (no guid match in scenes, prefabs or assets).
- Seen in test: +1 obstacle at 5000 in run 1 (4 to 5), but still 4 at 5000 in run 2 after Retry. A 0-star retry shows the last score (5000) on game over.
- Seen in test: 5 of 31 deaths (no taps) by an obstacle younger than 0.5 s. OnGameEndEvent never fired twice in 31 deaths; no star after death.
- Share button does call ShareManager.ShareButton (old type name in the prefab is harmless). Screenshot step cannot run in batch mode.
- Own bug: Coins text in Prefab_GameOverUI is a child of PlayerName at y -100, so the 1500 px hide offset leaves it on screen at 1440x3120 and up (calculated: centre 3063 of 3120). It is a prefab position fix.
- GameVisualScaleOnLandscape.OnRectTransformDimensionsChange never runs: the object has a plain Transform.
- Seen in test (forced): if OnSceneMenuAnimationEnd fires before Scene_Game is loaded, UnloadSceneAsync refuses (last loaded scene), Scene_Menu stays, and Retry loads a second Scene_Game (2 balls, 2 EventSystems). The menu exit animation is 1 s.
- Seen in test (1080x1920, 15 rows in view): blank rows on top at scroll 1.00 / 0.90 / 0.75 / 0.61 / 0.50 = 5 / 3 / 2 / 1 / 0. Cause: the +5 in LeaderboardUIManager.cs:97.
- Seen in test: name of 3 spaces is saved; character limit 0. Swipe left on the last tab while on Weekly raises Daily.
- Seen in test: pressing Save twice loads the menu only once, with DOTween warnings only.
- By reading: LeaderBoardItem saves PlayerRank on every scroll update of the user row; PlayerPrefsManager.cs:145 deletes the key before checking the value, and line 139 passes the empty edit text instead of the saved number.
- docs/CODE_DICTIONARY.md part 4 is now the main bug list (17 bugs, new numbers). The old numbers in this file are outdated.
- The fixes for bugs 1 to 15 are in scratchpad fix.py, which reads the project scripts and writes only to the test copy. Test run: 0 failures; 0 of 23 deaths by a young obstacle (was 5 of 31); landscape gap 20 degrees (was 6.5).
- Bug 2 needs a ball reference set in Scene_Game. Bug 6 needs OnStartGameEvent set on GameOverPanelManager.
- Bug 8 is not a prefab fix: any text near the screen centre needs more than 1500 px on a 3120 px tall screen.
