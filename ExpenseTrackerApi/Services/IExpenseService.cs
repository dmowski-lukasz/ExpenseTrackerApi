using ExpenseTrackerApi.DTOs;
using ExpenseTrackerApi.Entities;

namespace ExpenseTrackerApi.Services
{
    public interface IExpenseService
    {
        Task<List<ExpenseDto>> GetAllAsync(int userId);

        Task<ExpenseDto?> GetByIdAsync(int id, int userId);

        Task<ExpenseDto?> CreateAsync(CreateExpenseDto dto, int userId);

        Task<bool> DeleteAsync(int id, int userId);

        Task<ExpenseDto?> UpdateAsync(int id, UpdateExpenseDto dto, int userId);

    }
}

