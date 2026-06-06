using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MafiaChroniclesWPF.Models;

namespace MafiaChroniclesWPF.Views
{
    public partial class DawnResultWindow : Window
    {
        private readonly Game _game;

        public DawnResultWindow(Game game, List<NightResult> results)
        {
            InitializeComponent();
            _game = game;
            RoundLbl.Text = $"NIGHT {game.Round} RESULTS";

            foreach (var r in results)
            {
                var col = (Color)ColorConverter.ConvertFromString(r.Color);
                var border = new Border
                {
                    Background = new SolidColorBrush(Color.FromArgb(18, col.R, col.G, col.B)),
                    BorderBrush = new SolidColorBrush(col),
                    BorderThickness = new Thickness(1, 1, 1, 1),
                    CornerRadius = new CornerRadius(2),
                    Padding = new Thickness(14, 11, 14, 11),
                    Margin = new Thickness(0, 0, 0, 8),
                    Child = new TextBlock
                    {
                        Text = r.Message,
                        FontFamily = new FontFamily("Consolas"),
                        FontSize = 13,
                        Foreground = new SolidColorBrush(col),
                        TextWrapping = TextWrapping.Wrap
                    }
                };
                EventsPanel.Children.Add(border);
            }

            StatusList.ItemsSource = _game.Players.Select(p => new
            {
                Name = p.Name,
                Status = p.IsAlive ? "ALIVE" : "DEAD",
                StatusColor = p.IsAlive
                    ? new SolidColorBrush(Color.FromRgb(0x2E, 0xCC, 0x71))
                    : new SolidColorBrush(Color.FromRgb(0xCC, 0x33, 0x33))
            }).ToList();
        }

        private void Continue_Click(object sender, RoutedEventArgs e)
        {
            _game.Round++;
            new NightPhaseWindow(_game).Show();
            Close();
        }
    }
}
