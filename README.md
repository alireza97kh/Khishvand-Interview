# TrickyRing: coins, shop, themes and powerups

A ball runs around a ring. Tap to switch between the outer and the inner lane, collect stars and avoid the obstacles. This version adds coins, a shop, colour themes and two powerups to the base game.

## Open and play

1. Open the project with Unity **6000.0.58f2**.
2. Open `Assets/Scenes/Scene_Splash.unity` and press Play.
3. On the first launch, enter a name.

The game works in portrait and landscape. The Android build needs Android 6.0 or newer and a 64-bit ARM phone.

## What I added

1. **Coins:** each star is worth 1 coin. Coins are paid when the run ends and shown on the game-over screen and in the menu.
2. **Shop:** replaces "Coming Soon" and sells 2 powerups, 3 player themes and 3 world themes. One theme of each kind is free.
   - Buying a theme unlocks it. Equipping is a second tap, and one player theme and one world theme are equipped at a time.
   - Without enough coins, a red message says how many are missing and the button shakes.
3. **Themes:** a player theme colours the ball and its trail. A world theme colours the ring and the obstacles.
4. **Powerups:** bought in the shop and used with the two buttons in the bottom corners, only during a run.
   - **Shield** blocks one hit. The obstacle that was hit fades and becomes harmless.
   - **Double Score** doubles the points of each star for 10 seconds.
5. **Saving:** coins, owned themes, equipped themes and powerup counts are saved as soon as they change.

## Change the shop

Everything the shop sells is in [`Assets/Data/Resources/shop.json`](Assets/Data/Resources/shop.json): section order, titles, items, prices, colours and the Double Score time.

- **New theme:** add an item with a new `id`. No code is needed.
- **Free item:** set `price` to 0. A free theme is owned from the start.
- **New powerup:** add the item, an icon named after its `id` in `Assets/Sprite/Sprite_UI/Resources/ShopIcons`, a button in `Prfab_GameUi`, and its effect in `PowerupController`.

Do not change the `id` of an item that players may already own, because the save uses it.

## Decisions

1. **Few changes to the base game.** For these features, only one original script was changed: `BallController`, in four small places. The rest is new scripts, prefabs and links in the Inspector.
2. **Coins count stars, not score,** so Double Score does not double coins.
3. **A powerup is used up when it is activated,** even if the run ends before it helps.
4. **Double Score also brings new obstacles sooner,** because the base game adds them by score.

## Known limits

- Bugs that were already in the base game were left as they are. They are listed in part 4 of [`docs/CODE_DICTIONARY.md`](docs/CODE_DICTIONARY.md).
- Saves are plain `PlayerPrefs`, as in the base game, so they are not protected against cheating.
- On tablets in portrait the shop scrolls. There, change tabs with the tab buttons, not by swiping on the cards.

## Where to find things

| Path | What |
|---|---|
| [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md) | Architecture note (1 page) |
| [`docs/CODE_DICTIONARY.md`](docs/CODE_DICTIONARY.md) | Notes on the scripts as they were before the shop |
| [`ai-log/`](ai-log/README.md) | All AI prompts and chats, with an index |
| `demo/` | Short screen capture of the game |
