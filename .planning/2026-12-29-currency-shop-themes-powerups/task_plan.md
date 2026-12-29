# Task Plan: Currency, Shop, Themes, Powerups (TrickyRing)

## Goal

Add per-run currency, a shop, ball/ring themes and in-run powerups to the existing Unity 6 game with the fewest possible edits to existing files, working in an Android APK.

## Next Step

Currency is done. Wait for the user to check it and choose the next step (shop, with or without new icons, or bug fixes).

## Current Phase

Phase 4

## Ground rules (from the user)

1. Do not rebuild or refactor. Change existing files as little as possible.
2. Never touch Assets/Plugins, Assets/NaughtyAttributes, Assets/TextMesh Pro.
3. Before changing an existing script: say which file, what changes, why. Wait for OK.
4. One step at a time, then stop and wait.
5. Follow existing namespaces, folder layout and event style.
6. Must work in an Android APK, not only the Editor.
7. No git commands. The user commits. Suggesting commit names is fine.
8. If unclear, ask. Do not guess.
9. Short replies: numbered lists, plain language.
10. Keep `ai-log/` updated with the conversation.

## Phases

### Phase 1: Read-through and plan (no code)

- [x] Read all 35 scripts in Assets/Scripts
- [x] Trace Inspector wiring in scenes and prefabs
- [x] Write findings, bug list and touch list
- **Status:** complete

### Phase 2: Decisions and optional bug fixes

- [x] User answers the Key Questions (1-4, see below)
- [x] User approves the shop design draft
- [ ] User picks which bugs to fix, if any
- [ ] Approved fixes made and checked in Play Mode
- **Status:** pending

### Phase 3: Currency per run

- [x] New listener script (RunCoinCounter + Wallet): count stars (not score, so Double Score cannot change coins unless the user wants it), pay once per run, save total
- [x] Coins shown on the game-over panel and in the menu
- [x] Checked: run 1, retry, zero-score run, back to the menu; app restart is left for the user
- **Status:** complete

### Phase 4: Shop

- [ ] Shop contents read from a JSON file (sections, order, items, prices, colours), loaded in a way that works in an APK
- [ ] New shop script in Prefab_ShopPanel (replaces "Coming Soon ..."), portrait and landscape
- [ ] Buy, own, equip, not-enough-coins states saved
- **Status:** pending

### Phase 5: Ball and ring themes

- [ ] New theme script: player theme sets ball and trail, world theme sets ring and obstacles, applied in Awake
- [ ] Theme still correct after death and retry
- **Status:** pending

### Phase 6: In-run powerups

- [ ] BallController.cs edit approved by the user
- [ ] HUD buttons for Shield (one hit) and Double Score (timed), usable only during an active run
- [ ] Unused counts saved
- [ ] Effects always cleared at run end
- **Status:** pending

### Phase 7: Android check and hand-in

- [ ] APK built and installed on a device by the user
- [ ] Save, shop, themes and powerups checked on the device
- [ ] README.md, architecture note (max 1 page), /ai-log with an index of files and tools, /demo screen capture
- [ ] Add the full chat transcript to /ai-log (remove the email first) and PNGs of the shop design, because the design link is private
- **Status:** pending

## Key Questions

1. Answered: 1 coin per star.
2. Answered: colour changes only. Player theme = ball and trail. World theme = ring and obstacles.
3. Answered: exactly two powerups, Shield (one hit) and Double Score (timed). No slow motion.
4. Answered: bought in the shop only, used from HUD buttons during a run.
5. Open: fix the confirmed bugs first, or leave them?
6. Design approved with the draft prices (5, 8, 25, 40, 30, 50) and 10 s Double Score. They stay easy to change in the JSON.
7. Working choice, not confirmed by the user: Double Score does not double coins.
8. Open: may the shop use four small new UI icons (coin, shield, 2x, check)?

## Decisions Made

| Decision | Rationale |
|----------|-----------|
| Hook run start to OnStartMovingBallEvent | OnStartGameEvent misses the first run inside Scene_Game |
| Hook run end to OnGameEndEvent, with a paid-once flag | The event may fire twice in one death |
| Shop goes in Prefab_ShopPanel, no new scene | Scenes load by buildIndex + 1 |

These are proposals until the user approves them.

## Errors Encountered

| Error | Attempt | Resolution |
|-------|---------|------------|
| graphify wrote its cache to Assets/Scripts/graphify-out | 1 | Folder removed before Unity made a .meta |
