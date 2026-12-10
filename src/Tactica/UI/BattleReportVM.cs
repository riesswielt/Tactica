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
        private MBBindingList<HeatmapRowVM> _heatmap = new();
        private string _heatmapTitle = "";
        private string _heatmapButton = "";
        private string _keyHint = "";

        public BattleReportVM(BattleReport report, string keyName, Action onClose, Action onToggleHeatmap)
        {
            _onClose = onClose;
            _onToggleHeatmap = onToggleHeatmap;
            KeyHint = keyName + ": show / hide this report";
            Refresh(report);
        }

        public void SetHeatmap(Heatmap map, HeatmapKind kind)
        {
            HeatmapGrid.Fill(Heatmap, map);
            HeatmapTitle = kind == HeatmapKind.Deaths ? "Heatmap: where troops fell" : "Heatmap: where formations moved";
            HeatmapButton = kind == HeatmapKind.Deaths ? "Show movement" : "Show deaths";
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
    }
}
