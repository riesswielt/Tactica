namespace Tactica.Core.Models
{
    public enum BattleSide
    {
        Attacker,
        Defender
    }

    // Simplified version of the game's FormationClass, only the 4 main types.
    public enum TroopClass
    {
        Infantry,
        Ranged,
        Cavalry,
        HorseArcher
    }

    public enum CasualtyState
    {
        Killed,
        Unconscious,
        Routed
    }

    public enum BattleOutcome
    {
        Unknown,
        Victory,
        Defeat
    }
}
