using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace kopiStore
{
    public partial class QueryHistoryForm : Form
    {
        public sealed class QueryEntry
        {
            public string Category { get; set; } = "Espresso";
            public string Title { get; set; } = "Espresso Menu";
            public string SearchTerm { get; set; } = "";
            public string Summary => $"{Category} | Filter: {(string.IsNullOrWhiteSpace(SearchTerm) ? "(None)" : SearchTerm)}";
        }

        public event Action<QueryEntry>? QuerySelected;

        private readonly List<QueryEntry> _history;
        private int _index;

        public QueryHistoryForm(List<QueryEntry> history, int currentIndex)
        {
            InitializeComponent();

            _history = history ?? new List<QueryEntry>();
            _index = currentIndex;

            RefreshList();
            UpdateButtons();
        }

        private void RefreshList()
        {
            lstQueries.Items.Clear();
            foreach (var entry in _history)
            {
                lstQueries.Items.Add(entry.Summary);
            }

            if (_index >= 0 && _index < lstQueries.Items.Count)
            {
                lstQueries.SelectedIndex = _index;
            }
        }

        private void UpdateButtons()
        {
            btnPrevious.Enabled = _index > 0;
            btnNext.Enabled = _index >= 0 && _index < _history.Count - 1;
            btnClear.Enabled = _history.Count > 0;
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (_index <= 0)
                return;

            _index--;
            lstQueries.SelectedIndex = _index;
            UpdateButtons();
            QuerySelected?.Invoke(_history[_index]);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_index >= _history.Count - 1)
                return;

            _index++;
            lstQueries.SelectedIndex = _index;
            UpdateButtons();
            QuerySelected?.Invoke(_history[_index]);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _history.Clear();
            _index = -1;
            RefreshList();
            UpdateButtons();

            // Reset back to default Espresso view with no search filter
            QuerySelected?.Invoke(new QueryEntry
            {
                Category = "Espresso",
                Title = "Espresso Menu",
                SearchTerm = ""
            });
        }
    }
}