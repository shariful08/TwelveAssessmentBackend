using TwelveAssessmentERPAPI.DTOs;

namespace TwelveAssessmentERPAPI.Services.Interfaces
{
    public interface IProductService
    {
        Task<int> CreateAsync(ProductCreateDTO dto);

        Task<IEnumerable<ProductGetDTO>> GetAllAsync();

        Task<ProductGetDTO?> GetByIdAsync(int id);
    }
}
