//using PaymentRoutingOptimizer.Models;
//using PaymentRoutingOptimizer.Services;

using PaymentRoutingOptimizer.Models;
using PaymentRoutingOptimizer.Services;

var builder = WebApplication.CreateBuilder(args);

// Setup gateways
var gateways = new List<Gateway>
{
    new Gateway { Name = "Cybersource", ApprovalRate = 0.80, FeePercentage = 0.022, LatencyMs = 200 },
    new Gateway { Name = "Stripe", ApprovalRate = 0.90, FeePercentage = 0.020, LatencyMs = 180 },
    new Gateway { Name = "Adyen", ApprovalRate = 0.88, FeePercentage = 0.028, LatencyMs = 100 }
};

// Register optimizer + router
var optimizer = new BanditOptimizer(gateways, epsilon: 0.1);
builder.Services.AddSingleton(optimizer);
builder.Services.AddSingleton(new RulesEngine(gateways));
builder.Services.AddSingleton<PaymentRouter>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
