# Progress Log

## Session: 2026-12-29

### Phase 1: Read-through and plan (no code)

- **Status:** complete
- Actions taken:
  - Read all 35 scripts (2,456 lines)
  - Resolved Inspector links in scenes and prefabs
  - Checked the user's Editor.log for runtime errors
  - Built the graphify graph for Assets/Scripts
- Files created:
  - `.planning/`, `graphify-out/`, `ai-log/`
- Existing project files changed: none

## Test Results

| Test | Expected | Actual | Status |
|------|----------|--------|--------|
| Game run in Unity by Claude | - | Not done | not run |
| Android build | - | Not done | not run |

## Error Log

| Error | Attempt | Resolution |
|-------|---------|------------|
| graphify cache written inside Assets/Scripts | 1 | Removed |

## 5-Question Reboot Check

| Question | Answer |
|----------|--------|
| Where am I? | Phase 1 done, waiting for the user |
| Where am I going? | Phase 2: decisions and optional bug fixes |
| What's the goal? | Currency, shop, themes, powerups with minimal edits |
| What have I learned? | See findings.md |
| What have I done? | See above |

## 2026-12-29, shop design draft

- Read the task document. User answered Key Questions 1-4.
- Made the design draft with three screens: shop, not enough coins, landscape.
- Checked: looked at the rendered canvas (nothing cut off); ran a script over the buy, equip and not-enough-coins logic of all three screens (passed).
- Not checked: tapping the buttons by hand, and anything in Unity. No Unity file changed.
- Next: wait for approval.

## 2026-12-29, currency

- New: Data/Wallet.cs, GameCore/RunCoinCounter.cs, UI CoinText.cs, OnCoinsEarnedEvent.asset. No existing script changed.
- Objects added: RunCoinCounter in Scene_Game, Coins text in Prefab_GameOverUI and Prefab_HomePanel. Save key: PlayerCoins.
- Tested in a separate copy of the project (Unity 6000.0.58f2, batch Play Mode, own save data): menu, run, double game-over, retry with 0 stars, star touched after death, back to menu. All passed. First tries failed because of test timing, not the coin code.
- Trap: ObstacleManager.OnScoreEvent throws if the score is raised in the first 0.5 s of a run, before the first star exists. Only a test can do that today.
- The Player Name object in Prefab_HomePanel is scaled to 0.61, so child text needs a larger font size.
- Not tested: real app restart, APK.

## 2026-12-29, code dictionary

- User asked for docs/CODE_DICTIONARY.md in 4 parts, waiting for "next" after each. No code changes.
- Part 1 done (14 scripts, event map). Part 2: game scene (10). Part 3: splash, loading, menu, editor (16). Part 4: PlayerPrefs keys and bugs.
- Wiring dump: scratchpad wiring.py and wiring.txt.
- Part 2 done (10 scripts). Next: part 3.
- Part 3 done (16 scripts). A script confirmed all 40 scripts and their methods have entries. Next: part 4, PlayerPrefs keys and bug list.
- Part 4 done. The code dictionary is complete. Waiting for the user: fix bugs (which ones), or build the shop (icons or text only).

## Turn 8: shop (2026-12-29)

- Added: Assets/Data/Resources/shop.json, ShopData.cs, Shop.cs, ShopPanel.cs, ShopSectionView.cs, ShopCard.cs, Prefab_ShopCard, Prefab_ShopSection, OnCoinsSpentEvent, 4 icons.
- Changed with the user's OK: Wallet.cs (TrySpend), CoinText.cs (onCoinsSpent). Also Prefab_HomePanel (one line) and Prefab_ShopPanel (Coming Soon replaced).
- Save keys: Owned.<id>, Count.<id>, Equipped.player, Equipped.world.
- Check: ShopTest in the test copy, 14 of 14 passed on the final files. Screens 1080x1920, 1080x2400, 1920x1080, 2400x1080, 1536x2048, 2048x1536.
- Not checked: real touch, a real app restart, an APK. Buying and equipping has no effect in a run yet.
- On tablets in portrait the list scrolls, so a sideways swipe on the cards does not change the tab there.

## Turn 9: themes in the game (2026-12-29)

- Added: ThemePart.cs, ThemeColor.cs (colours in Awake, before BallController.Start stores its first colour).
- Changed: Prefab_ball (3 components, ball sorting order 0 to 1), Prefab_Ring, Prefab_Obsticle. No existing script changed.
- Check: ThemeTest in the test copy, all passed on the final files (first launch, ember + navy, star, death + Retry, forest + copper).
- Not checked: a phone or an APK.

## Turn 10: powerups (2026-12-29)

- Added: PowerupController.cs (on Powerups in Prfab_GameUi), PowerupButton.cs, Shield child in Prefab_ball.
- Changed with the user's OK: BallController.cs (4 places), Shop.cs (Powerup, TryUse). Scene_Game: BallController.powerups and PowerupController.shieldVisual links.
- Check: PowerTest in the test copy, 20 of 20 passed twice on the final files. An earlier run failed 5 checks: no obstacle was met in 12 s; the test now logs sides and moves the ball if its side is empty.
- Not checked: a real tap (Input.GetMouseButtonDown cannot be faked in the test; the button-area check itself is tested), a phone, an APK.
- Double Score doubles score, not coins. Obstacles are added every 5000 points, so they come sooner while it is on.

## Turn 11: Android build and hand-in files (2026-12-29)

- APK: built from the test copy with the same Assets, Packages and ProjectSettings as the project. IL2CPP, arm64-v8a, min API 23, debug key, package com.DefaultCompany.TrickyRing. shop.json and icons are inside.
- Check: SplashTest in the editor, 8 of 8 passed (Splash, name, menu, buy, equip, run, shield, back to menu).
- Not checked: any phone, real taps, a real app restart. Unity warns that Active Input Handling "Both" is not supported on Android; this is the base game's setting.
- Added: README.md, docs/ARCHITECTURE.md, ai-log/README.md, ai-log/2026-12-29-session-01-full.md, ai-log/images/.
