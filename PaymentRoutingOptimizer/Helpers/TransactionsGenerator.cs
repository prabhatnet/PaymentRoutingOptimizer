using PaymentRoutingOptimizer.Models;

namespace PaymentRoutingOptimizer.Helpers
{
    public static class TransactionsGenerator
    {
        private static readonly Random _rng = new();
        private static readonly string[] Countries = { "US", "UK", "DE", "IN", "CN" };
        private static readonly string[] PaymentMethods = { "Credit", "Debit", "Wallet" };
        private static readonly string[] Channels = { "Web", "Mobile", "CallCenter" };
        private static readonly string[] RiskLevels = { "Low", "Medium", "High" };

        public static Transactions Generate()
        {
            return new Transactions
            {
                Amount = Math.Round((decimal)(_rng.NextDouble() * 1000 + 1), 2), // $1.00 - $1000.00
                Country = Countries[_rng.Next(Countries.Length)],
                PaymentMethod = PaymentMethods[_rng.Next(PaymentMethods.Length)],
                Channel = Channels[_rng.Next(Channels.Length)],
                RiskLevel = RiskLevels[_rng.Next(RiskLevels.Length)]
            };
        }

        public static List<Transactions> GenerateMany(int count)
        {
            return Enumerable.Range(0, count)
                .Select(_ => Generate())
                .ToList();
        }
    }
}
