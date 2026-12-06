
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProfitGuard.Application.DTOs.Expenses;
using ProfitGuard.Application.Interfaces;

namespace ProfitGuard.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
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
            var expenses = await _expenseService.GetAllAsync();
            return Ok(expenses);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var expense = await _expenseService.GetByIdAsync(id);

            if (expense == null)
                return NotFound("Expense not found.");

            return Ok(expense);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ExpenseCreateDto dto)
        {
            var expense = await _expenseService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = expense.ExpenseId },
                expense
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ExpenseUpdateDto dto)
        {
            var result = await _expenseService.UpdateAsync(id, dto);

            if (!result)
                return NotFound("Expense not found.");

            return Ok("Expense updated successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _expenseService.DeleteAsync(id);

            if (!result)
                return NotFound("Expense not found.");

            return Ok("Expense deleted successfully.");
        }
    }
}
