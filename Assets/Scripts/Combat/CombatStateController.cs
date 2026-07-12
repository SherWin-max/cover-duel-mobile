using System;
using UnityEngine;

namespace CoverDuel.Combat
{
    /// <summary>
    /// Owns combat-state transitions. Other systems must request a transition
    /// instead of changing state directly.
    /// </summary>
    public sealed class CombatStateController : MonoBehaviour
    {
        [SerializeField] private CombatState initialState = CombatState.Hidden;

        public CombatState CurrentState { get; private set; }

        public event Action<CombatState, CombatState> StateChanged;

        private void Awake()
        {
            CurrentState = initialState;
        }

        public bool TryChangeState(CombatState nextState)
        {
            if (CurrentState == nextState)
            {
                return true;
            }

            if (!CanTransition(CurrentState, nextState))
            {
                Debug.LogWarning($"Invalid combat transition: {CurrentState} -> {nextState}", this);
                return false;
            }

            CombatState previousState = CurrentState;
            CurrentState = nextState;
            StateChanged?.Invoke(previousState, nextState);
            return true;
        }

        public bool IsInState(CombatState state)
        {
            return CurrentState == state;
        }

        private static bool CanTransition(CombatState current, CombatState next)
        {
            if (current == CombatState.Dead)
            {
                return false;
            }

            if (next == CombatState.Dead)
            {
                return true;
            }

            return current switch
            {
                CombatState.Hidden => next is CombatState.Aiming or CombatState.Dodging,
                CombatState.Aiming => next is CombatState.Hidden or CombatState.Shooting,
                CombatState.Shooting => next is CombatState.Hidden or CombatState.Reloading,
                CombatState.Dodging => next == CombatState.Hidden,
                CombatState.Reloading => next == CombatState.Hidden,
                _ => false
            };
        }
    }
}
