using TwelveAssessmentERPAPI.DTOs;
using TwelveAssessmentERPAPI.Models;
using TwelveAssessmentERPAPI.Repositories.Interfaces;
using TwelveAssessmentERPAPI.Services.Interfaces;

namespace TwelveAssessmentERPAPI.Services.Implementation
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> CreateAsync(ProductCreateDTO dto)
        {
            var product = new ProductModel
            {
                ProductName = dto.ProductName.Trim(),
                ProductPrice = dto.ProductPrice,
                ProductStock = dto.ProductStock
            };

            return await _repository.CreateAsync(product);
        }

        public async Task<IEnumerable<ProductGetDTO>> GetAllAsync()
        {
            var products = await _repository.GetAllAsync();

            return products.Select(p => new ProductGetDTO
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                ProductPrice = p.ProductPrice,
                ProductStock = p.ProductStock
            });
        }

        public async Task<ProductGetDTO?> GetByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                return null;

            return new ProductGetDTO
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                ProductPrice = product.ProductPrice,
                ProductStock = product.ProductStock
            };
        }
    }
}
