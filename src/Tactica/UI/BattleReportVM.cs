using System;
using Tactica.Core.Analysis;
using TaleWorlds.Library;

namespace Tactica.UI
{
    public class BattleReportVM : ViewModel
    {
        private readonly Action _onClose;
        private readonly Action _onToggleHeatmap;

        private string _title = "";
        private string _subtitle = "";
        private string _turningPoint = "";
        private MBBindingList<ClassRowVM> _classes = new();
        private MBBindingList<TimelineBarVM> _timeline = new();
        private MBBindingList<NoteVM> _notes = new();
        private MBBindingList<NoteVM> _suggestions = new();
        private MBBindingList<NoteVM> _keyMoments = new();
        private MBBindingList<MatchupVM> _yourHits = new();
        private MBBindingList<MatchupVM> _hitsTaken = new();
        private const int MaxNotes = 4;
        private readonly ReportLanguage _lang;
        private MBBindingList<HeatmapRowVM> _heatmap = new();
        private string _heatmapTitle = "";
        private string _heatmapButton = "";
        private string _keyHint = "";

        public BattleReportVM(BattleReport report, string keyName, Action onClose, Action onToggleHeatmap)
        {
            _onClose = onClose;
            _onToggleHeatmap = onToggleHeatmap;
            _lang = report.Language;
            KeyHint = Texts.Get(_lang, "ui.key_details", keyName);

            TroopsText = Texts.Get(_lang, "ui.troops");
            ClassText = Texts.Get(_lang, "ui.class");
            YouLostText = Texts.Get(_lang, "ui.you_lost");
            EnemyLostText = Texts.Get(_lang, "ui.enemy_lost");
            YourKillsText = Texts.Get(_lang, "ui.your_kills");
            LossesText = Texts.Get(_lang, "ui.losses");
            YouText = Texts.Get(_lang, "ui.you");
            EnemyText = Texts.Get(_lang, "ui.enemy");
            NotesText = Texts.Get(_lang, "ui.notes");
            NextBattleText = Texts.Get(_lang, "ui.next_battle");
            KeyMomentsText = Texts.Get(_lang, "ui.key_moments");
            MatchupsText = Texts.Get(_lang, "ui.matchups");
            YourHitsText = Texts.Get(_lang, "ui.your_hits");
            HitsTakenText = Texts.Get(_lang, "ui.hits_taken");
            AttackerText = Texts.Get(_lang, "ui.attacker");
            TargetText = Texts.Get(_lang, "ui.target");
            DownText = Texts.Get(_lang, "ui.down");
            HeatmapLegend = Texts.Get(_lang, "ui.heat_legend");
            CloseText = Texts.Get(_lang, "ui.close");

            Refresh(report);
        }

        public void SetHeatmap(Heatmap map, HeatmapKind kind)
        {
            HeatmapGrid.Fill(Heatmap, map);
            HeatmapTitle = Texts.Get(_lang, kind == HeatmapKind.Deaths ? "ui.heat_deaths" : "ui.heat_moves");
            HeatmapButton = Texts.Get(_lang, kind == HeatmapKind.Deaths ? "ui.show_moves" : "ui.show_deaths");
        }

        public void ExecuteToggleHeatmap() => _onToggleHeatmap();

        public void Refresh(BattleReport report)
        {
            Title = report.Title;
            Subtitle = report.Subtitle;
            TurningPoint = report.TurningPoint;

            Classes.Clear();
            foreach (var row in report.Classes)
                Classes.Add(new ClassRowVM(row));

            Timeline.Clear();
            foreach (var bar in report.Timeline)
                Timeline.Add(new TimelineBarVM(bar));

            Notes.Clear();
            for (int i = 0; i < report.Notes.Count && i < MaxNotes; i++)
                Notes.Add(new NoteVM(report.Notes[i]));

            KeyMoments.Clear();
            foreach (var moment in report.KeyMoments)
                KeyMoments.Add(new NoteVM(moment));

            YourHits.Clear();
            foreach (var row in report.YourHits)
                YourHits.Add(new MatchupVM(row));

            HitsTaken.Clear();
            foreach (var row in report.HitsTaken)
                HitsTaken.Add(new MatchupVM(row));

            Suggestions.Clear();
            foreach (var tip in report.Suggestions)
                Suggestions.Add(new NoteVM(tip));
        }

        public void ExecuteClose() => _onClose();

        [DataSourceProperty]
        public string Title
        {
            get => _title;
            set { if (value != _title) { _title = value; OnPropertyChangedWithValue(value); } }
        }

        [DataSourceProperty]
        public string Subtitle
        {
            get => _subtitle;
            set { if (value != _subtitle) { _subtitle = value; OnPropertyChangedWithValue(value); } }
        }

        [DataSourceProperty]
        public string TurningPoint
        {
            get => _turningPoint;
            set { if (value != _turningPoint) { _turningPoint = value; OnPropertyChangedWithValue(value); } }
        }

        [DataSourceProperty]
        public MBBindingList<ClassRowVM> Classes
        {
            get => _classes;
            set { if (value != _classes) { _classes = value; OnPropertyChangedWithValue(value); } }
        }

        [DataSourceProperty]
        public MBBindingList<TimelineBarVM> Timeline
        {
            get => _timeline;
            set { if (value != _timeline) { _timeline = value; OnPropertyChangedWithValue(value); } }
        }

        [DataSourceProperty]
        public MBBindingList<HeatmapRowVM> Heatmap
        {
            get => _heatmap;
            set { if (value != _heatmap) { _heatmap = value; OnPropertyChangedWithValue(value); } }
        }

        [DataSourceProperty]
        public string HeatmapTitle
        {
            get => _heatmapTitle;
            set { if (value != _heatmapTitle) { _heatmapTitle = value; OnPropertyChangedWithValue(value); } }
        }

        [DataSourceProperty]
        public string HeatmapButton
        {
            get => _heatmapButton;
            set { if (value != _heatmapButton) { _heatmapButton = value; OnPropertyChangedWithValue(value); } }
        }

        [DataSourceProperty]
        public string KeyHint
        {
            get => _keyHint;
            set { if (value != _keyHint) { _keyHint = value; OnPropertyChangedWithValue(value); } }
        }

        [DataSourceProperty]
        public MBBindingList<NoteVM> Notes
        {
            get => _notes;
            set { if (value != _notes) { _notes = value; OnPropertyChangedWithValue(value); } }
        }

        [DataSourceProperty]
        public MBBindingList<NoteVM> Suggestions
        {
            get => _suggestions;
            set { if (value != _suggestions) { _suggestions = value; OnPropertyChangedWithValue(value); } }
        }

        [DataSourceProperty]
        public MBBindingList<NoteVM> KeyMoments
        {
            get => _keyMoments;
            set { if (value != _keyMoments) { _keyMoments = value; OnPropertyChangedWithValue(value); } }
        }

        [DataSourceProperty]
        public MBBindingList<MatchupVM> YourHits
        {
            get => _yourHits;
            set { if (value != _yourHits) { _yourHits = value; OnPropertyChangedWithValue(value); } }
        }

        [DataSourceProperty]
        public MBBindingList<MatchupVM> HitsTaken
        {
            get => _hitsTaken;
            set { if (value != _hitsTaken) { _hitsTaken = value; OnPropertyChangedWithValue(value); } }
        }

        // fixed labels, set once in the language of the game
        [DataSourceProperty] public string TroopsText { get; }
        [DataSourceProperty] public string ClassText { get; }
        [DataSourceProperty] public string YouLostText { get; }
        [DataSourceProperty] public string EnemyLostText { get; }
        [DataSourceProperty] public string YourKillsText { get; }
        [DataSourceProperty] public string LossesText { get; }
        [DataSourceProperty] public string YouText { get; }
        [DataSourceProperty] public string EnemyText { get; }
        [DataSourceProperty] public string NotesText { get; }
        [DataSourceProperty] public string NextBattleText { get; }
        [DataSourceProperty] public string KeyMomentsText { get; }
        [DataSourceProperty] public string MatchupsText { get; }
        [DataSourceProperty] public string YourHitsText { get; }
        [DataSourceProperty] public string HitsTakenText { get; }
        [DataSourceProperty] public string AttackerText { get; }
        [DataSourceProperty] public string TargetText { get; }
        [DataSourceProperty] public string DownText { get; }
        [DataSourceProperty] public string HeatmapLegend { get; }
        [DataSourceProperty] public string CloseText { get; }
    }
}
