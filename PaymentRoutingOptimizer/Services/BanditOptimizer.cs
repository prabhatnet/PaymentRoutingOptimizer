using PaymentRoutingOptimizer.Models;

namespace PaymentRoutingOptimizer.Services
{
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

        public BanditOptimizer(List<Gateway> gateways, double epsilon = 0.1)
        {
            _gateways = gateways;
            _epsilon = epsilon;

            foreach (var g in gateways)
            {
                _rewards[g.Name] = 0;
                _counts[g.Name] = 0;
            }
        }

        public Gateway SelectBestGateway()
        {
            // Explore with probability epsilon
            if (_rng.NextDouble() < _epsilon)
                return _gateways[_rng.Next(_gateways.Count)];

            // Exploit: choose best average reward
            return _gateways
                .OrderByDescending(g => _counts[g.Name] == 0 ? 0 : _rewards[g.Name] / _counts[g.Name])
                .First();
        }

        public void UpdateReward(Gateway gateway, Transactions tx, bool approved)
        {
            var reward = approved ? 1.0 : 0.0;
            reward -= gateway.FeePercentage; // penalize fee
            _rewards[gateway.Name] += reward;
            _counts[gateway.Name]++;
        }
    }
}
