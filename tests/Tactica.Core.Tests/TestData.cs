using System;
using Tactica.Core;
using Tactica.Core.Models;

namespace Tactica.Core.Tests
{
    internal static class TestData
    {
        public static CasualtyEvent Casualty(float time, BattleSide side, TroopClass cls,
            TroopClass? killer = TroopClass.Infantry, CasualtyState state = CasualtyState.Killed)
        {
            return new CasualtyEvent { Time = time, Side = side, Class = cls, KillerClass = killer, State = state };
        }

        // player = attacker with 40 inf + 20 archers + 10 cav, enemy = 60 inf
        public static BattleRecorder NewRecorder()
        {
            var recorder = new BattleRecorder("battle_terrain_a", BattleSide.Attacker, new DateTime(2026, 12, 9, 10, 0, 0, DateTimeKind.Utc));
            recorder.AddFielded(BattleSide.Attacker, TroopClass.Infantry, 40);
            recorder.AddFielded(BattleSide.Attacker, TroopClass.Ranged, 20);
            recorder.AddFielded(BattleSide.Attacker, TroopClass.Cavalry, 10);
            recorder.AddFielded(BattleSide.Defender, TroopClass.Infantry, 60);
            return recorder;
        }
    }
}
