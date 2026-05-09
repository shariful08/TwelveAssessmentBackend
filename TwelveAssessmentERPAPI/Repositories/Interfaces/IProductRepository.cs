using TwelveAssessmentERPAPI.Models;

namespace TwelveAssessmentERPAPI.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<int> CreateAsync(ProductModel product);

        Task<IEnumerable<ProductModel>> GetAllAsync();

        Task<ProductModel?> GetByIdAsync(int id);
    }
}
