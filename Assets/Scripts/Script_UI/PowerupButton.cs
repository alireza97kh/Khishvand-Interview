using System;
using Data;
using DataStructure;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class PowerupButton : MonoBehaviour
    {
        [Tooltip("The id of the powerup in shop.json.")]
        [SerializeField] private string powerupId;

        [SerializeField] private Button button;
        [SerializeField] private Image buttonImage;
        [SerializeField] private TextMeshProUGUI label;
        [SerializeField] private Sprite raisedSprite;
        [SerializeField] private Sprite flatSprite;

        [Header("Colors")]
        [SerializeField] private Color usableColor;
        [SerializeField] private Color activeColor;
        [SerializeField] private Color emptyColor;
        [SerializeField] private Color usableTextColor;
        [SerializeField] private Color activeTextColor;
        [SerializeField] private Color emptyTextColor;

        private bool _isActive;
        private ShopItem _item;

        public event Action Clicked;

        public ShopItem Item => _item ??= Shop.Powerup(powerupId);

        private void OnEnable()
        {
            button.onClick.AddListener(OnClick);
        }

        private void OnDisable()
        {
            button.onClick.RemoveListener(OnClick);
        }

        private void OnClick()
        {
            Clicked?.Invoke();
        }

        public bool CatchesTap(Vector2 screenPoint)
        {
            return (button.interactable || _isActive)
                   && RectTransformUtility.RectangleContainsScreenPoint((RectTransform)transform, screenPoint);
        }

        public void Refresh(bool isActive, string activeText)
        {
            // A powerup that was taken out of shop.json has no button.
            gameObject.SetActive(Item != null);
            if (Item == null)
                return;

            _isActive = isActive;
            int count = Shop.Count(Item);
            bool isUsable = !isActive && count > 0;

            button.interactable = isUsable;
            buttonImage.sprite = isActive ? flatSprite : raisedSprite;
            buttonImage.color = isActive ? activeColor : isUsable ? usableColor : emptyColor;
            label.text = isActive ? activeText : "x" + count;
            label.color = isActive ? activeTextColor : isUsable ? usableTextColor : emptyTextColor;
        }
    }
}
