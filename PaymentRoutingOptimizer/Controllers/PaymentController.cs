using System.Transactions;
using Microsoft.AspNetCore.Mvc;
using PaymentRoutingOptimizer.Models;
using PaymentRoutingOptimizer.Services;
using System.Text.Json;
using PaymentRoutingOptimizer.Helpers;


namespace PaymentRoutingOptimizer.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly PaymentRouter _router;

        public PaymentController(PaymentRouter router)
        {
            _router = router;
        }

        [HttpPost("routePayment")]
        public IActionResult RoutePayment([FromBody] Transactions tx)
        {
            var result = _router.Route(tx);
            return Ok(new
            {
                SelectedGateway = result.gateway.Name,
                Approved = result.approved,
                Fee = result.fee
            });
        }

        [HttpPost("generateTransactions")]
        public IActionResult GenerateTransactions([FromQuery] int count = 100)
        {
            var transactions = TransactionsGenerator.GenerateMany(count);

            // Get the project root by going up two directories from the bin folder
            var baseDir = AppContext.BaseDirectory;
            var projectRoot = Path.GetFullPath(Path.Combine(baseDir, "..", "..", ".."));

            var dataDir = Path.Combine(projectRoot, "Data");
            if (!Directory.Exists(dataDir))
                Directory.CreateDirectory(dataDir);

            var filePath = Path.Combine(dataDir, $"transactions.json");
            var options = new JsonSerializerOptions { WriteIndented = true };

            List<Transactions> allTransactions;
            if (System.IO.File.Exists(filePath))
            {
                // Read and deserialize existing transactions
                var existingJson = System.IO.File.ReadAllText(filePath);
                allTransactions = JsonSerializer.Deserialize<List<Transactions>>(existingJson) ?? new List<Transactions>();
            }
            else
            {
                allTransactions = new List<Transactions>();
            }

            // Append new transactions
            allTransactions.AddRange(transactions);

            // Serialize and overwrite the file
            System.IO.File.WriteAllText(filePath, JsonSerializer.Serialize(allTransactions, options));

            return Ok(new { Message = $"{count} transactions generated and appended.", File = filePath });

        }

    }
}
