using API.Contracts;
using Application.Contracts;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/expenses")]
    public sealed class ExpensesController : ControllerBase
    {
        private readonly IExpenseRepository _repo;

        public ExpensesController(IExpenseRepository repo) => _repo = repo;

        [HttpGet("{year:int}/{month:int}")]
        public async Task<ActionResult<IReadOnlyList<Expense>>> GetMonth(int year, int month, CancellationToken ct)
            => Ok(await _repo.GetByMonthAsync(year, month, ct));

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ExpenseCreateDto dto, CancellationToken ct)
        {
            var e = new Expense(dto.Date, dto.Amount, dto.Merchant, dto.Category, dto.Notes);
            await _repo.AddAsync(e, ct);
            await _repo.SaveChangesAsync(ct);
            return CreatedAtAction(nameof(GetMonth), new { year = dto.Date.Year, month = dto.Date.Month }, e);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] ExpenseUpdateDto dto, CancellationToken ct)
        {
            var e = await _repo.GetAsync(id, ct);
            if (e is null) return NotFound();

            e.SetDate(dto.Date);
            e.SetAmount(dto.Amount);
            e.SetMerchant(dto.Merchant);
            e.SetCategory(dto.Category);
            e.SetNotes(dto.Notes);

            await _repo.UpdateAsync(e, ct);
            await _repo.SaveChangesAsync(ct);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
        {
            var e = await _repo.GetAsync(id, ct);
            if (e is null) return NotFound();
            await _repo.DeleteAsync(e, ct);
            await _repo.SaveChangesAsync(ct);
            return NoContent();
        }
    }
}
