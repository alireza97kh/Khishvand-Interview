using Data;
using ScriptableObjects.GameEvents;
using TMPro;
using UnityEngine;

namespace UI
{
    public class CoinText : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI coinText;
        [SerializeField] private IntEvent onCoinsEarned;
        [Tooltip("Only needed in the menu, where the shop is.")]
        [SerializeField] private NullEvent onCoinsSpent;

        private void OnEnable()
        {
            onCoinsEarned.OnEventRaised += ShowEarned;
            if (onCoinsSpent) onCoinsSpent.OnEventRaised += ShowTotal;
            ShowTotal();
        }

        private void OnDisable()
        {
            onCoinsEarned.OnEventRaised -= ShowEarned;
            if (onCoinsSpent) onCoinsSpent.OnEventRaised -= ShowTotal;
        }

        private void ShowTotal()
        {
            coinText.text = "Coins : " + Wallet.Coins;
        }

        private void ShowEarned(int earned)
        {
            coinText.text = "Coins : " + Wallet.Coins + "  +" + earned;
        }
    }
}
