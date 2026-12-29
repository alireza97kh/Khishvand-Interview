using DataStructure;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace UI
{
	public class ShopSectionView : MonoBehaviour
	{
		[SerializeField] private TextMeshProUGUI titleText;
		[SerializeField] private TextMeshProUGUI hintText;
		[SerializeField] private Transform content;
		[SerializeField] private ShopCard cardPrefab;
		private readonly List<ShopCard> _cards = new List<ShopCard>();

		public IReadOnlyList<ShopCard> Cards => _cards;

		public void Setup(ShopSection section, Action<ShopCard> onTap)
		{
			titleText.text = section.title;
			hintText.text = section.hint;
			foreach (var item in section.items)
			{
				var card = Instantiate(cardPrefab, content);
				card.Setup(section.type, item, onTap);
				_cards.Add(card);
			}
		}
	}
}
