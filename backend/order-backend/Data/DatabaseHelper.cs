using order_backend.Models;
using System.Data.SqlClient;

namespace order_backend.Data
{
    public class DatabaseHelper
    {
        private readonly string _connectionString;

        public DatabaseHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public List<Order> GetAllOrders()
        {
            var orders = new List<Order>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var query = "SELECT * FROM Orders";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(new Order
                        {
                            OrderId = (int)reader["OrderId"],
                            CustomerName = reader["CustomerName"].ToString()!,
                            OrderDate = (DateTime)reader["OrderDate"],
                            Total = (decimal)reader["Total"]
                        });
                    }
                }
            }

            return orders;
        }

        // ✅ ADD NEW ORDER (POST)
        public void AddOrder(Order order)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = @"INSERT INTO Orders (CustomerName, OrderDate, Total)
                                 VALUES (@CustomerName, @OrderDate, @Total)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CustomerName", order.CustomerName);
                cmd.Parameters.AddWithValue("@OrderDate", order.OrderDate);
                cmd.Parameters.AddWithValue("@Total", order.Total);

                cmd.ExecuteNonQuery();
            }
        }

        // ✅ UPDATE
        public bool UpdateOrder(Order order)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string query = @"UPDATE Orders 
                             SET CustomerName = @CustomerName, 
                                 OrderDate = @OrderDate, 
                                 Total = @Total
                             WHERE OrderId = @OrderId";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CustomerName", order.CustomerName);
            cmd.Parameters.AddWithValue("@OrderDate", order.OrderDate);
            cmd.Parameters.AddWithValue("@Total", order.Total);
            cmd.Parameters.AddWithValue("@OrderId", order.OrderId);

            int rows = cmd.ExecuteNonQuery();
            return rows > 0; // true = success
        }

        // ✅ DELETE
        public bool DeleteOrder(int orderId)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string query = "DELETE FROM Orders WHERE OrderId = @OrderId";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@OrderId", orderId);

            int rows = cmd.ExecuteNonQuery();
            return rows > 0;
        }


    }
}
