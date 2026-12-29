using Data;
using DataStructure;
using DG.Tweening;
using ScriptableObjects.GameEvents;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	public class ShopPanel : MonoBehaviour
	{
		[SerializeField] private NullEvent onCoinsSpent;

		[Header("Header")]
		[SerializeField] private GameObject title;
		[SerializeField] private Image messageBox;
		[SerializeField] private TextMeshProUGUI messageText;
		[SerializeField] private RectTransform coinBox;
		[SerializeField] private TextMeshProUGUI coinText;

		[Header("List")]
		[SerializeField] private Transform scrollContent;
		[SerializeField] private ShopSectionView sectionPrefab;

		[Header("Settings")]
		[SerializeField] private float messageDuration = 2.6f;
		[SerializeField] private Color normalColor;
		[SerializeField] private Color errorColor;

		private readonly List<ShopSectionView> _sections = new List<ShopSectionView>();
		private Tween _hideMessage;

		private void Start()
		{
			foreach (var section in Shop.Sections)
			{
				var view = Instantiate(sectionPrefab, scrollContent);
				view.Setup(section, OnCardTapped);
				_sections.Add(view);
			}

			HideMessage();
			Refresh();
		}

		private void OnDestroy()
		{
			_hideMessage?.Kill();
		}

		private void OnCardTapped(ShopCard card)
		{
			var item = card.Item;
			bool isPowerup = card.Type == ShopSection.Powerup;

			if (!isPowerup && Shop.IsOwned(item))
			{
				Shop.Equip(card.Type, item);
				HideMessage();
			}
			else if (Shop.TryBuy(card.Type, item))
			{
				onCoinsSpent.Raise();
				ShowMessage(isPowerup
					? item.name + " added. You have " + Shop.Count(item)
					: item.name + " unlocked. Tap Equip", normalColor);
			}
			else
			{
				ShowMessage("Not enough coins. Need " + (item.price - Wallet.Coins) + " more", errorColor);
				coinBox.DOKill(true);
				coinBox.DOShakeAnchorPos(0.4f, new Vector2(12f, 0f), 20, 0f);
				card.Shake();
			}

			Refresh();
		}

		private void Refresh()
		{
			coinText.text = Wallet.Coins.ToString();
			var playerTheme = Shop.Equipped(ShopSection.Player);
			var worldTheme = Shop.Equipped(ShopSection.World);
			foreach (var section in _sections)
				foreach (var card in section.Cards)
					card.Refresh(playerTheme, worldTheme);
		}

		private void ShowMessage(string message, Color color)
		{
			title.SetActive(false);
			messageBox.gameObject.SetActive(true);
			messageBox.color = color;
			messageText.text = message;
			coinText.color = color;

			_hideMessage?.Kill();
			_hideMessage = DOVirtual.DelayedCall(messageDuration, HideMessage);
		}

		private void HideMessage()
		{
			title.SetActive(true);
			messageBox.gameObject.SetActive(false);
			coinText.color = normalColor;
		}
	}
}
