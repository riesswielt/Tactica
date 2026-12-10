using Tactica.Core.Analysis;
using Tactica.Recording;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.ScreenSystem;

namespace Tactica.UI
{
    // [DefaultView] makes the game add this to every mission.
    // It does nothing unless the mission has a BattleRecorderLogic.
    //
    // Two windows:
    //  - summary: opens by itself a few seconds after the battle is decided
    //  - details: full report with heatmap, opened with the hotkey (F9 by default) or from the summary
    [DefaultView]
    public class BattleReportView : MissionView
    {
        private const float RefreshInterval = 2f;
        // wait a bit after the battle is decided so the last casualties are counted
        private const float AutoOpenDelay = 2f;

        private BattleRecorderLogic? _logic;
        private GauntletLayer? _layer;
        private BattleSummaryVM? _summary;
        private BattleReportVM? _details;
        private HeatmapKind _heatmapKind = HeatmapKind.Deaths;
        private float _refreshTimer;
        private float _resolvedTimer;

        public override void OnMissionScreenInitialize()
        {
            base.OnMissionScreenInitialize();
            _logic = Mission.GetMissionBehavior<BattleRecorderLogic>();
        }

        public override void OnMissionScreenTick(float dt)
        {
            base.OnMissionScreenTick(dt);

            // in case the logic was added after the screen was set up
            _logic ??= Mission.GetMissionBehavior<BattleRecorderLogic>();

            if (_logic == null || !_logic.IsRecording)
            {
                CloseWindow();
                return;
            }

            if (IsReportKeyReleased())
            {
                if (_details != null)
                    CloseWindow();
                else
                    OpenDetails();
            }

            if (!_logic.SummaryShown && _logic.IsBattleResolved)
            {
                _resolvedTimer += dt;
                // don't cover the details window if the player already opened it
                if (_resolvedTimer >= AutoOpenDelay && _details == null)
                    OpenSummary();
            }

            _refreshTimer += dt;
            if (_layer != null && _refreshTimer >= RefreshInterval)
            {
                _refreshTimer = 0;
                Refresh();
            }
        }

        public override void OnMissionScreenFinalize()
        {
            CloseWindow();
            base.OnMissionScreenFinalize();
        }

        private void OpenSummary()
        {
            var report = _logic?.BuildReport();
            if (report == null)
                return;

            CloseWindow();
            _summary = new BattleSummaryVM(report, TacticaHotKeys.OpenReportKeyName(), OpenDetails, CloseWindow);
            ShowLayer("TacticaSummary", _summary);
            _logic!.SummaryShown = true;
        }

        private void OpenDetails()
        {
            var report = _logic?.BuildReport();
            if (report == null)
                return;

            CloseWindow();
            _details = new BattleReportVM(report, TacticaHotKeys.OpenReportKeyName(), CloseWindow, ToggleHeatmap);
            UpdateHeatmap();
            ShowLayer("TacticaReport", _details);

            // the details have everything the summary has
            if (_logic!.IsBattleResolved)
                _logic.SummaryShown = true;
        }

        private void ToggleHeatmap()
        {
            _heatmapKind = _heatmapKind == HeatmapKind.Deaths ? HeatmapKind.Presence : HeatmapKind.Deaths;
            UpdateHeatmap();
        }

        private void UpdateHeatmap()
        {
            var map = _logic?.BuildHeatmap(_heatmapKind);
            if (map != null)
                _details?.SetHeatmap(map, _heatmapKind);
        }

        private void Refresh()
        {
            var report = _logic?.BuildReport();
            if (report == null)
                return;

            _summary?.Refresh(report);
            if (_details != null)
            {
                _details.Refresh(report);
                UpdateHeatmap();
            }
        }

        private void ShowLayer(string movie, ViewModel vm)
        {
            _layer = new GauntletLayer("TacticaReport", 200);
            _layer.LoadMovie(movie, vm);
            _layer.InputRestrictions.SetInputRestrictions();
            MissionScreen.AddLayer(_layer);
            ScreenManager.TrySetFocus(_layer);
            _refreshTimer = 0;
        }

        private void CloseWindow()
        {
            if (_layer != null)
            {
                _layer.InputRestrictions.ResetInputRestrictions();
                ScreenManager.TryLoseFocus(_layer);
                MissionScreen.RemoveLayer(_layer);
                _layer = null;
            }

            _summary?.OnFinalize();
            _details?.OnFinalize();
            _summary = null;
            _details = null;
        }

        private bool IsReportKeyReleased()
        {
            var category = TacticaHotKeys.Category;
            if (category == null)
                return Input.IsKeyReleased(InputKey.F9);

            // the scene layer doesn't get input while our window has focus, so check both
            if (Released(MissionScreen.SceneLayer.Input, category))
                return true;
            return _layer != null && Released(_layer.Input, category);
        }

        private static bool Released(InputContext input, GameKeyContext category)
        {
            if (!input.IsCategoryRegistered(category))
                input.RegisterHotKeyCategory(category);
            return input.IsHotKeyReleased(TacticaHotKeys.OpenReport);
        }
    }
}
