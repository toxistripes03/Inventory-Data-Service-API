
using System.Data;
using Microsoft.Data.SqlClient;
using InventoryDataService.Models;

namespace InventoryDataService.Repositories
{
    public class ProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(IConfiguration configuration)
        {
            _connectionString = configuration
                .GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Database connection string is missing.");
        }

        // 1. Disconnected model using DataSet
        public List<Product> GetAllProducts()
        {
            var products = new List<Product>();

            using var connection =
                new SqlConnection(_connectionString);

            string query = "SELECT * FROM Products ORDER BY ProductId";

            using var adapter =
                new SqlDataAdapter(query, connection);

            using var dataSet = new DataSet();

            adapter.Fill(dataSet, "Products");

            foreach (DataRow row in dataSet.Tables["Products"]!.Rows)
            {
                products.Add(new Product
                {
                    ProductId = Convert.ToInt32(row["ProductId"]),
                    ProductName = row["ProductName"].ToString()!,
                    Category = row["Category"].ToString()!,
                    Price = Convert.ToDecimal(row["Price"]),
                    Quantity = Convert.ToInt32(row["Quantity"]),
                    CreatedAt = Convert.ToDateTime(row["CreatedAt"])
                });
            }

            return products;
        }

        // 2. Connected model - Get product by ID
        public Product? GetProductById(int id)
        {
            using var connection =
                new SqlConnection(_connectionString);

            string query =
                "SELECT * FROM Products WHERE ProductId = @Id";

            using var command = new SqlCommand(query, connection);

            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            connection.Open();

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Product
                {
                    ProductId = Convert.ToInt32(reader["ProductId"]),
                    ProductName = reader["ProductName"].ToString()!,
                    Category = reader["Category"].ToString()!,
                    Price = Convert.ToDecimal(reader["Price"]),
                    Quantity = Convert.ToInt32(reader["Quantity"]),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                };
            }

            return null;
        }

        // Helper method for parameterized queries
        private static void AddProductParameters(
            SqlCommand command, Product product)
        {
            command.Parameters.Add(
                "@ProductName", SqlDbType.NVarChar, 100)
                .Value = product.ProductName;

            command.Parameters.Add(
                "@Category", SqlDbType.NVarChar, 100)
                .Value = product.Category;

            var priceParameter = command.Parameters.Add(
                "@Price", SqlDbType.Decimal);

            priceParameter.Precision = 10;
            priceParameter.Scale = 2;
            priceParameter.Value = product.Price;

            command.Parameters.Add(
                "@Quantity", SqlDbType.Int)
                .Value = product.Quantity;
        }

        // 3. Create product with transaction
        public int AddProduct(Product product)
        {
            using var connection =
                new SqlConnection(_connectionString);

            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                string query = @"
                    INSERT INTO Products
                    (ProductName, Category, Price, Quantity)
                    OUTPUT INSERTED.ProductId
                    VALUES
                    (@ProductName, @Category, @Price, @Quantity)";

                using var command =
                    new SqlCommand(query, connection, transaction);

                AddProductParameters(command, product);

                int productId =
                    Convert.ToInt32(command.ExecuteScalar());

                InsertStockHistory(
                    connection, transaction,
                    productId, 0, product.Quantity, "Created");

                transaction.Commit();

                return productId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // 4. Update product with transaction
        public bool UpdateProduct(int id, Product product)
        {
            using var connection =
                new SqlConnection(_connectionString);

            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                string selectQuery = @"
                    SELECT Quantity
                    FROM Products WITH (UPDLOCK, HOLDLOCK)
                    WHERE ProductId = @Id";

                using var selectCommand =
                    new SqlCommand(
                        selectQuery, connection, transaction);

                selectCommand.Parameters.Add(
                    "@Id", SqlDbType.Int).Value = id;

                object? result = selectCommand.ExecuteScalar();

                if (result == null)
                {
                    transaction.Rollback();
                    return false;
                }

                int oldQuantity = Convert.ToInt32(result);

                string updateQuery = @"
                    UPDATE Products
                    SET ProductName = @ProductName,
                        Category = @Category,
                        Price = @Price,
                        Quantity = @Quantity
                    WHERE ProductId = @Id";

                using var updateCommand =
                    new SqlCommand(
                        updateQuery, connection, transaction);

                AddProductParameters(updateCommand, product);

                updateCommand.Parameters.Add(
                    "@Id", SqlDbType.Int).Value = id;

                updateCommand.ExecuteNonQuery();

                if (oldQuantity != product.Quantity)
                {
                    InsertStockHistory(
                        connection, transaction, id,
                        oldQuantity, product.Quantity, "Updated");
                }

                transaction.Commit();

                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // 5. Delete product
        public bool DeleteProduct(int id)
        {
            using var connection =
                new SqlConnection(_connectionString);

            string query =
                "DELETE FROM Products WHERE ProductId = @Id";

            using var command = new SqlCommand(query, connection);

            command.Parameters.Add(
                "@Id", SqlDbType.Int).Value = id;

            connection.Open();

            return command.ExecuteNonQuery() > 0;
        }

        // 6. Update stock with transaction
        public bool UpdateStock(int id, int newQuantity)
        {
            if (newQuantity < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(newQuantity));
            }

            using var connection =
                new SqlConnection(_connectionString);

            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                string selectQuery = @"
                    SELECT Quantity
                    FROM Products WITH (UPDLOCK, HOLDLOCK)
                    WHERE ProductId = @Id";

                using var selectCommand =
                    new SqlCommand(
                        selectQuery, connection, transaction);

                selectCommand.Parameters.Add(
                    "@Id", SqlDbType.Int).Value = id;

                object? result = selectCommand.ExecuteScalar();

                if (result == null)
                {
                    transaction.Rollback();
                    return false;
                }

                int oldQuantity = Convert.ToInt32(result);

                string updateQuery = @"
                    UPDATE Products
                    SET Quantity = @Quantity
                    WHERE ProductId = @Id";

                using var updateCommand =
                    new SqlCommand(
                        updateQuery, connection, transaction);

                updateCommand.Parameters.Add(
                    "@Quantity", SqlDbType.Int).Value = newQuantity;

                updateCommand.Parameters.Add(
                    "@Id", SqlDbType.Int).Value = id;

                updateCommand.ExecuteNonQuery();

                InsertStockHistory(
                    connection, transaction, id,
                    oldQuantity, newQuantity, "Stock Updated");

                transaction.Commit();

                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // Helper method to insert stock history
        private static void InsertStockHistory(
            SqlConnection connection,
            SqlTransaction transaction,
            int productId,
            int oldQuantity,
            int newQuantity,
            string action)
        {
            string query = @"
                INSERT INTO StockHistory
                (ProductId, OldQuantity, NewQuantity, Action)
                VALUES
                (@ProductId, @OldQuantity, @NewQuantity, @Action)";

            using var command =
                new SqlCommand(query, connection, transaction);

            command.Parameters.Add(
                "@ProductId", SqlDbType.Int).Value = productId;

            command.Parameters.Add(
                "@OldQuantity", SqlDbType.Int).Value = oldQuantity;

            command.Parameters.Add(
                "@NewQuantity", SqlDbType.Int).Value = newQuantity;

            command.Parameters.Add(
                "@Action", SqlDbType.NVarChar, 50).Value = action;

            command.ExecuteNonQuery();
        }

        // 7. Retrieve stock history
        public List<StockHistory> GetStockHistory(int productId)
        {
            var history = new List<StockHistory>();

            using var connection =
                new SqlConnection(_connectionString);

            string query = @"
                SELECT * FROM StockHistory
                WHERE ProductId = @ProductId
                ORDER BY UpdatedAt DESC, HistoryId DESC";

            using var command = new SqlCommand(query, connection);

            command.Parameters.Add(
                "@ProductId", SqlDbType.Int).Value = productId;

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                history.Add(new StockHistory
                {
                    HistoryId = Convert.ToInt32(reader["HistoryId"]),
                    ProductId = Convert.ToInt32(reader["ProductId"]),
                    OldQuantity = Convert.ToInt32(reader["OldQuantity"]),
                    NewQuantity = Convert.ToInt32(reader["NewQuantity"]),
                    Action = reader["Action"].ToString()!,
                    UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"])
                });
            }

            return history;
        }
    }
}
