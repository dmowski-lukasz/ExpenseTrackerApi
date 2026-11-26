using ExpenseTrackerApi.DTOs;
using ExpenseTrackerApi.Entities;

namespace ExpenseTrackerApi.Services;

public interface IExpenseService
{
    Task<List<ExpenseDto>> GetAllAsync();

    Task<ExpenseDto?> GetByIdAsync(int id);

    Task<ExpenseDto?> CreateAsync(CreateExpenseDto dto);

    Task<bool> DeleteAsync(int id);

    Task<ExpenseDto?> UpdateAsync(int id, UpdateExpenseDto dto);

}