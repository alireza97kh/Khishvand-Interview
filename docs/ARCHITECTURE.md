# Architecture note

The new features follow the style of the base game: small components, ScriptableObject events between systems, and `PlayerPrefsSaveService` for saving.

## Parts

| Part | Scripts | Job |
|---|---|---|
| Data | `ShopData`, `Shop`, `Wallet` | Read `shop.json`; the only code that changes coins, owned themes, equipped themes and powerup counts |
| Coins | `RunCoinCounter`, `CoinText` | Count stars in a run, pay once at the end, show the total |
| Shop page | `ShopPanel`, `ShopSectionView`, `ShopCard` | Build the page from the data and show messages |
| Themes | `ThemeColor` | Colours one ball, trail, ring or obstacle |
| Powerups | `PowerupController`, `PowerupButton` | Know what is active in this run; show the buttons |

## How a run works

1. `OnStartMovingBallEvent` starts the run: the coin counter resets and the powerup buttons appear.
2. `OnScoreChangeEveent` is raised once per star, so the counter adds one coin.
3. `BallController` asks `PowerupController` three things: is this tap on a button, can the shield block this hit, and is the score doubled.
4. `OnGameEndEvent` ends the run: coins are paid, active powerups are cleared and the buttons are hidden. This event can fire twice for one death, so both listeners are safe to call twice.

## How the shop works

`ShopCard` tells `ShopPanel` about a tap. `ShopPanel` calls `Shop.TryBuy` or `Shop.Equip`, then refreshes all cards. `Shop.TryBuy` takes the coins through `Wallet.TrySpend`, which refuses if there are too few. After a purchase, `OnCoinsSpentEvent` updates the coin text in the menu.

## Saved keys

| Key | Value |
|---|---|
| `PlayerCoins` | Coins |
| `Owned.<id>` | 1 if the theme was bought |
| `Equipped.player`, `Equipped.world` | Id of the equipped theme |
| `Count.<id>` | Unused powerups |

If an equipped theme is later removed from the JSON, the game uses the first theme the player owns.

## Choices

- **JSON in `Resources`:** it is packed into the APK and loads without file access or waiting. The cost is that changing prices needs a new build.
- **Colours set in `Awake`:** `BallController` remembers its first colour in `Start` and restores it after a death, so the theme also survives Retry.
- **Static `Shop` and `Wallet`:** the menu and the game scene need the same data and neither needs a scene object for it.
- **One controller for powerup effects:** two powerups do not justify a plugin system. With many more, each effect should become its own class.

## AI use

Claude Code was used for planning, code, tests and documents. All prompts and chats are in `/ai-log`.
