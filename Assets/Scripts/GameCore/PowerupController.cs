using Data;
using ScriptableObjects.GameEvents;
using UI;
using UnityEngine;

namespace GameCore
{
    // Knows which powerups are active. They can only be used during a run and end with it.
    public class PowerupController : MonoBehaviour
    {
        [SerializeField] private NullEvent onStartMoving;
        [SerializeField] private NullEvent onGameEnded;

        [SerializeField] private CanvasGroup buttons;
        [SerializeField] private PowerupButton shieldButton;
        [SerializeField] private PowerupButton doubleScoreButton;

        [Tooltip("Shown around the ball while the shield is on.")]
        [SerializeField] private GameObject shieldVisual;
        [SerializeField] private float blockedObstacleAlpha = 0.25f;

        private bool _isRunning;
        private bool _hasShield;
        private float _doubleScoreTimeLeft;

        public int ScoreMultiplier => _doubleScoreTimeLeft > 0f ? 2 : 1;

        private void Awake()
        {
            SetRunning(false);
        }

        private void OnEnable()
        {
            onStartMoving.OnEventRaised += StartRun;
            onGameEnded.OnEventRaised += EndRun;
            shieldButton.Clicked += UseShield;
            doubleScoreButton.Clicked += UseDoubleScore;
        }

        private void OnDisable()
        {
            onStartMoving.OnEventRaised -= StartRun;
            onGameEnded.OnEventRaised -= EndRun;
            shieldButton.Clicked -= UseShield;
            doubleScoreButton.Clicked -= UseDoubleScore;
        }

        private void Update()
        {
            if (_doubleScoreTimeLeft <= 0f)
                return;

            _doubleScoreTimeLeft -= Time.deltaTime;
            RefreshButtons();
        }

        // A tap on a usable button must not also move the ball.
        public bool IsTapOnButton(Vector2 screenPoint)
        {
            return _isRunning && (shieldButton.CatchesTap(screenPoint) || doubleScoreButton.CatchesTap(screenPoint));
        }

        // The blocked obstacle fades and turns harmless, so the ball cannot hit it again on the next lap.
        public bool TryBlockHit(Collider2D obstacle)
        {
            if (!_hasShield)
                return false;

            SetShield(false);
            obstacle.enabled = false;
            if (obstacle.TryGetComponent(out SpriteRenderer sprite))
            {
                Color color = sprite.color;
                color.a = blockedObstacleAlpha;
                sprite.color = color;
            }
            return true;
        }

        private void UseShield()
        {
            if (_isRunning && !_hasShield && Shop.TryUse(shieldButton.Item))
                SetShield(true);
        }

        private void UseDoubleScore()
        {
            if (!_isRunning || _doubleScoreTimeLeft > 0f || !Shop.TryUse(doubleScoreButton.Item))
                return;

            _doubleScoreTimeLeft = doubleScoreButton.Item.seconds;
            RefreshButtons();
        }

        private void StartRun()
        {
            SetRunning(true);
        }

        private void EndRun()
        {
            SetRunning(false);
        }

        private void SetRunning(bool isRunning)
        {
            _isRunning = isRunning;
            _doubleScoreTimeLeft = 0f;
            buttons.alpha = isRunning ? 1f : 0f;
            buttons.blocksRaycasts = isRunning;
            SetShield(false);
        }

        private void SetShield(bool isOn)
        {
            _hasShield = isOn;
            shieldVisual.SetActive(isOn);
            RefreshButtons();
        }

        private void RefreshButtons()
        {
            shieldButton.Refresh(_hasShield, "On");
            doubleScoreButton.Refresh(_doubleScoreTimeLeft > 0f, Mathf.CeilToInt(_doubleScoreTimeLeft).ToString());
        }
    }
}
