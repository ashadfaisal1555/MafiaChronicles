using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using MafiaChroniclesWPF.Models;

namespace MafiaChroniclesWPF.Views
{
    public partial class NightPhaseWindow : Window
    {
        private readonly Game _game;
        private enum Phase { KWait, KAct, DetWait, DetAct, DocWait, DocAct, PolWait, PolDecide, PolAct, Done }
        private Phase _phase = Phase.KWait;

        public NightPhaseWindow(Game game)
        {
            InitializeComponent();
            _game = game;
            _game.ResetNight();
            RoundLbl.Text = $"MURDER'S NIGHT  |  ROUND {_game.Round}";
            SetPhase(Phase.KWait);
        }

        private void SetPhase(Phase p)
        {
            _phase = p;
            WaitPanel.Visibility = Visibility.Visible;
            ActionPanel.Visibility = Visibility.Collapsed;
            PolicePanel.Visibility = Visibility.Collapsed;
            TargetList.Visibility = Visibility.Visible;
            ConfirmBtn.Visibility = Visibility.Visible;
            TargetList.SelectedItem = null;
            ConfirmBtn.IsEnabled = false;

            switch (p)
            {
                case Phase.KWait:
                    PhaseTitle.Text = "KILLER'S TURN"; PhaseTitle.Foreground = Brush("#CC3333");
                    WaitTxt.Text = $"-- {_game.GetPlayer<Killer>().Name} --";
                    FooterTxt.Text = "Step 1 of 4"; break;
                case Phase.DetWait:
                    PhaseTitle.Text = "DETECTIVE'S TURN"; PhaseTitle.Foreground = Brush("#17A2B8");
                    var det = _game.GetPlayer<Detective>();
                    WaitTxt.Text = det.IsAlive ? $"-- {det.Name} --" : "Detective eliminated — skipping.";
                    FooterTxt.Text = "Step 2 of 4"; break;
                case Phase.DocWait:
                    PhaseTitle.Text = "DOCTOR'S TURN"; PhaseTitle.Foreground = Brush("#2ECC71");
                    var doc = _game.GetPlayer<Doctor>();
                    WaitTxt.Text = doc.IsAlive ? $"-- {doc.Name} --" : "Doctor eliminated — skipping.";
                    FooterTxt.Text = "Step 3 of 4"; break;
                case Phase.PolWait:
                    PhaseTitle.Text = "POLICE'S TURN"; PhaseTitle.Foreground = Brush("#F0C040");
                    WaitTxt.Text = $"-- {_game.GetPlayer<PoliceOfficer>().Name} --";
                    FooterTxt.Text = "Step 4 of 4"; break;
                case Phase.Done:
                    Resolve(); break;
            }
        }

        private void ShowAction(Phase p)
        {
            WaitPanel.Visibility = Visibility.Collapsed;
            ActionPanel.Visibility = Visibility.Visible;
            switch (p)
            {
                case Phase.KAct:
                    SetUI("KILLER", "#CC3333", _game.GetPlayer<Killer>().Name,
                        "The city sleeps. Choose your victim.", "SELECT TARGET TO ELIMINATE",
                        _game.Players.Where(x => x.IsAlive && x != _game.GetPlayer<Killer>()).ToList()); break;
                case Phase.DetAct:
                    SetUI("DETECTIVE", "#17A2B8", _game.GetPlayer<Detective>().Name,
                        "Who moves like a predator among us?", "IDENTIFY YOUR SUSPECT",
                        _game.Players.Where(x => x.IsAlive && x != _game.GetPlayer<Detective>()).ToList()); break;
                case Phase.DocAct:
                    SetUI("DOCTOR", "#2ECC71", _game.GetPlayer<Doctor>().Name,
                        "Who will you guard with your life tonight?", "CHOOSE SOMEONE TO PROTECT",
                        _game.Players.Where(x => x.IsAlive).ToList()); break;
                case Phase.PolDecide:
                    ActPlayerName.Text = _game.GetPlayer<PoliceOfficer>().Name;
                    ActRoleName.Text = "POLICE"; ActRoleName.Foreground = Brush("#F0C040");
                    ActNarrative.Text = "One name. One chance. Decide wisely.";
                    PolicePanel.Visibility = Visibility.Visible;
                    TargetList.Visibility = Visibility.Collapsed;
                    ConfirmBtn.Visibility = Visibility.Collapsed; break;
                case Phase.PolAct:
                    SetUI("POLICE", "#F0C040", _game.GetPlayer<PoliceOfficer>().Name,
                        "Make your accusation. No going back.", "ACCUSE WHO YOU BELIEVE IS THE KILLER",
                        _game.Players.Where(x => x.IsAlive && x != _game.GetPlayer<PoliceOfficer>()).ToList()); break;
            }
        }

        private void SetUI(string role, string color, string player, string narrative, string prompt, List<Player> targets)
        {
            ActRoleName.Text = role; ActRoleName.Foreground = Brush(color);
            ActPlayerName.Text = player; ActNarrative.Text = narrative;
            TargetPrompt.Text = prompt;
            TargetList.ItemsSource = targets;
            ConfirmBtn.IsEnabled = false;
        }

        private void Ready_Click(object sender, RoutedEventArgs e)
        {
            switch (_phase)
            {
                case Phase.KWait: ShowAction(Phase.KAct); _phase = Phase.KAct; break;
                case Phase.DetWait:
                    if (!_game.GetPlayer<Detective>().IsAlive) { SetPhase(Phase.DocWait); return; }
                    ShowAction(Phase.DetAct); _phase = Phase.DetAct; break;
                case Phase.DocWait:
                    if (!_game.GetPlayer<Doctor>().IsAlive) { SetPhase(Phase.PolWait); return; }
                    ShowAction(Phase.DocAct); _phase = Phase.DocAct; break;
                case Phase.PolWait:
                    var pol = _game.GetPlayer<PoliceOfficer>();
                    if (!pol.IsAlive || !pol.IsActive || pol.UsedChance) { SetPhase(Phase.Done); return; }
                    ShowAction(Phase.PolDecide); _phase = Phase.PolDecide; break;
            }
        }

        private void Target_Changed(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
            => ConfirmBtn.IsEnabled = TargetList.SelectedItem != null;

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            var sel = TargetList.SelectedItem as Player;
            if (sel == null) return;
            switch (_phase)
            {
                case Phase.KAct: _game.KillerTarget = sel; SetPhase(Phase.DetWait); break;
                case Phase.DetAct: _game.DetectiveGuess = sel; SetPhase(Phase.DocWait); break;
                case Phase.DocAct: _game.DoctorSave = sel; SetPhase(Phase.PolWait); break;
                case Phase.PolAct:
                    _game.PoliceGuess = sel;
                    _game.GetPlayer<PoliceOfficer>().UsedChance = true;
                    SetPhase(Phase.Done); break;
            }
        }

        private void PoliceAccuse_Click(object sender, RoutedEventArgs e) { ShowAction(Phase.PolAct); _phase = Phase.PolAct; }
        private void PoliceSilent_Click(object sender, RoutedEventArgs e) { _game.PoliceGuess = null; SetPhase(Phase.Done); }

        private void Resolve()
        {
            var (results, result) = _game.ResolveNight();
            if (result != GameResult.None) { new ResultWindow(_game, result).Show(); Close(); return; }
            new DawnResultWindow(_game, results).Show(); Close();
        }

        private static SolidColorBrush Brush(string hex)
            => new((Color)ColorConverter.ConvertFromString(hex));
    }
}
