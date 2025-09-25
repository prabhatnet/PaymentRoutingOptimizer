namespace PaymentRoutingOptimizer.Models
{
    public class Transactions
    {
        public decimal Amount { get; set; }
        public string Country { get; set; } = "";
        public string Currency { get; set; } = "";
        public string PaymentMethod { get; set; } = ""; // Credit, Debit, Wallet
        public string Channel { get; set; } = "";       // Web, Mobile, CallCenter
        public string RiskLevel { get; set; } = "";     // Low, Medium, High
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public bool ApprovalStatus { get; set; }
    }
}
