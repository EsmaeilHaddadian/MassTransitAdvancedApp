using MassTransit;
using Microsoft.Extensions.Logging;
using MassTransitAdvancedApp.Messages;
using System.Threading.Tasks;
//using MassTransit.Riders;
using Serilog;
using MassTransit.Transports;

namespace MassTransitAdvancedApp.Consumers
{
    public class OrderSubmittedConsumer : IConsumer<IOrderSubmitted>
    {
        private readonly ILogger<OrderSubmittedConsumer> _logger;

        public OrderSubmittedConsumer(ILogger<OrderSubmittedConsumer> logger)
        {
            _logger = logger;
        }

        public Task  Consume(ConsumeContext<IOrderSubmitted> context)
        {
            Console.WriteLine("Consume executed");
        
            Serilog.Log.Information("Received esm Order with Id: {OrderId} at {Timestamp}", context.Message.OrderId, context.Message.Timestamp);


            Log.ForContext<OrderSubmittedConsumer>()
            .Information("Received order {@OrderId} at {@Timestamp}", context.Message.OrderId, context.Message.Timestamp);


            return Task.CompletedTask;
        }
    }
}
