namespace DataStructure
{
    // These classes mirror Assets/Data/Resources/shop.json.
    [System.Serializable]
    public class ShopData
    {
        public ShopSection[] sections;
    }

    [System.Serializable]
    public class ShopSection
    {
        public const string Powerup = "powerup";
        public const string Player = "player";
        public const string World = "world";

        public string type;
        public string title;
        public string hint;
        public ShopItem[] items;
    }

    [System.Serializable]
    public class ShopItem
    {
        public string id;
        public string name;
        public string text;
        public int price;

        // Powerups
        public float seconds;

        // Player themes
        public string ball;
        public string trail;

        // World themes
        public string ring;
        public string obstacle;
    }
}
