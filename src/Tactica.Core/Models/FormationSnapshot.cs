namespace Tactica.Core.Models
{
    public class FormationSnapshot
    {
        public float Time { get; set; }
        public BattleSide Side { get; set; }
        public int FormationIndex { get; set; }
        public TroopClass Class { get; set; }
        public int Units { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public string Order { get; set; } = "";
    }
}
