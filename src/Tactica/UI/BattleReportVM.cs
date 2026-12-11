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
            foreach (var note in report.Notes)
                Notes.Add(new NoteVM(note));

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
        [DataSourceProperty] public string HeatmapLegend { get; }
        [DataSourceProperty] public string CloseText { get; }
    }
}
