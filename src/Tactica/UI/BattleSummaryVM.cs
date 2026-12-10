using System;
using Tactica.Core.Analysis;
using TaleWorlds.Library;

namespace Tactica.UI
{
    // The small window that opens by itself when the battle is decided.
    public class BattleSummaryVM : ViewModel
    {
        private readonly Action _onDetails;
        private readonly Action _onClose;

        private string _title = "";
        private string _headline = "";
        private string _turningPoint = "";
        private string _keyHint = "";
        private MBBindingList<NoteVM> _notes = new();

        public BattleSummaryVM(BattleReport report, string keyName, Action onDetails, Action onClose)
        {
            _onDetails = onDetails;
            _onClose = onClose;
            KeyHint = $"Press {keyName} any time in battle for the detailed report";
            Refresh(report);
        }

        public void Refresh(BattleReport report)
        {
            Title = report.Title;
            Headline = report.Headline;
            TurningPoint = report.TurningPoint;

            Notes.Clear();
            for (int i = 0; i < report.Notes.Count && i < 3; i++)
                Notes.Add(new NoteVM(report.Notes[i]));
        }

        public void ExecuteDetails() => _onDetails();
        public void ExecuteClose() => _onClose();

        [DataSourceProperty]
        public string Title
        {
            get => _title;
            set { if (value != _title) { _title = value; OnPropertyChangedWithValue(value); } }
        }

        [DataSourceProperty]
        public string Headline
        {
            get => _headline;
            set { if (value != _headline) { _headline = value; OnPropertyChangedWithValue(value); } }
        }

        [DataSourceProperty]
        public string TurningPoint
        {
            get => _turningPoint;
            set { if (value != _turningPoint) { _turningPoint = value; OnPropertyChangedWithValue(value); } }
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
