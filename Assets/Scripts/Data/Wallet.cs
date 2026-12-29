using ScriptableObjects.Services;

namespace Data
{
    public static class Wallet
    {
        private const string CoinsKey = "PlayerCoins";

        public static int Coins => PlayerPrefsSaveService.Main.LoadInt(CoinsKey);

        public static void Add(int amount)
        {
            if (amount > 0)
                PlayerPrefsSaveService.Main.SaveInt(CoinsKey, Coins + amount);
        }

        public static bool TrySpend(int amount)
        {
            if (amount < 0 || amount > Coins)
                return false;
            PlayerPrefsSaveService.Main.SaveInt(CoinsKey, Coins - amount);
            return true;
        }
    }
}
