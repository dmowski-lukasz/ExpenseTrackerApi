using ExpenseTrackerApi.Data;
using ExpenseTrackerApi.DTOs;
using ExpenseTrackerApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerApi.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly ApplicationDbContext _dbContext;

        public ExpenseService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<ExpenseDto>> GetAllAsync(int userId)
        {
            var expenses = await _dbContext.Expenses
                .Where(x => x.UserId == userId)
                .Include(x => x.Category)
                .ToListAsync();

            var expensesDtos = expenses.Select(e => new ExpenseDto
            {
                Id = e.Id,
                Amount = e.Amount,
                Description = e.Description,
                CategoryName = e.Category.Name

            }).ToList();

            return expensesDtos;
        }

        public async Task<ExpenseDto?> GetByIdAsync(int id, int userId)
        {
            var expense = await _dbContext.Expenses
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

            if (expense is null)
            {
                return null;
            }

            var expenseDto = new ExpenseDto
            {
                Id = expense.Id,
                Amount = expense.Amount,
                Description = expense.Description,
                CategoryName = expense.Category.Name
            };

            return expenseDto;
        }

        public async Task<ExpenseDto?> CreateAsync(CreateExpenseDto dto, int userId)
        {
            var categoryExists = await _dbContext.Categories
                .AnyAsync(c => c.Id == dto.CategoryId);

            if (categoryExists == false)
            {
                return null;
            }

            var expense = new Expense
            {
                Amount = dto.Amount,
                Description = dto.Description,
                Date = dto.Date,
                CategoryId= dto.CategoryId,
                UserId = userId

            };

            _dbContext.Expenses.Add(expense);

            await _dbContext.SaveChangesAsync();

            var savedExpense = await _dbContext.Expenses
                .Include(x => x.Category)
                .FirstAsync(x => x.Id == expense.Id);

            var expenseDto = new ExpenseDto
            {
                Id = savedExpense.Id,
                Amount = savedExpense.Amount,
                Description = savedExpense.Description,
                CategoryName = savedExpense.Category.Name
            };

            return expenseDto;
        }

        public async Task<bool> DeleteAsync(int id, int userId)
        {
            var expense = await _dbContext.Expenses
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

            if (expense is null)
            {
                return false;
            }

            _dbContext.Expenses.Remove(expense);

            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<ExpenseDto?> UpdateAsync(int id, UpdateExpenseDto dto, int userId)
        {

            var expense = await _dbContext.Expenses
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

            if (expense is null)
            {
                return null;
            }

            var categoryExists = await _dbContext.Categories
                .AnyAsync(c => c.Id == dto.CategoryId);

            if (categoryExists == false)
            {
                return null;
            }

            expense.Amount = dto.Amount;
            expense.Description = dto.Description;
            expense.Date = dto.Date;
            expense.CategoryId = dto.CategoryId;

            await _dbContext.SaveChangesAsync();

            var updatedExpense = await _dbContext.Expenses
                .Include(x => x.Category)
                .FirstAsync(x => x.Id == expense.Id);

            var expenseDto = new ExpenseDto
            {
                Id = updatedExpense.Id,
                Amount = updatedExpense.Amount,
                Description = updatedExpense.Description,
                CategoryName = updatedExpense.Category.Name
            };

            return expenseDto;
        }
    }

}
