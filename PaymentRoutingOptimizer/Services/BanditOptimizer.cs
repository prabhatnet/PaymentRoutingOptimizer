using PaymentRoutingOptimizer.Models;
using System.Text.Json;

namespace PaymentRoutingOptimizer.Services
{
    public class BanditStats
    {
        public Dictionary<string, double> Rewards { get; set; } = new();
        public Dictionary<string, int> Counts { get; set; } = new();
    }
    /// <summary>
    /// BanditOptimizer implements an epsilon-greedy multi-armed bandit algorithm for adaptive gateway selection.
    /// It maintains reward and selection counts for each payment gateway, balancing exploration (random selection)
    /// and exploitation (choosing the gateway with the highest average reward).
    /// Rewards are updated based on transaction approval and penalized by gateway fees.
    /// This optimizer helps improve payment routing decisions over time by learning which gateways perform best.
    /// </summary>
    public class BanditOptimizer
    {
        private readonly List<Gateway> _gateways;
        private readonly Dictionary<string, double> _rewards = new();
        private readonly Dictionary<string, int> _counts = new();
        private readonly double _epsilon;
        private static Random _rng = new Random();
        private readonly string _statsFilePath = Path.Combine(AppContext.BaseDirectory, "bandit_stats.json");

        public BanditOptimizer(List<Gateway> gateways, double epsilon = 0.1)
        {
            _gateways = gateways;
            _epsilon = epsilon;

            foreach (var g in gateways)
            {
                _rewards[g.Name] = 0;
                _counts[g.Name] = 0;
            }

            // Calculate project root and Data directory
            var baseDir = AppContext.BaseDirectory;
            var projectRoot = Path.GetFullPath(Path.Combine(baseDir, "..", "..", ".."));
            var dataDir = Path.Combine(projectRoot, "Data");
            if (!Directory.Exists(dataDir))
                Directory.CreateDirectory(dataDir);

            _statsFilePath = Path.Combine(dataDir, "bandit_stats.json");


            // Load persisted stats (if any) after initialization
            LoadStats();
        }

        public void SaveStats()
        {
            var stats = new BanditStats
            {
                Rewards = new Dictionary<string, double>(_rewards),
                Counts = new Dictionary<string, int>(_counts)
            };
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(_statsFilePath, JsonSerializer.Serialize(stats, options));
        }

        public void LoadStats()
        {
            if (File.Exists(_statsFilePath))
            {
                var json = File.ReadAllText(_statsFilePath);
                var stats = JsonSerializer.Deserialize<BanditStats>(json);
                if (stats != null)
                {
                    foreach (var kv in stats.Rewards)
                        _rewards[kv.Key] = kv.Value;
                    foreach (var kv in stats.Counts)
                        _counts[kv.Key] = kv.Value;
                }
            }
        }

        public void UpdateReward(Gateway gateway, Transactions tx, bool approved)
        {
            var reward = approved ? 1.0 : 0.0;
            reward -= gateway.FeePercentage; // penalize fee
            _rewards[gateway.Name] += reward;
            _counts[gateway.Name]++;
        }

       

        //public Gateway SelectBestGateway()
        //{
        //    // Explore with probability epsilon
        //    if (_rng.NextDouble() < _epsilon)
        //        return _gateways[_rng.Next(_gateways.Count)];

        //    // Exploit: choose best average reward
        //    return _gateways
        //        .OrderByDescending(g => _counts[g.Name] == 0 ? 0 : _rewards[g.Name] / _counts[g.Name])
        //        .First();
        //}
    }
}
