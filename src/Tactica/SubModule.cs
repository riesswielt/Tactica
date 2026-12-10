using System;
using System.IO;
using Tactica.Core.Storage;
using Tactica.Recording;
using Tactica.UI;
using TaleWorlds.MountAndBlade;

namespace Tactica
{
    public class SubModule : MBSubModuleBase
    {
        private static BattleStore? _store;

        internal static BattleStore? Store => _store;

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();

            // same place the game keeps its configs
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "Mount and Blade II Bannerlord", "Tactica", "Battles");
            _store = new BattleStore(folder);
        }

        protected override void OnBeforeInitialModuleScreenSetAsRoot()
        {
            base.OnBeforeInitialModuleScreenSetAsRoot();
            // the hotkey manager is ready at this point, it isn't in OnSubModuleLoad
            TacticaHotKeys.Register();
        }

        public override void OnMissionBehaviorInitialize(Mission mission)
        {
            base.OnMissionBehaviorInitialize(mission);

            if (_store == null || GameNetwork.IsMultiplayer)
                return;

            // the logic itself checks if this is an actual battle once it starts
            mission.AddMissionBehavior(new BattleRecorderLogic(_store));
        }
    }
}
