using System;
using System.Collections.Generic;
using System.Linq;

namespace MafiaChroniclesWPF.Models
{
    public enum Role { Killer, Doctor, Detective, Police, Civilian }
    public enum GameResult { None, TownWins, KillerWins }

    public abstract class Player
    {
        public string Name { get; set; } = "";
        public Role Role { get; protected set; }
        public bool IsAlive { get; set; } = true;
        public bool IsActive { get; set; } = true;
        protected Player(string name) { Name = name; }
        public abstract string RoleIcon { get; }
        public abstract string RoleDescription { get; }
        public abstract string RoleColor { get; }
    }

    public class Killer : Player
    {
        public Killer(string name) : base(name) { Role = Role.Killer; }
        public override string RoleIcon => "X";
        public override string RoleDescription => "Eliminate one civilian before dawn. You are the shadow.";
        public override string RoleColor => "#CC3333";
    }

    public abstract class Civilian : Player
    {
        protected Civilian(string name) : base(name) { }
    }

    public class Doctor : Civilian
    {
        public Doctor(string name) : base(name) { Role = Role.Doctor; }
        public override string RoleIcon => "+";
        public override string RoleDescription => "Protect one person tonight — even yourself. You hold the power of life.";
        public override string RoleColor => "#2ECC71";
    }

    public class Detective : Civilian
    {
        public Detective(string name) : base(name) { Role = Role.Detective; }
        public override string RoleIcon => "?";
        public override string RoleDescription => "Detect who the Killer is. Your instincts are your weapon.";
        public override string RoleColor => "#17A2B8";
    }

    public class PoliceOfficer : Civilian
    {
        public bool UsedChance { get; set; } = false;
        public PoliceOfficer(string name) : base(name) { Role = Role.Police; }
        public override string RoleIcon => "*";
        public override string RoleDescription => "Accuse the Killer — one chance only. Wrong guess: lose your badge but stay in the game.";
        public override string RoleColor => "#F0C040";
    }

    public class RegularCivilian : Civilian
    {
        public RegularCivilian(string name) : base(name) { Role = Role.Civilian; }
        public override string RoleIcon => "o";
        public override string RoleDescription => "You are an ordinary citizen. Survive and trust no one.";
        public override string RoleColor => "#888899";
    }

    public class NightResult
    {
        public string Message { get; set; } = "";
        public string Color { get; set; } = "#E8E8F0";
    }

    public class Game
    {
        public List<Player> Players { get; private set; } = new();
        public Player? KillerTarget { get; set; }
        public Player? DoctorSave { get; set; }
        public Player? DetectiveGuess { get; set; }
        public Player? PoliceGuess { get; set; }
        public int Round { get; set; } = 1;
        private static readonly Random Rng = new();

        public void AssignRoles(List<string> names)
        {
            var pool = new List<Func<string, Player>>
            {
                n => new Killer(n), n => new Doctor(n),
                n => new Detective(n), n => new PoliceOfficer(n),
                n => new RegularCivilian(n), n => new RegularCivilian(n),
            };
            for (int i = pool.Count - 1; i > 0; i--)
            {
                int j = Rng.Next(i + 1);
                (pool[i], pool[j]) = (pool[j], pool[i]);
            }
            Players = names.Select((name, idx) => pool[idx](name)).ToList();
        }

        public void ResetNight()
        {
            KillerTarget = null; DoctorSave = null;
            DetectiveGuess = null; PoliceGuess = null;
        }

        public (List<NightResult> results, GameResult gameResult) ResolveNight()
        {
            var results = new List<NightResult>();
            if (KillerTarget != null)
            {
                if (DoctorSave == KillerTarget)
                    results.Add(new NightResult { Message = $"[+] SAVED! {KillerTarget.Name} was targeted but the Doctor saved them!", Color = "#2ECC71" });
                else
                {
                    KillerTarget.IsAlive = false;
                    results.Add(new NightResult { Message = $"[X] DEAD: {KillerTarget.Name} was found dead at dawn.", Color = "#CC3333" });
                }
            }
            if (DetectiveGuess != null)
            {
                bool correct = DetectiveGuess is Killer;
                results.Add(new NightResult
                {
                    Message = $"[?] DETECTIVE suspects: {DetectiveGuess.Name} — " + (correct ? "correct instinct!" : "but the truth remains hidden."),
                    Color = "#17A2B8"
                });
            }
            var police = Players.OfType<PoliceOfficer>().First();
            if (police.UsedChance && PoliceGuess != null)
            {
                if (PoliceGuess is Killer)
                {
                    results.Add(new NightResult { Message = $"[*] POLICE accused {PoliceGuess.Name} — CORRECT! Killer exposed!", Color = "#F0C040" });
                    return (results, GameResult.TownWins);
                }
                else
                {
                    police.IsActive = false;
                    results.Add(new NightResult { Message = $"[*] POLICE accused {PoliceGuess.Name} — WRONG! Badge revoked.", Color = "#CC3333" });
                }
            }
            var alive = Players.Where(p => p.IsAlive).ToList();
            if (alive.Count(p => p is not Killer) == 0 || alive.Count <= 1)
                return (results, GameResult.KillerWins);
            return (results, GameResult.None);
        }

        public T GetPlayer<T>() where T : Player => Players.OfType<T>().First();
    }
}
