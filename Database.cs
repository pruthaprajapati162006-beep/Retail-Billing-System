using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace RetailBillingSystem
{
    /// <summary>
    /// Centralized ADO.NET helper for database operations.
    /// </summary>
    public class Database : IDisposable
    {
        private readonly SqlConnection _connection;

        public Database()
        {
            string connString = ConfigurationManager.ConnectionStrings["RetailBillingConnection"].ConnectionString;
            _connection = new SqlConnection(connString);
        }

        public SqlConnection Connection => _connection;

        public void Open()
        {
            if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();
            }
        }

        public void Close()
        {
            if (_connection.State != ConnectionState.Closed)
            {
                _connection.Close();
            }
        }

        public void Dispose()
        {
            Close();
            _connection.Dispose();
        }

        /// <summary>
        /// Validates user credentials from Users table.
        /// </summary>
        public bool ValidateUser(string username, string password)
        {
            const string query = "SELECT COUNT(1) FROM Users WHERE Username = @Username AND Password = @Password";

            using (var cmd = new SqlCommand(query, _connection))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        /// <summary>
        /// Returns all products as DataTable.
        /// </summary>
        public DataTable GetProducts()
        {
            const string query = "SELECT ProductID, ProductName, Price, Quantity FROM Products";
            using (var adapter = new SqlDataAdapter(query, _connection))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        /// <summary>
        /// Inserts a product.
        /// </summary>
        public void AddProduct(string name, decimal price, int quantity)
        {
            const string query = "INSERT INTO Products (ProductName, Price, Quantity) VALUES (@Name, @Price, @Quantity)";
            using (var cmd = new SqlCommand(query, _connection))
            {
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Updates a product.
        /// </summary>
        public void UpdateProduct(int id, string name, decimal price, int quantity)
        {
            const string query = "UPDATE Products SET ProductName = @Name, Price = @Price, Quantity = @Quantity WHERE ProductID = @Id";
            using (var cmd = new SqlCommand(query, _connection))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Deletes a product.
        /// </summary>
        public void DeleteProduct(int id)
        {
            const string query = "DELETE FROM Products WHERE ProductID = @Id";
            using (var cmd = new SqlCommand(query, _connection))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Saves a bill and its items in a transaction. Returns new BillID.
        /// </summary>
        public int SaveBill(DateTime billDate, decimal totalAmount, DataTable billItems)
        {
            Open();
            using (var transaction = _connection.BeginTransaction())
            {
                try
                {
                    int billId;
                    const string insertBill = "INSERT INTO Bills (BillDate, TotalAmount) OUTPUT INSERTED.BillID VALUES (@BillDate, @TotalAmount)";
                    using (var cmdBill = new SqlCommand(insertBill, _connection, transaction))
                    {
                        cmdBill.Parameters.AddWithValue("@BillDate", billDate);
                        cmdBill.Parameters.AddWithValue("@TotalAmount", totalAmount);
                        billId = (int)cmdBill.ExecuteScalar();
                    }

                    const string insertItem = "INSERT INTO BillItems (BillID, ProductID, Quantity, Price) VALUES (@BillID, @ProductID, @Quantity, @Price)";
                    const string updateStock = "UPDATE Products SET Quantity = Quantity - @Quantity WHERE ProductID = @ProductID AND Quantity >= @Quantity";
                    foreach (DataRow row in billItems.Rows)
                    {
                        using (var cmdItem = new SqlCommand(insertItem, _connection, transaction))
                        {
                            cmdItem.Parameters.AddWithValue("@BillID", billId);
                            cmdItem.Parameters.AddWithValue("@ProductID", row["ProductID"]);
                            cmdItem.Parameters.AddWithValue("@Quantity", row["Quantity"]);
                            cmdItem.Parameters.AddWithValue("@Price", row["Price"]);
                            cmdItem.ExecuteNonQuery();
                        }

                        using (var cmdStock = new SqlCommand(updateStock, _connection, transaction))
                        {
                            cmdStock.Parameters.AddWithValue("@ProductID", row["ProductID"]);
                            cmdStock.Parameters.AddWithValue("@Quantity", row["Quantity"]);

                            int affected = cmdStock.ExecuteNonQuery();
                            if (affected == 0)
                            {
                                throw new InvalidOperationException("Insufficient stock available for one or more products.");
                            }
                        }
                    }

                    transaction.Commit();
                    return billId;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        /// <summary>
        /// Returns all bills.
        /// </summary>
        public DataTable GetBills()
        {
            const string query = "SELECT BillID, BillDate, TotalAmount FROM Bills ORDER BY BillDate DESC";
            using (var adapter = new SqlDataAdapter(query, _connection))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
    }
}

