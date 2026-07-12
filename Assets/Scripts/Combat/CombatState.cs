namespace CoverDuel.Combat
{
    /// <summary>
    /// Represents the mutually exclusive states a combatant can be in.
    /// Keeping these states explicit prevents actions such as shooting while hidden,
    /// reloading while dead, or dodging during another locked action.
    /// </summary>
    public enum CombatState
    {
        Hidden = 0,
        Aiming = 1,
        Shooting = 2,
        Dodging = 3,
        Reloading = 4,
        Dead = 5
    }
}
