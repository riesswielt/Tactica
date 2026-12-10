namespace Tactica.Core.Models
{
    public class CasualtyEvent
    {
        // seconds since the battle started (after deployment)
        public float Time { get; set; }
        public BattleSide Side { get; set; }
        public TroopClass Class { get; set; }
        public CasualtyState State { get; set; }
        public bool IsHero { get; set; }
        public bool IsPlayer { get; set; }

        // where the agent fell, same coordinates as FormationSnapshot.X/Y
        public float X { get; set; }
        public float Y { get; set; }

        // null when there was no attacker (e.g. routed troops)
        public TroopClass? KillerClass { get; set; }
    }
}
