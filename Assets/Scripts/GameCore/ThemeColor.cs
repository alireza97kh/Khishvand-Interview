using Data;
using DataStructure;
using Enums;
using UnityEngine;

namespace GameCore
{
    // Gives this sprite or particle system its colour from the equipped theme.
    public class ThemeColor : MonoBehaviour
    {
        [SerializeField] private ThemePart part;

        // Awake, because BallController stores its first colour in Start and restores it after each death.
        private void Awake()
        {
            bool isPlayerPart = part == ThemePart.Ball || part == ThemePart.Trail;
            var theme = Shop.Equipped(isPlayerPart ? ShopSection.Player : ShopSection.World);
            if (theme == null || !ColorUtility.TryParseHtmlString(HexOf(theme), out Color color))
                return;

            if (TryGetComponent(out SpriteRenderer sprite))
                sprite.color = color;

            if (TryGetComponent(out ParticleSystem particles))
            {
                var main = particles.main;
                main.startColor = color;
            }
        }

        private string HexOf(ShopItem theme)
        {
            switch (part)
            {
                case ThemePart.Ball: return theme.ball;
                case ThemePart.Trail: return theme.trail;
                case ThemePart.Ring: return theme.ring;
                default: return theme.obstacle;
            }
        }
    }
}
