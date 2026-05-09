using System.Data.SqlClient;
using TwelveAssessmentERPAPI.Models;
using TwelveAssessmentERPAPI.Repositories.Interfaces;

namespace TwelveAssessmentERPAPI.Repositories.Implementation
{
    public class ProductRepository : IProductRepository
    {
        private readonly IConfiguration _configuration;

        public ProductRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));
        }

        public async Task<int> CreateAsync(ProductModel product)
        {
            const string query = @"
            INSERT INTO Products(Name, Price, Stock)
            OUTPUT INSERTED.Id
            VALUES(@Name, @Price, @Stock)";

            await using var connection = GetConnection();
            await using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", product.ProductName);
            command.Parameters.AddWithValue("@Price", product.ProductPrice);
            command.Parameters.AddWithValue("@Stock", product.ProductStock);

            await connection.OpenAsync();

            var result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }

        public async Task<IEnumerable<ProductModel>> GetAllAsync()
        {
            var products = new List<ProductModel>();

            const string query = @"SELECT * FROM Products";

            await using var connection = GetConnection();
            await using var command = new SqlCommand(query, connection);

            await connection.OpenAsync();

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                products.Add(new ProductModel
                {
                    ProductId = Convert.ToInt32(reader["Id"]),
                    ProductName = reader["Name"].ToString()!,
                    ProductPrice = Convert.ToDecimal(reader["Price"]),
                    ProductStock = Convert.ToInt32(reader["Stock"]),
                    CreatedBy = reader["CreatedBy"].ToString(),
                    CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                });
            }

            return products;
        }

        public async Task<ProductModel?> GetByIdAsync(int id)
        {
            const string query = @"SELECT * FROM Products WHERE Id = @Id";

            await using var connection = GetConnection();
            await using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            await connection.OpenAsync();

            await using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new ProductModel
                {
                    ProductId = Convert.ToInt32(reader["ProductId"]),
                    ProductName = reader["ProductName"].ToString()!,
                    ProductPrice = Convert.ToDecimal(reader["ProductPrice"]),
                    ProductStock = Convert.ToInt32(reader["ProductStock"]),
                    CreatedBy = reader["CreatedBy"].ToString(),
                    CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                };
            }

            return null;
        }
    }
}
