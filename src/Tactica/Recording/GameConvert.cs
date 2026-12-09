using Tactica.Core.Models;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace Tactica.Recording
{
    // Converts game types to the simpler ones used in Tactica.Core
    internal static class GameConvert
    {
        public static BattleSide? Side(BattleSideEnum side) => side switch
        {
            BattleSideEnum.Attacker => BattleSide.Attacker,
            BattleSideEnum.Defender => BattleSide.Defender,
            _ => null
        };

        public static TroopClass Class(FormationClass formationClass) => formationClass.FallbackClass() switch
        {
            FormationClass.Ranged => TroopClass.Ranged,
            FormationClass.Cavalry => TroopClass.Cavalry,
            FormationClass.HorseArcher => TroopClass.HorseArcher,
            _ => TroopClass.Infantry
        };

        // Use what the agent actually has instead of its formation, the player can put
        // archers into the infantry formation etc.
        public static TroopClass Class(Agent agent)
        {
            if (agent.HasMount)
                return agent.IsRangedCached ? TroopClass.HorseArcher : TroopClass.Cavalry;
            return agent.IsRangedCached ? TroopClass.Ranged : TroopClass.Infantry;
        }

        public static CasualtyState? State(AgentState state) => state switch
        {
            AgentState.Killed => CasualtyState.Killed,
            AgentState.Unconscious => CasualtyState.Unconscious,
            AgentState.Routed => CasualtyState.Routed,
            _ => null // deleted agents etc.
        };
    }
}
