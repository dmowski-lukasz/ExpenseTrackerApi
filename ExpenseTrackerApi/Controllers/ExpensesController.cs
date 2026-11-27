using ExpenseTrackerApi.Data;
using ExpenseTrackerApi.DTOs;
using ExpenseTrackerApi.Entities;
using ExpenseTrackerApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ExpenseTrackerApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class ExpensesController : ControllerBase
    {
        private readonly IExpenseService _expenseService;

        public ExpensesController(IExpenseService expenseService)
        {
            _expenseService = expenseService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim is null)
            {
                return Unauthorized();
            }

            var userId = int.Parse(userIdClaim.Value);

            var expenses =
                await _expenseService.GetAllAsync(userId);

            return Ok(expenses);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim is null)
            {
                return Unauthorized();
            }

            var userId = int.Parse(userIdClaim.Value);

            var expense = await _expenseService.GetByIdAsync(id, userId);

            if (expense is null)
            {
                return NotFound();
            }

            return Ok(expense);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateExpenseDto dto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim is null)
            {
                return Unauthorized();
            }

            var userId = int.Parse(userIdClaim.Value);

            var createdExpense = await _expenseService.CreateAsync(dto, userId);

            if (createdExpense is null)
            {
                return BadRequest("Category does not exist");
            }

            return CreatedAtAction( 
                nameof(GetById), 
                new 
                { 
                    id = createdExpense.Id 
                },
                createdExpense);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim is null)
            {
                return Unauthorized();
            }

            var userId = int.Parse(userIdClaim.Value);

            var deleted = await _expenseService.DeleteAsync(id, userId);

            if (deleted == false)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateExpenseDto dto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim is null)
            {
                return Unauthorized();
            }

            var userId = int.Parse(userIdClaim.Value);

            var updatedExpense = await _expenseService.UpdateAsync(id, dto, userId);

            if (updatedExpense is null)
            {
                return NotFound();
            }

            return Ok(updatedExpense);
        }
    }
}
