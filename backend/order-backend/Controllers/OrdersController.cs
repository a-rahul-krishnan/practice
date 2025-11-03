using Microsoft.AspNetCore.Mvc;
using order_backend.Data;
using order_backend.Models;

namespace order_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly DatabaseHelper _db;


        public OrdersController(DatabaseHelper db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult GetAllOrders()
        {
            var orders = _db.GetAllOrders();
            return Ok(orders);
        }


        // ✅ POST: api/orders
        [HttpPost]
        public IActionResult AddOrder([FromBody] Order order)
        {
            if (order == null)
                return BadRequest("Order data is null.");

            if (string.IsNullOrEmpty(order.CustomerName) || order.Total < 0)
                return BadRequest("Invalid order details.");

            _db.AddOrder(order);

            return Ok(new
            {
                message = "Order added successfully!",
                data = order
            });
        }

        // ✅ PUT: api/orders/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateOrder(int id, [FromBody] Order order)
        {
            if (order == null)
                return BadRequest("Invalid order data.");

            order.OrderId = id; // ensure id from route is used

            bool updated = _db.UpdateOrder(order);

            if (updated)
                return Ok(new { message = $"Order {id} updated successfully." });
            else
                return NotFound(new { message = $"Order {id} not found." });
        }

        // ✅ DELETE: api/orders/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id)
        {
            bool deleted = _db.DeleteOrder(id);

            if (deleted)
                return Ok(new { message = $"Order {id} deleted successfully." });
            else
                return NotFound(new { message = $"Order {id} not found." });
        }
    }
}
