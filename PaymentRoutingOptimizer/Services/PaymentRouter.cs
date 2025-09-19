using PaymentRoutingOptimizer.Models;

namespace PaymentRoutingOptimizer.Services
{
    public class PaymentRouter
    {
        private readonly BanditOptimizer _optimizer;
        private readonly RulesEngine _rulesEngine;

        public PaymentRouter(BanditOptimizer optimizer, RulesEngine rulesEngine)
        {
            _optimizer = optimizer;
            _rulesEngine = rulesEngine;
        }

        public (Gateway gateway, bool approved, decimal fee) Route(Transactions tx)
        {

            // First, validate the transaction using RulesEngine
            if (!_rulesEngine.Validate(tx))
            {
                // Transaction is blocked by rules
                return (null, false, 0m);
            }

            // If valid, select the best gateway using RulesEngine
            var gateway = _rulesEngine.SelectBestGateway(tx);

            // Process the transaction (simulate approval and fee calculation)
            bool approved = gateway.Process(tx);
            decimal fee = gateway.CalculateFee(tx);

            // Optionally update optimizer (if you want to keep learning)
            _optimizer.UpdateReward(gateway, tx, approved);
            _optimizer.SaveStats(); // Persist the updated rewards and counts

            return (gateway, approved, fee);
        }
    }
}
