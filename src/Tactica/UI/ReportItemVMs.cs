using Tactica.Core.Analysis;
using TaleWorlds.Library;

namespace Tactica.UI
{
    // Small read-only view models for the lists in the report.
    // Values don't change after creation, the whole list is rebuilt on refresh.

    public class ClassRowVM : ViewModel
    {
        public ClassRowVM(BattleReport.ClassRow row)
        {
            Name = row.Name;
            Player = row.Player;
            Enemy = row.Enemy;
            Kills = row.Kills;
        }

        [DataSourceProperty] public string Name { get; }
        [DataSourceProperty] public string Player { get; }
        [DataSourceProperty] public string Enemy { get; }
        [DataSourceProperty] public string Kills { get; }
    }

    public class TimelineBarVM : ViewModel
    {
        public TimelineBarVM(BattleReport.TimelineBar bar)
        {
            Label = bar.Label;
            PlayerHeight = bar.PlayerHeight;
            EnemyHeight = bar.EnemyHeight;
        }

        [DataSourceProperty] public string Label { get; }
        [DataSourceProperty] public float PlayerHeight { get; }
        [DataSourceProperty] public float EnemyHeight { get; }
    }

    public class MatchupVM : ViewModel
    {
        public MatchupVM(BattleReport.Matchup row)
        {
            Attacker = row.Attacker;
            Target = row.Target;
            Count = row.Count;
        }

        [DataSourceProperty] public string Attacker { get; }
        [DataSourceProperty] public string Target { get; }
        [DataSourceProperty] public string Count { get; }
    }

    public class NoteVM : ViewModel
    {
        public NoteVM(string text)
        {
            Text = text;
        }

        [DataSourceProperty] public string Text { get; }
    }
}
