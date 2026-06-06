using System.Windows;
using System.Windows.Media;
using MafiaChroniclesWPF.Models;

namespace MafiaChroniclesWPF.Views
{
    public partial class RoleRevealWindow : Window
    {
        private readonly Game _game;
        private int _idx = 0;

        public RoleRevealWindow(Game game)
        {
            InitializeComponent();
            _game = game;
            ShowWait(_idx);
        }

        private void ShowWait(int idx)
        {
            WaitPanel.Visibility = Visibility.Visible;
            CardPanel.Visibility = Visibility.Collapsed;
            CallText.Text = $"-- {_game.Players[idx].Name} --";
            ProgressTxt.Text = $"Player {idx + 1} of {_game.Players.Count}";
        }

        private void Reveal_Click(object sender, RoutedEventArgs e)
        {
            var p = _game.Players[_idx];
            var col = (Color)ColorConverter.ConvertFromString(p.RoleColor);
            var brush = new SolidColorBrush(col);
            IconTxt.Text = $"[{p.RoleIcon}]";
            IconTxt.Foreground = brush;
            RoleTxt.Text = p.Role.ToString().ToUpper();
            RoleTxt.Foreground = brush;
            NameTxt.Text = p.Name;
            DescTxt.Text = $"\"{p.RoleDescription}\"";
            CardBorder.BorderBrush = brush;
            CardBorder.Background = new SolidColorBrush(Color.FromArgb(18, col.R, col.G, col.B));
            WaitPanel.Visibility = Visibility.Collapsed;
            CardPanel.Visibility = Visibility.Visible;
        }

        private void Hide_Click(object sender, RoutedEventArgs e)
        {
            _idx++;
            if (_idx >= _game.Players.Count) { new NightPhaseWindow(_game).Show(); Close(); return; }
            ShowWait(_idx);
        }
    }
}
