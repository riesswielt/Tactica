using Tactica.Recording;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.ScreenSystem;

namespace Tactica.UI
{
    // [DefaultView] makes the game add this to every mission.
    // It does nothing unless the mission has a BattleRecorderLogic.
    [DefaultView]
    public class BattleReportView : MissionView
    {
        private const InputKey ToggleKey = InputKey.F9;
        private const float RefreshInterval = 2f;
        // wait a bit after the battle is won so the last casualties are counted
        private const float AutoOpenDelay = 3f;

        private BattleRecorderLogic? _logic;
        private GauntletLayer? _layer;
        private BattleReportVM? _vm;
        private float _refreshTimer;
        private float _resolvedTimer;
        private bool _autoOpened;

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
                if (_layer != null)
                    Close();
                return;
            }

            if (Input.IsKeyReleased(ToggleKey))
            {
                if (_layer == null)
                    Open();
                else
                    Close();
            }

            if (!_autoOpened && _logic.IsBattleResolved)
            {
                _resolvedTimer += dt;
                if (_resolvedTimer >= AutoOpenDelay)
                {
                    _autoOpened = true;
                    if (_layer == null)
                        Open();
                }
            }

            // keep numbers live while the window is open
            if (_vm != null)
            {
                _refreshTimer += dt;
                if (_refreshTimer >= RefreshInterval)
                {
                    _refreshTimer = 0;
                    var report = _logic.BuildReport();
                    if (report != null)
                        _vm.Refresh(report);
                }
            }
        }

        public override void OnMissionScreenFinalize()
        {
            Close();
            base.OnMissionScreenFinalize();
        }

        private void Open()
        {
            var report = _logic?.BuildReport();
            if (report == null)
                return;

            _vm = new BattleReportVM(report, Close);
            _layer = new GauntletLayer("TacticaReport", 200);
            _layer.LoadMovie("TacticaReport", _vm);
            _layer.InputRestrictions.SetInputRestrictions();
            MissionScreen.AddLayer(_layer);
            ScreenManager.TrySetFocus(_layer);
            _refreshTimer = 0;
        }

        private void Close()
        {
            if (_layer == null)
                return;

            _layer.InputRestrictions.ResetInputRestrictions();
            ScreenManager.TryLoseFocus(_layer);
            MissionScreen.RemoveLayer(_layer);
            _vm?.OnFinalize();
            _layer = null;
            _vm = null;
        }
    }
}
