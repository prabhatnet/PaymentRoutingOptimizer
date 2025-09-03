namespace PaymentRoutingOptimizer.Models
{
    public class Gateway
    {
        public string Name { get; set; } = "";
        public double ApprovalRate { get; set; } // e.g., 0.95 = 95%
        public double FeePercentage { get; set; } // e.g., 0.025 = 2.5%
        public int LatencyMs { get; set; }

        private static Random _rng = new Random();

        public bool Process(Transactions tx)
        {
            // Random outcome based on approval rate
            return _rng.NextDouble() <= ApprovalRate;
        }

        public decimal CalculateFee(Transactions tx)
        {
            return tx.Amount * (decimal)FeePercentage;
        }
    }
}
