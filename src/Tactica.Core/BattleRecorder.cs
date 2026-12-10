using System;
using System.Collections.Generic;
using Tactica.Core.Models;

namespace Tactica.Core
{
    /// <summary>
    /// Collects data during a battle. Doesn't know anything about the game,
    /// the mission behavior converts game objects and passes them in here.
    /// </summary>
    public class BattleRecorder
    {
        private readonly BattleRecord _record;
        private float _nextSnapshotTime;

        public float SnapshotInterval { get; }
        public bool IsFinished { get; private set; }

        public BattleRecorder(string scene, BattleSide playerSide, DateTime startedAtUtc, float snapshotInterval = 5f)
        {
            if (snapshotInterval <= 0)
                throw new ArgumentOutOfRangeException(nameof(snapshotInterval));

            SnapshotInterval = snapshotInterval;
            _record = new BattleRecord
            {
                Id = startedAtUtc.ToString("yyyyMMdd_HHmmss"),
                StartedAtUtc = startedAtUtc,
                Scene = scene,
                PlayerSide = playerSide
            };
        }

        public void AddFielded(BattleSide side, TroopClass cls, int count = 1)
        {
            if (!_record.Fielded.TryGetValue(side, out var counts))
            {
                counts = new Dictionary<TroopClass, int>();
                _record.Fielded[side] = counts;
            }

            counts.TryGetValue(cls, out var current);
            counts[cls] = current + count;
        }

        public void AddCasualty(CasualtyEvent e)
        {
            if (IsFinished)
                return;
            _record.Casualties.Add(e);
        }

        // Called every tick, returns true when it's time to take a new snapshot.
        public bool ShouldSnapshot(float time)
        {
            if (IsFinished || time < _nextSnapshotTime)
                return false;

            _nextSnapshotTime = time + SnapshotInterval;
            return true;
        }

        public void AddSnapshot(FormationSnapshot snapshot)
        {
            if (IsFinished)
                return;
            _record.Snapshots.Add(snapshot);
        }

        // Current state of the battle for a live report, recording goes on after this.
        public BattleRecord Peek(float time)
        {
            if (!IsFinished)
                _record.DurationSeconds = time;
            return _record;
        }

        public BattleRecord Finish(BattleOutcome outcome, float duration)
        {
            IsFinished = true;
            _record.Outcome = outcome;
            _record.DurationSeconds = duration;
            return _record;
        }
    }
}
