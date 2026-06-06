using System.Linq;
using System.Windows;
using System.Windows.Media;
using MafiaChroniclesWPF.Models;

namespace MafiaChroniclesWPF.Views
{
    public partial class ResultWindow : Window
    {
        public ResultWindow(Game game, GameResult result)
        {
            InitializeComponent();
            var killer = game.GetPlayer<Killer>();

            if (result == GameResult.TownWins)
            {
                ResultTitle.Text = "JUSTICE IS SERVED";
                ResultTitle.Foreground = new SolidColorBrush(Color.FromRgb(0x2E, 0xCC, 0x71));
                ResultBanner.Background = new SolidColorBrush(Color.FromArgb(18, 0x2E, 0xCC, 0x71));
                ResultMsg.Text = $"{killer.Name} — the Killer — has been exposed and brought to justice.\nThe town can sleep safely once more.";
            }
            else
            {
                ResultTitle.Text = "THE NIGHT WINS";
                ResultTitle.Foreground = new SolidColorBrush(Color.FromRgb(0xCC, 0x33, 0x33));
                ResultBanner.Background = new SolidColorBrush(Color.FromArgb(18, 0xCC, 0x33, 0x33));
                ResultMsg.Text = $"{killer.Name} — the Killer — vanished into the night,\nleaving only silence and sorrow behind.";
            }

            FatesList.ItemsSource = game.Players.Select(p => new
            {
                Icon = $"[{p.RoleIcon}]",
                Name = p.Name,
                Role = p.Role.ToString().ToUpper(),
                Status = p.IsAlive ? "SURVIVED" : "ELIMINATED",
                RoleColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString(p.RoleColor)),
                StatusColor = p.IsAlive
                    ? new SolidColorBrush(Color.FromRgb(0x2E, 0xCC, 0x71))
                    : new SolidColorBrush(Color.FromRgb(0xCC, 0x33, 0x33))
            }).ToList();
        }

        private void PlayAgain_Click(object sender, RoutedEventArgs e) { new MainWindow().Show(); Close(); }
        private void Exit_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();
    }
}
