using System.Linq;
using DataStructure;
using ScriptableObjects.Services;
using UnityEngine;

namespace Data
{
    public static class Shop
    {
        private const string OwnedKey = "Owned.";
        private const string CountKey = "Count.";
        private const string EquippedKey = "Equipped.";

        private static ShopData _data;

        public static ShopSection[] Sections
        {
            get
            {
                if (_data == null)
                    _data = JsonUtility.FromJson<ShopData>(Resources.Load<TextAsset>("shop").text);
                return _data.sections;
            }
        }

        // Items that cost nothing are owned from the first launch.
        public static bool IsOwned(ShopItem theme)
        {
            return theme.price <= 0 || PlayerPrefsSaveService.Main.LoadInt(OwnedKey + theme.id) == 1;
        }

        public static int Count(ShopItem powerup)
        {
            return PlayerPrefsSaveService.Main.LoadInt(CountKey + powerup.id);
        }

        public static ShopItem Powerup(string id)
        {
            return Sections.Where(s => s.type == ShopSection.Powerup).SelectMany(s => s.items)
                .FirstOrDefault(p => p.id == id);
        }

        public static bool TryUse(ShopItem powerup)
        {
            int count = Count(powerup);
            if (count <= 0)
                return false;
            PlayerPrefsSaveService.Main.SaveInt(CountKey + powerup.id, count - 1);
            return true;
        }

        // Falls back to the first free theme when nothing is saved or the saved theme left the JSON.
        public static ShopItem Equipped(string type)
        {
            var themes = Sections.Where(s => s.type == type).SelectMany(s => s.items).ToArray();
            string id = PlayerPrefsSaveService.Main.LoadString(EquippedKey + type);
            return themes.FirstOrDefault(t => t.id == id && IsOwned(t)) ?? themes.FirstOrDefault(IsOwned);
        }

        public static void Equip(string type, ShopItem theme)
        {
            if (IsOwned(theme))
                PlayerPrefsSaveService.Main.SaveString(EquippedKey + type, theme.id);
        }

        public static bool TryBuy(string type, ShopItem item)
        {
            bool isPowerup = type == ShopSection.Powerup;
            if (!isPowerup && IsOwned(item))
                return false;
            if (!Wallet.TrySpend(item.price))
                return false;

            if (isPowerup)
                PlayerPrefsSaveService.Main.SaveInt(CountKey + item.id, Count(item) + 1);
            else
                PlayerPrefsSaveService.Main.SaveInt(OwnedKey + item.id, 1);
            return true;
        }
    }
}
