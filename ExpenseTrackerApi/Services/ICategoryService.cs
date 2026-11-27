using ExpenseTrackerApi.DTOs;
using ExpenseTrackerApi.Entities;

namespace ExpenseTrackerApi.Services
{
    public interface ICategoryService
    {
        Task<List<CategoryDto>> GetAllAsync();

        Task<CategoryDto> CreateAsync(CreateCategoryDto dto);
    }
}
