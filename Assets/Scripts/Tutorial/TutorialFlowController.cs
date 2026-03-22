using System;
using UnityEngine;

namespace InTheCage.Tutorial
{
    public enum TutorialStep
    {
        Move,
        Camera,
        Strike,
        Defense,
        Grab,
        Combo,
        Practice
    }

    public class TutorialFlowController : MonoBehaviour
    {
        [Header("Prototype")]
        [SerializeField] private bool autoAdvanceForPrototype = true;
        [SerializeField] private float autoAdvanceSeconds = 6f;

        public TutorialStep CurrentStep { get; private set; }
        public bool IsRunning { get; private set; }
        public bool IsCompleted { get; private set; }

        public event Action<TutorialStep> OnStepChanged;
        public event Action OnCompleted;

        private int _stepIndex;
        private float _elapsedInStep;

        private static readonly TutorialStep[] OrderedSteps =
        {
            TutorialStep.Move,
            TutorialStep.Camera,
            TutorialStep.Strike,
            TutorialStep.Defense,
            TutorialStep.Grab,
            TutorialStep.Combo,
            TutorialStep.Practice
        };

        public void Begin()
        {
            IsRunning = true;
            IsCompleted = false;
            _stepIndex = 0;
            _elapsedInStep = 0f;
            CurrentStep = OrderedSteps[_stepIndex];
            OnStepChanged?.Invoke(CurrentStep);
        }

        public void Tick(float deltaTime)
        {
            if (!IsRunning || IsCompleted)
            {
                return;
            }

            _elapsedInStep += deltaTime;

            if (autoAdvanceForPrototype && _elapsedInStep >= autoAdvanceSeconds)
            {
                CompleteCurrentStep();
            }
        }

        public void CompleteCurrentStep()
        {
            if (!IsRunning || IsCompleted)
            {
                return;
            }

            _stepIndex++;
            _elapsedInStep = 0f;

            if (_stepIndex >= OrderedSteps.Length)
            {
                IsCompleted = true;
                IsRunning = false;
                OnCompleted?.Invoke();
                return;
            }

            CurrentStep = OrderedSteps[_stepIndex];
            OnStepChanged?.Invoke(CurrentStep);
        }
    }
}

