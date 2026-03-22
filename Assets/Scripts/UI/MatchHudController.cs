using InTheCage.Combat;
using InTheCage.GameFlow;
using UnityEngine;
using UnityEngine.UI;

namespace InTheCage.UI
{
    public class MatchHudController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private FightGameFlowController gameFlowController;
        [SerializeField] private FighterRuntime playerRuntime;
        [SerializeField] private FighterRuntime opponentRuntime;
        [SerializeField] private FighterCombatStateMachine playerCombat;
        [SerializeField] private FighterCombatStateMachine opponentCombat;

        [Header("Bars")]
        [SerializeField] private Image playerHpFill;
        [SerializeField] private Image opponentHpFill;
        [SerializeField] private Text timerText;
        [SerializeField] private Text resultText;

        [Header("Direction UI")]
        [SerializeField] private DirectionIndicatorUI playerDirectionIndicator;
        [SerializeField] private DirectionIndicatorUI opponentDirectionIndicator;

        private void OnEnable()
        {
            if (playerRuntime != null)
            {
                playerRuntime.OnHpChanged += HandlePlayerHpChanged;
            }

            if (opponentRuntime != null)
            {
                opponentRuntime.OnHpChanged += HandleOpponentHpChanged;
            }

            if (gameFlowController != null)
            {
                gameFlowController.OnTimerChanged += HandleTimerChanged;
                gameFlowController.OnMatchEnded += HandleMatchEnded;
            }
        }

        private void OnDisable()
        {
            if (playerRuntime != null)
            {
                playerRuntime.OnHpChanged -= HandlePlayerHpChanged;
            }

            if (opponentRuntime != null)
            {
                opponentRuntime.OnHpChanged -= HandleOpponentHpChanged;
            }

            if (gameFlowController != null)
            {
                gameFlowController.OnTimerChanged -= HandleTimerChanged;
                gameFlowController.OnMatchEnded -= HandleMatchEnded;
            }
        }

        private void Update()
        {
            if (playerDirectionIndicator != null && playerCombat != null)
            {
                playerDirectionIndicator.SetDirection(playerCombat.AimDirection);
                playerDirectionIndicator.SetThickness(playerCombat.CurrentMode == CombatMode.Defense ? 1f : 0.25f);
            }

            if (opponentDirectionIndicator != null && opponentCombat != null)
            {
                opponentDirectionIndicator.SetDirection(opponentCombat.AimDirection);
                opponentDirectionIndicator.SetThickness(opponentCombat.CurrentMode == CombatMode.Defense ? 1f : 0.25f);
            }
        }

        private void HandlePlayerHpChanged(int current, int max)
        {
            if (playerHpFill != null && max > 0)
            {
                playerHpFill.fillAmount = (float)current / max;
            }
        }

        private void HandleOpponentHpChanged(int current, int max)
        {
            if (opponentHpFill != null && max > 0)
            {
                opponentHpFill.fillAmount = (float)current / max;
            }
        }

        private void HandleTimerChanged(float remaining)
        {
            if (timerText == null)
            {
                return;
            }

            int seconds = Mathf.CeilToInt(remaining);
            timerText.text = seconds.ToString("00");
        }

        private void HandleMatchEnded(MatchWinner winner)
        {
            if (resultText == null)
            {
                return;
            }

            if (winner == MatchWinner.Player)
            {
                resultText.text = "WIN";
            }
            else if (winner == MatchWinner.Opponent)
            {
                resultText.text = "LOSE";
            }
            else
            {
                resultText.text = "DRAW";
            }
        }
    }
}

