using ExpenseTrackerApi.DTOs;
using ExpenseTrackerApi.Entities;

namespace ExpenseTrackerApi.Services
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllAsync();

        Task<Category> CreateAsync(CreateCategoryDto dto);
    }
}
