using Data;
using DataStructure;
using DG.Tweening;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	public class ShopCard : MonoBehaviour
	{
		[Header("Card")]
		[SerializeField] private GameObject equippedOutline;
		[SerializeField] private TextMeshProUGUI nameText;
		[SerializeField] private TextMeshProUGUI infoText;

		[Header("Powerup")]
		[SerializeField] private GameObject powerupView;
		[SerializeField] private Image powerupIcon;
		[SerializeField] private TextMeshProUGUI countText;

		[Header("Player Theme")]
		[SerializeField] private GameObject playerView;
		[SerializeField] private Image playerBall;
		[SerializeField] private Image[] playerTrail;
		[SerializeField] private Image playerRing;

		[Header("World Theme")]
		[SerializeField] private GameObject worldView;
		[SerializeField] private Image worldRing;
		[SerializeField] private Image[] worldObstacles;
		[SerializeField] private Image worldBall;

		[Header("Button")]
		[SerializeField] private Button button;
		[SerializeField] private Image buttonImage;
		[SerializeField] private TextMeshProUGUI buttonText;
		[SerializeField] private GameObject coinIcon;
		[SerializeField] private GameObject checkIcon;
		[SerializeField] private Sprite raisedSprite;
		[SerializeField] private Sprite flatSprite;

		[Header("Button Colors")]
		[SerializeField] private Color buyColor;
		[SerializeField] private Color tooExpensiveColor;
		[SerializeField] private Color equipColor;
		[SerializeField] private Color equippedColor;
		[SerializeField] private Color textColor;
		[SerializeField] private Color tooExpensiveTextColor;
		[SerializeField] private Color equippedTextColor;

		public string Type { get; private set; }
		public ShopItem Item { get; private set; }

		public void Setup(string type, ShopItem item, Action<ShopCard> onTap)
		{
			Type = type;
			Item = item;
			bool isPowerup = type == ShopSection.Powerup;

			powerupView.SetActive(isPowerup);
			playerView.SetActive(type == ShopSection.Player);
			worldView.SetActive(type == ShopSection.World);

			nameText.text = item.name;
			nameText.alignment = isPowerup ? TextAlignmentOptions.Left : TextAlignmentOptions.Center;
			infoText.gameObject.SetActive(isPowerup);
			if (isPowerup)
			{
				infoText.text = item.text.Replace("{seconds}", item.seconds.ToString("0"));
				powerupIcon.sprite = Resources.Load<Sprite>("ShopIcons/" + item.id);
			}

			button.onClick.AddListener(() => onTap(this));
		}

		public void Refresh(ShopItem playerTheme, ShopItem worldTheme)
		{
			bool isPowerup = Type == ShopSection.Powerup;
			if (isPowerup)
				countText.text = "x" + Shop.Count(Item);
			else
				ShowPreview(playerTheme, worldTheme);

			bool isOwned = !isPowerup && Shop.IsOwned(Item);
			bool isEquipped = Item == playerTheme || Item == worldTheme;
			bool isTooExpensive = !isOwned && Wallet.Coins < Item.price;

			equippedOutline.SetActive(isEquipped);
			coinIcon.SetActive(!isOwned);
			checkIcon.SetActive(isEquipped);
			button.interactable = !isEquipped;
			buttonImage.sprite = isEquipped ? flatSprite : raisedSprite;

			buttonText.text = isEquipped ? "Equipped" : isOwned ? "Equip" : Item.price.ToString();
			buttonText.color = isEquipped ? equippedTextColor : isTooExpensive ? tooExpensiveTextColor : textColor;
			buttonImage.color = isEquipped ? equippedColor
				: isOwned ? equipColor
				: isTooExpensive ? tooExpensiveColor
				: buyColor;
		}

		public void Shake()
		{
			var rect = (RectTransform)button.transform;
			rect.DOKill(true);
			rect.DOShakeAnchorPos(0.4f, new Vector2(12f, 0f), 20, 0f);
		}

		private void ShowPreview(ShopItem playerTheme, ShopItem worldTheme)
		{
			if (Type == ShopSection.Player)
			{
				Paint(playerRing, worldTheme?.ring);
				Paint(playerBall, Item.ball);
				foreach (var dot in playerTrail)
					Paint(dot, Item.trail);
			}
			else
			{
				Paint(worldBall, playerTheme?.ball);
				Paint(worldRing, Item.ring);
				foreach (var obstacle in worldObstacles)
					Paint(obstacle, Item.obstacle);
			}
		}

		private static void Paint(Image image, string hex)
		{
			if (!ColorUtility.TryParseHtmlString(hex, out Color color))
				return;
			color.a = image.color.a;
			image.color = color;
		}
	}
}
