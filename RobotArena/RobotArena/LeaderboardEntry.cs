using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RobotArena
{
    internal class LeaderboardEntry
    {
        public LeaderboardEntry(string name, int score, Difficulty difficulty)
        {
            Name = name;
            Score = score;
            Difficulty = difficulty;
        }

        public string Name { get; }
        public int Score { get; }
        public Difficulty Difficulty { get; }
    }

    
    internal class Leaderboard
    {
        public const int MaxEntries = 10;

        private readonly string path;
        private List<LeaderboardEntry> entries = new List<LeaderboardEntry>();

        public Leaderboard(string path)
        {
            this.path = path;
        }

        public IReadOnlyList<LeaderboardEntry> Entries => entries;

        
        public bool Load()
        {
            entries = new List<LeaderboardEntry>();
            if (!File.Exists(path)) return true;

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path);
            }
            catch (IOException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }

            foreach (string line in lines)
            {
                string[] parts = line.Split(';');
                if (parts.Length != 3 || parts[0].Length == 0) continue;
                if (!int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int score)) continue;
                if (!Enum.TryParse(parts[2], out Difficulty difficulty) || !Enum.IsDefined(typeof(Difficulty), difficulty)) continue;
                entries.Add(new LeaderboardEntry(parts[0], score, difficulty));
            }
            KeepTopEntries();
            return true;
        }

        
        public void Add(string name, int score, Difficulty difficulty)
        {
            string safeName = name.Replace(";", "").Replace("\r", "").Replace("\n", "").Trim();
            if (safeName.Length == 0) safeName = "?";
            entries.Add(new LeaderboardEntry(safeName, score, difficulty));
            KeepTopEntries();
        }

       
        public bool Save()
        {
            try
            {
                File.WriteAllLines(path, entries.Select(e => $"{e.Name};{e.Score};{e.Difficulty}"));
                return true;
            }
            catch (IOException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
        }

       
        public bool Submit(string name, int score, Difficulty difficulty)
        {
            Add(name, score, difficulty);
            return Save();
        }

        private void KeepTopEntries()
        {
            entries = entries.OrderByDescending(e => e.Score).Take(MaxEntries).ToList();
        }
    }
}
