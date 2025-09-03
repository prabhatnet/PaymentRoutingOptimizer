using PaymentRoutingOptimizer.Models;

namespace PaymentRoutingOptimizer.Services
{
    public class PaymentRouter
    {
        private readonly BanditOptimizer _optimizer;

        public PaymentRouter(BanditOptimizer optimizer)
        {
            _optimizer = optimizer;
        }

        public (Gateway gateway, bool approved, decimal fee) Route(Transactions tx)
        {
            var gateway = _optimizer.SelectBestGateway();
            var approved = gateway.Process(tx);
            var fee = gateway.CalculateFee(tx);

            _optimizer.UpdateReward(gateway, tx, approved);

            return (gateway, approved, fee);
        }
    }
}
