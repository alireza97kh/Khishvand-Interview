using Data;
using UnityEngine;
using ScriptableObjects.GameEvents;

namespace GameCore
{
    public class RunCoinCounter : MonoBehaviour
    {
        [SerializeField] private NullEvent onStartMoving;
        [SerializeField] private IntEvent onScoreChanged;
        [SerializeField] private NullEvent onGameEnded;
        [SerializeField] private IntEvent onCoinsEarned;

        private int _stars;
        private bool _isRunning;

        private void OnEnable()
        {
            onStartMoving.OnEventRaised += StartRun;
            onScoreChanged.OnEventRaised += CountStar;
            onGameEnded.OnEventRaised += EndRun;
        }

        private void OnDisable()
        {
            onStartMoving.OnEventRaised -= StartRun;
            onScoreChanged.OnEventRaised -= CountStar;
            onGameEnded.OnEventRaised -= EndRun;
        }

        private void StartRun()
        {
            _stars = 0;
            _isRunning = true;
        }

        // The score event fires once per star, so counting it keeps coins independent of the score value.
        private void CountStar(int score)
        {
            if (_isRunning)
                _stars++;
        }

        private void EndRun()
        {
            // OnGameEndEvent can fire twice in one death; pay only once.
            if (!_isRunning)
                return;

            _isRunning = false;
            Wallet.Add(_stars);
            onCoinsEarned.Raise(_stars);
        }
    }
}
