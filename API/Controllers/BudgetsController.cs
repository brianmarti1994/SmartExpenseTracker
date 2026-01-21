using API.Contracts;
using Application.Contracts;
using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/budgets")]
    public sealed class BudgetsController : ControllerBase
    {
        private readonly IBudgetRepository _budgets;
        private readonly BudgetAlertService _alerts;

        public BudgetsController(IBudgetRepository budgets, BudgetAlertService alerts)
        {
            _budgets = budgets;
            _alerts = alerts;
        }

        [HttpGet("{year:int}/{month:int}")]
        public async Task<ActionResult> Get(int year, int month, CancellationToken ct)
        {
            var b = await _budgets.GetAsync(year, month, ct);
            return Ok(b);
        }

        [HttpPost]
        public async Task<ActionResult> Upsert([FromBody] BudgetDto dto, CancellationToken ct)
        {
            var b = new Budget(dto.Year, dto.Month, dto.Limit);
            await _budgets.UpsertAsync(b, ct);
            await _budgets.SaveChangesAsync(ct);
            return Ok();
        }

        [HttpGet("{year:int}/{month:int}/status")]
        public async Task<ActionResult> Status(int year, int month, CancellationToken ct)
        {
            var (over, total, limit) = await _alerts.CheckAsync(year, month, ct);
            return Ok(new { overBudget = over, total, limit });
        }
    }
}
