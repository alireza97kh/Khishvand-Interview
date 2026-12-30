# Task Plan: Currency, Shop, Themes, Powerups (TrickyRing)

## Goal

Add per-run currency, a shop, ball/ring themes and in-run powerups to the existing Unity 6 game with the fewest possible edits to existing files, working in an Android APK.

## Next Step

Wait for the user: they test Builds/TrickyRing.apk on a phone, record demo/demo.mp4, commit and hand in. Fix only what the phone test shows. Do not fix or offer the known bugs.

## Current Phase

Phase 7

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

### Phase 2: Decisions

- [x] User answers the Key Questions (1-4, see below)
- [x] User approves the shop design draft
- **Status:** complete

Skipped on purpose (user, 2026-12-29): the bugs in docs/CODE_DICTIONARY.md stay unfixed, because the interviewers may ask the user to fix them live.

### Phase 3: Currency per run

- [x] New listener script (RunCoinCounter + Wallet): count stars (not score, so Double Score cannot change coins unless the user wants it), pay once per run, save total
- [x] Coins shown on the game-over panel and in the menu
- [x] Checked: run 1, retry, zero-score run, back to the menu; app restart is left for the user
- **Status:** complete

### Phase 4: Shop

- [x] Shop contents read from a JSON file (sections, order, items, prices, colours), loaded in a way that works in an APK
- [x] New shop script in Prefab_ShopPanel (replaces "Coming Soon ..."), portrait and landscape
- [x] Buy, own, equip, not-enough-coins states saved
- **Status:** complete

### Phase 5: Ball and ring themes

- [x] New theme script: player theme sets ball and trail, world theme sets ring and obstacles, applied in Awake
- [x] Theme still correct after death and retry
- **Status:** complete

### Phase 6: In-run powerups

- [x] BallController.cs edit approved by the user
- [x] HUD buttons for Shield (one hit) and Double Score (timed), usable only during an active run
- [x] Unused counts saved
- [x] Effects always cleared at run end
- **Status:** complete

### Phase 7: Android check and hand-in

- [x] APK built (Builds/TrickyRing.apk, ignored by git)
- [x] README.md, architecture note (max 1 page), /ai-log with index, full chat and design image
- [ ] APK installed and tried on a phone by the user (taps, save after closing the app)
- [ ] /demo screen capture recorded by the user
- **Status:** in_progress

## Key Questions

1. Answered: 1 coin per star.
2. Answered: colour changes only. Player theme = ball and trail. World theme = ring and obstacles.
3. Answered: exactly two powerups, Shield (one hit) and Double Score (timed). No slow motion.
4. Answered: bought in the shop only, used from HUD buttons during a run.
5. Answered: no bugs. They stay for the live interview.
6. Design approved with the draft prices (5, 8, 25, 40, 30, 50) and 10 s Double Score. They stay easy to change in the JSON.
7. Working choice, not confirmed by the user: Double Score does not double coins.
8. Answered: yes, four new icons.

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
