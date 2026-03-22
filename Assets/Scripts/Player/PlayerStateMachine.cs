using System;
using UnityEngine;

namespace InTheCage.ActionPrototype.Player
{
    public enum PlayerStateType
    {
        Idle,
        Move,
        Attack,
        Dodge,
        Guard,
        Hit,
        Dead
    }

    public class PlayerStateMachine : MonoBehaviour
    {
        public PlayerStateType CurrentState { get; private set; } = PlayerStateType.Idle;
        public event Action<PlayerStateType> OnStateChanged;

        public void SetState(PlayerStateType nextState)
        {
            if (CurrentState == nextState)
            {
                return;
            }

            CurrentState = nextState;
            OnStateChanged?.Invoke(nextState);
        }

        public bool IsBusy()
        {
            return CurrentState == PlayerStateType.Attack
                || CurrentState == PlayerStateType.Dodge
                || CurrentState == PlayerStateType.Hit
                || CurrentState == PlayerStateType.Dead;
        }
    }
}

