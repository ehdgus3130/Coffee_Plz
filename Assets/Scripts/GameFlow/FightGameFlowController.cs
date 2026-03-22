using System;
using InTheCage.Combat;
using InTheCage.Core;
using InTheCage.Tutorial;
using UnityEngine;

namespace InTheCage.GameFlow
{
    public enum MatchFlowState
    {
        Boot,
        Tutorial,
        PvEPractice,
        PvPMatch,
        Result
    }

    public enum MatchWinner
    {
        None,
        Player,
        Opponent
    }

    public class FightGameFlowController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private FighterRuntime playerRuntime;
        [SerializeField] private FighterRuntime opponentRuntime;
        [SerializeField] private TutorialFlowController tutorialController;

        [Header("Round Rules")]
        [SerializeField] private float roundDurationSeconds = 60f;
        [SerializeField] private bool skipTutorial;
        [SerializeField] private int winExpReward = 25;
        [SerializeField] private int loseExpPenalty = 10;

        public MatchFlowState CurrentFlowState { get; private set; }
        public float RemainingTime { get; private set; }
        public MatchWinner LastWinner { get; private set; } = MatchWinner.None;

        public event Action<MatchFlowState> OnFlowStateChanged;
        public event Action<float> OnTimerChanged;
        public event Action<MatchWinner> OnMatchEnded;

        private readonly StateMachine _stateMachine = new StateMachine();

        private IState _bootState;
        private IState _tutorialState;
        private IState _pveState;
        private IState _pvpState;
        private IState _resultState;

        private void Awake()
        {
            _bootState = new DelegatedState(
                onEnter: EnterBoot,
                onTick: null,
                onExit: null);

            _tutorialState = new DelegatedState(
                onEnter: EnterTutorial,
                onTick: TickTutorial,
                onExit: null);

            _pveState = new DelegatedState(
                onEnter: () => StartRound(MatchFlowState.PvEPractice),
                onTick: TickRound,
                onExit: null);

            _pvpState = new DelegatedState(
                onEnter: () => StartRound(MatchFlowState.PvPMatch),
                onTick: TickRound,
                onExit: null);

            _resultState = new DelegatedState(
                onEnter: EnterResult,
                onTick: null,
                onExit: null);
        }

        private void Start()
        {
            _stateMachine.ChangeState(_bootState);
        }

        private void Update()
        {
            _stateMachine.Tick(Time.deltaTime);
        }

        public void StartPvPRematch()
        {
            if (CurrentFlowState != MatchFlowState.Result)
            {
                return;
            }

            _stateMachine.ChangeState(_pvpState);
        }

        private void EnterBoot()
        {
            SetFlowState(MatchFlowState.Boot);

            if (playerRuntime != null)
            {
                playerRuntime.ResetForRound();
            }

            if (opponentRuntime != null)
            {
                opponentRuntime.ResetForRound();
            }

            _stateMachine.ChangeState(skipTutorial ? _pveState : _tutorialState);
        }

        private void EnterTutorial()
        {
            SetFlowState(MatchFlowState.Tutorial);

            if (tutorialController == null)
            {
                _stateMachine.ChangeState(_pveState);
                return;
            }

            tutorialController.Begin();
            tutorialController.OnCompleted -= HandleTutorialCompleted;
            tutorialController.OnCompleted += HandleTutorialCompleted;
        }

        private void TickTutorial(float deltaTime)
        {
            tutorialController?.Tick(deltaTime);
        }

        private void HandleTutorialCompleted()
        {
            tutorialController.OnCompleted -= HandleTutorialCompleted;
            _stateMachine.ChangeState(_pveState);
        }

        private void StartRound(MatchFlowState flowState)
        {
            SetFlowState(flowState);
            LastWinner = MatchWinner.None;
            RemainingTime = roundDurationSeconds;
            OnTimerChanged?.Invoke(RemainingTime);

            playerRuntime?.ResetForRound();
            opponentRuntime?.ResetForRound();
        }

        private void TickRound(float deltaTime)
        {
            RemainingTime = Mathf.Max(0f, RemainingTime - deltaTime);
            OnTimerChanged?.Invoke(RemainingTime);

            if (HasRoundEnded())
            {
                ResolveWinner();
                _stateMachine.ChangeState(CurrentFlowState == MatchFlowState.PvEPractice ? _pvpState : _resultState);
            }
        }

        private bool HasRoundEnded()
        {
            if (playerRuntime == null || opponentRuntime == null)
            {
                return false;
            }

            return RemainingTime <= 0f || playerRuntime.IsDead || opponentRuntime.IsDead;
        }

        private void ResolveWinner()
        {
            if (playerRuntime == null || opponentRuntime == null)
            {
                LastWinner = MatchWinner.None;
                return;
            }

            if (playerRuntime.IsDead && !opponentRuntime.IsDead)
            {
                LastWinner = MatchWinner.Opponent;
            }
            else if (opponentRuntime.IsDead && !playerRuntime.IsDead)
            {
                LastWinner = MatchWinner.Player;
            }
            else if (playerRuntime.CurrentHp > opponentRuntime.CurrentHp)
            {
                LastWinner = MatchWinner.Player;
            }
            else if (opponentRuntime.CurrentHp > playerRuntime.CurrentHp)
            {
                LastWinner = MatchWinner.Opponent;
            }
            else
            {
                LastWinner = MatchWinner.None;
            }
        }

        private void EnterResult()
        {
            SetFlowState(MatchFlowState.Result);

            if (LastWinner == MatchWinner.Player)
            {
                playerRuntime?.AddExperience(winExpReward);
                opponentRuntime?.ApplyDefeatPenalty(loseExpPenalty);
            }
            else if (LastWinner == MatchWinner.Opponent)
            {
                opponentRuntime?.AddExperience(winExpReward);
                playerRuntime?.ApplyDefeatPenalty(loseExpPenalty);
            }

            OnMatchEnded?.Invoke(LastWinner);
        }

        private void SetFlowState(MatchFlowState state)
        {
            CurrentFlowState = state;
            OnFlowStateChanged?.Invoke(state);
        }

        private class DelegatedState : IState
        {
            private readonly Action _onEnter;
            private readonly Action<float> _onTick;
            private readonly Action _onExit;

            public DelegatedState(Action onEnter, Action<float> onTick, Action onExit)
            {
                _onEnter = onEnter;
                _onTick = onTick;
                _onExit = onExit;
            }

            public void Enter()
            {
                _onEnter?.Invoke();
            }

            public void Tick(float deltaTime)
            {
                _onTick?.Invoke(deltaTime);
            }

            public void Exit()
            {
                _onExit?.Invoke();
            }
        }
    }
}

