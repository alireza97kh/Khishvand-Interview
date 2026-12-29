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

        private void OnEnable()
        {
            onCoinsEarned.OnEventRaised += ShowEarned;
            coinText.text = "Coins : " + Wallet.Coins;
        }

        private void OnDisable()
        {
            onCoinsEarned.OnEventRaised -= ShowEarned;
        }

        private void ShowEarned(int earned)
        {
            coinText.text = "Coins : " + Wallet.Coins + "  +" + earned;
        }
    }
}
