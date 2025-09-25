using PaymentRoutingOptimizer.Models;

namespace PaymentRoutingOptimizer.Services
{
    public class RulesEngine
    {
        private List<Gateway> _gateways;

        public RulesEngine(List<Gateway> gateways)
        {
            _gateways = gateways;
        }

        public bool Validate(Models.Transactions tx)
        {
            // Example rule: Block high-risk transactions over $1000
            if (tx.RiskLevel == "High" && tx.Amount > 1000)
                return false;
            // Example rule: Only allow wallet payments from certain countries
            var restrictedCountries = new List<string> { "KOR", "JPN" };
            if (tx.PaymentMethod == "Wallet" && restrictedCountries.Contains(tx.Country))
                return false;
            // Add more rules as needed...
            return true; // If no rules block the transaction, it's approved
        }

        /// <summary>
        /// Selects the best gateway name based on transaction rules:
        /// - If amount < $50:
        ///     - If high-risk: Adyen
        ///     - Else: Stripe
        /// - Else: Cybersource
        /// </summary>
        public Gateway SelectBestGateway(Models.Transactions tx)
        {
            //Default to Cybersource for all USD transactions or Visa payments
            if (tx.Currency == "USD")
            {
                if (tx.Amount < 50) // Use Stripe as lower fees for small amounts
                {
                    if (tx.RiskLevel == "High") // But if high risk, use Adyen even if more expensive
                        return _gateways.First(g => g.Name == "Adyen");
                    else
                        return _gateways.First(g => g.Name == "Stripe");
                }
                return _gateways.First(g => g.Name == "Cybersource");
            }
            else
            {
                if (tx.RiskLevel == "High")
                    return _gateways.First(g => g.Name == "Adyen");
                else
                    return _gateways.First(g => g.Name == "Stripe");
            }
         
        }


    }
}
