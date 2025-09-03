using System.Transactions;
using Microsoft.AspNetCore.Mvc;
using PaymentRoutingOptimizer.Models;
using PaymentRoutingOptimizer.Services;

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
    }
}
