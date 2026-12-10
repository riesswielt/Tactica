using System;
using Tactica.Core.Models;

namespace Tactica.Core.Tests
{
    /// <summary>
    /// Generates a made-up but realistic looking battle so the whole pipeline
    /// can be tested without the game. Same seed = same battle.
    /// </summary>
    internal static class FakeBattle
    {
        public static BattleRecord Create(int seed = 1, int playerTroops = 120, int enemyTroops = 150, float duration = 240f)
        {
            var rng = new Random(seed);
            var recorder = new BattleRecorder("battle_terrain_fake", BattleSide.Attacker,
                new DateTime(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc));

            // player: half infantry, a quarter archers, a quarter cavalry. enemy: mostly infantry
            int[] player = { playerTroops / 2, playerTroops / 4, playerTroops - playerTroops / 2 - playerTroops / 4, 0 };
            int[] enemy = { enemyTroops * 3 / 5, enemyTroops / 5, enemyTroops - enemyTroops * 3 / 5 - enemyTroops / 5, 0 };
            for (int i = 0; i < 4; i++)
            {
                if (player[i] > 0) recorder.AddFielded(BattleSide.Attacker, (TroopClass)i, player[i]);
                if (enemy[i] > 0) recorder.AddFielded(BattleSide.Defender, (TroopClass)i, enemy[i]);
            }

            int[] playerAlive = (int[])player.Clone();
            int[] enemyAlive = (int[])enemy.Clone();

            for (float t = 0; t < duration; t += 1f)
            {
                if (recorder.ShouldSnapshot(t))
                {
                    AddSnapshots(recorder, t, duration, BattleSide.Attacker, playerAlive, -100f);
                    AddSnapshots(recorder, t, duration, BattleSide.Defender, enemyAlive, 100f);
                }

                // armies meet after ~30 seconds, then a few casualties every second
                if (t < 30)
                    continue;

                int hits = rng.Next(0, 2);
                for (int h = 0; h < hits; h++)
                {
                    // the player slowly wins: 60% of hits land on the enemy
                    bool enemyHit = rng.NextDouble() < 0.6;
                    var alive = enemyHit ? enemyAlive : playerAlive;
                    var killers = enemyHit ? playerAlive : enemyAlive;

                    int victim = PickClass(rng, alive);
                    int killer = PickClass(rng, killers);
                    if (victim < 0 || killer < 0)
                        continue;

                    alive[victim]--;
                    bool routed = rng.NextDouble() < 0.1;
                    recorder.AddCasualty(new CasualtyEvent
                    {
                        Time = t,
                        Side = enemyHit ? BattleSide.Defender : BattleSide.Attacker,
                        Class = (TroopClass)victim,
                        State = routed ? CasualtyState.Routed : (rng.NextDouble() < 0.4 ? CasualtyState.Unconscious : CasualtyState.Killed),
                        KillerClass = routed ? null : (TroopClass)killer,
                        // fighting happens around the middle of the map
                        X = (float)(rng.NextDouble() * 40 - 20),
                        Y = (victim - 1) * 20f + (float)(rng.NextDouble() * 20 - 10)
                    });
                }
            }

            return recorder.Finish(BattleOutcome.Victory, duration);
        }

        private static void AddSnapshots(BattleRecorder recorder, float t, float duration, BattleSide side, int[] alive, float startX)
        {
            // both sides walk to the middle in the first 30 seconds
            float x = startX * Math.Max(0, 1 - t / 30f);
            for (int i = 0; i < alive.Length; i++)
            {
                if (alive[i] <= 0)
                    continue;

                recorder.AddSnapshot(new FormationSnapshot
                {
                    Time = t,
                    Side = side,
                    FormationIndex = i,
                    Class = (TroopClass)i,
                    Units = alive[i],
                    X = x,
                    Y = (i - 1) * 20f,
                    Order = t < 30 ? "Advance" : "Charge"
                });
            }
        }

        private static int PickClass(Random rng, int[] alive)
        {
            int total = 0;
            foreach (var n in alive) total += n;
            if (total == 0)
                return -1;

            int pick = rng.Next(total);
            for (int i = 0; i < alive.Length; i++)
            {
                if (pick < alive[i])
                    return i;
                pick -= alive[i];
            }
            return -1;
        }
    }
}
