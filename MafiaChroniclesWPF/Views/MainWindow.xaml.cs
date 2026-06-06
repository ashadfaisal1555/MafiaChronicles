using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using MafiaChroniclesWPF.Models;

namespace MafiaChroniclesWPF.Views
{
    public partial class MainWindow : Window
    {
        private readonly List<string> _names = new();
        private readonly Game _game = new();

        public MainWindow()
        {
            InitializeComponent();
            RefreshList();
        }

        private void AddPlayer_Click(object sender, RoutedEventArgs e) => TryAdd();
        private void Input_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) TryAdd(); }

        private void TryAdd()
        {
            if (_names.Count >= 6) return;
            string name = PlayerNameInput.Text.Trim();
            if (string.IsNullOrWhiteSpace(name)) { Status("Name cannot be empty.", "#CC3333"); return; }
            if (!name.All(c => char.IsLetter(c) || c == ' ')) { Status("Letters and spaces only.", "#CC3333"); return; }
            if (_names.Any(n => n.Equals(name, System.StringComparison.OrdinalIgnoreCase))) { Status("Duplicate name!", "#CC3333"); return; }
            _names.Add(name);
            PlayerNameInput.Clear();
            PlayerNameInput.Focus();
            RefreshList();
            Status($"✓ {name} added! ({_names.Count}/6)", "#2ECC71");
            if (_names.Count == 6)
            {
                StartBtn.IsEnabled = true;
                FooterText.Text = "All 6 players registered. Ready!";
                PlayerNameInput.IsEnabled = false;
            }
        }

        private void RefreshList()
        {
            PlayerList.ItemsSource = _names.Select((n, i) => new { Index = $"{i + 1}.", Name = n }).ToList();
            var empty = Enumerable.Range(_names.Count, 6 - _names.Count).Select(i => $"{i + 1}.  ──────────────────").ToList();
            EmptySlots.ItemsSource = empty;
            FooterText.Text = $"{_names.Count} of 6 registered.";
        }

        private void Status(string msg, string color)
        {
            StatusText.Text = msg;
            StatusText.Foreground = new System.Windows.Media.BrushConverter().ConvertFromString(color) as System.Windows.Media.Brush;
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            _game.AssignRoles(_names);
            new RoleRevealWindow(_game).Show();
            Close();
        }
    }
}
