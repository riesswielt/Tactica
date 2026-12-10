using System;
using Tactica.Core;
using Tactica.Core.Analysis;
using Tactica.Core.Models;
using Tactica.Core.Storage;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace Tactica.Recording
{
    public class BattleRecorderLogic : MissionLogic
    {
        private readonly BattleStore _store;
        private BattleRecorder? _recorder;
        private float _startTime;
        private MissionResult? _result;

        public BattleRecorderLogic(BattleStore store)
        {
            _store = store;
        }

        private float BattleTime => Mission.CurrentTime - _startTime;

        public override void OnMissionTick(float dt)
        {
            if (_recorder == null)
            {
                // wait until deployment is over
                if (Mission.Mode == MissionMode.Battle && IsRealBattle())
                    StartRecording();
                return;
            }

            if (_recorder.ShouldSnapshot(BattleTime))
                TakeSnapshot();
        }

        public override void OnAgentBuild(Agent agent, Banner banner)
        {
            // agents that spawn after the start are reinforcements
            if (_recorder == null || !agent.IsHuman || agent.Team == null)
                return;

            var side = GameConvert.Side(agent.Team.Side);
            if (side != null)
                _recorder.AddFielded(side.Value, GameConvert.Class(agent));
        }

        public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
        {
            if (_recorder == null || !affectedAgent.IsHuman || affectedAgent.Team == null)
                return;

            var side = GameConvert.Side(affectedAgent.Team.Side);
            var state = GameConvert.State(agentState);
            if (side == null || state == null)
                return;

            TroopClass? killer = null;
            if (affectorAgent != null && affectorAgent.IsHuman && affectorAgent != affectedAgent)
                killer = GameConvert.Class(affectorAgent);

            _recorder.AddCasualty(new CasualtyEvent
            {
                Time = Math.Max(0, BattleTime),
                Side = side.Value,
                Class = GameConvert.Class(affectedAgent),
                State = state.Value,
                IsHero = affectedAgent.IsHero,
                IsPlayer = affectedAgent.IsMainAgent,
                KillerClass = killer
            });
        }

        public override void OnMissionResultReady(MissionResult missionResult)
        {
            _result = missionResult;
        }

        protected override void OnEndMission()
        {
            base.OnEndMission();

            if (_recorder == null || _recorder.IsFinished)
                return;

            var record = _recorder.Finish(CurrentOutcome(), BattleTime);

            try
            {
                string path = _store.Save(record);
                ShowReport(BattleAnalyzer.Analyze(record));
                Debug.Print("[Tactica] battle saved to " + path);
            }
            catch (Exception e)
            {
                // never crash the game because of a report
                Debug.Print("[Tactica] could not save battle: " + e);
                InformationManager.DisplayMessage(new InformationMessage("Tactica: could not save the battle, see rgl_log for details."));
            }
        }

        public bool IsRecording => _recorder != null && !_recorder.IsFinished;

        public bool IsBattleResolved => _result != null || (Mission.MissionResult?.BattleResolved ?? false);

        // used by the report window, works while the battle is still going
        public BattleReport? BuildReport()
        {
            if (!IsRecording)
                return null;

            var record = _recorder!.Peek(BattleTime);
            record.Outcome = CurrentOutcome();
            return BattleReport.Build(record, BattleAnalyzer.Analyze(record));
        }

        private BattleOutcome CurrentOutcome()
        {
            var result = _result ?? Mission.MissionResult;
            if (result == null)
                return BattleOutcome.Unknown;
            if (result.PlayerVictory)
                return BattleOutcome.Victory;
            return result.PlayerDefeated ? BattleOutcome.Defeat : BattleOutcome.Unknown;
        }

        private bool IsRealBattle()
        {
            return Mission.CombatType == Mission.MissionCombatType.Combat
                   && Mission.PlayerTeam != null
                   && Mission.AttackerTeam != null
                   && Mission.DefenderTeam != null;
        }

        private void StartRecording()
        {
            var playerSide = GameConvert.Side(Mission.PlayerTeam.Side);
            if (playerSide == null)
                return;

            _startTime = Mission.CurrentTime;
            _recorder = new BattleRecorder(Mission.SceneName, playerSide.Value, DateTime.UtcNow);

            // everyone who is already on the field
            foreach (var agent in Mission.Agents)
                OnAgentBuild(agent, null!);

            InformationManager.DisplayMessage(new InformationMessage("Tactica: recording this battle, press F9 for the report"));
        }

        private void TakeSnapshot()
        {
            float time = BattleTime;

            foreach (var team in Mission.Teams)
            {
                var side = GameConvert.Side(team.Side);
                if (side == null)
                    continue;

                foreach (var formation in team.FormationsIncludingEmpty)
                {
                    if (formation.CountOfUnits == 0)
                        continue;

                    var position = formation.CachedAveragePosition;
                    _recorder!.AddSnapshot(new FormationSnapshot
                    {
                        Time = time,
                        Side = side.Value,
                        TeamIndex = team.TeamIndex,
                        FormationIndex = formation.Index,
                        Class = GameConvert.Class(formation.RepresentativeClass),
                        Units = formation.CountOfUnits,
                        X = position.x,
                        Y = position.y,
                        Order = formation.GetReadonlyMovementOrderReference().OrderEnum.ToString()
                    });
                }
            }
        }

        private static void ShowReport(BattleSummary summary)
        {
            // the full report is in the F9 window, this is just a short line for the log
            InformationManager.DisplayMessage(new InformationMessage(
                $"Tactica: battle saved. You lost {summary.Player.Lost}/{summary.Player.Fielded}, enemy lost {summary.Enemy.Lost}/{summary.Enemy.Fielded}",
                Color.FromUint(0xFFD9B26F)));
        }
    }
}
