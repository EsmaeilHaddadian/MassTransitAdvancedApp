using MassTransit;
using MassTransitAdvancedApp.Messages;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using System;
using System.Threading.Tasks;

namespace MassTransitAdvancedApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IPublishEndpoint _publishEndpoint;

        public OrdersController(IPublishEndpoint publishEndpoint)
        {
            _publishEndpoint = publishEndpoint;
        }

        [HttpPost]
        public async Task<IActionResult> SubmitOrder([FromBody] OrderSubmitModel model)
        {
            if (model == null || model.OrderId == Guid.Empty)
                return BadRequest("Invalid order data");

            await _publishEndpoint.Publish<IOrderSubmitted>(new
            {
                OrderId = model.OrderId,
                Timestamp = DateTime.UtcNow
            });

           
            return Ok("Order submitted");
        }
    }

    public class OrderSubmitModel
    {
        public Guid OrderId { get; set; }
    }
}
