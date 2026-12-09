namespace Tactica.Core.Models
{
    public class FormationSnapshot
    {
        public float Time { get; set; }
        public BattleSide Side { get; set; }
        // allied armies get their own team, so formation index alone isn't unique
        public int TeamIndex { get; set; }
        public int FormationIndex { get; set; }
        public TroopClass Class { get; set; }
        public int Units { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public string Order { get; set; } = "";
    }
}
