using System;
using UnityEngine;

namespace InTheCage.ActionPrototype.Enemy
{
    public enum EnemyStateType
    {
        Idle,
        Chase,
        Attack,
        Stagger,
        Dead
    }

    public class EnemyStateMachine : MonoBehaviour
    {
        public EnemyStateType CurrentState { get; private set; } = EnemyStateType.Idle;
        public event Action<EnemyStateType> OnStateChanged;

        public void SetState(EnemyStateType nextState)
        {
            if (CurrentState == nextState)
            {
                return;
            }

            CurrentState = nextState;
            OnStateChanged?.Invoke(nextState);
        }
    }
}

