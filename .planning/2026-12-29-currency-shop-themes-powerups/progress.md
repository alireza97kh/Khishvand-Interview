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
