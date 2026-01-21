using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Json;

namespace UI.Services
{
    public sealed class ApiClient
    {
        private readonly HttpClient _http;
        public ApiClient(HttpClient http) => _http = http;

        public Task<List<ExpenseVm>?> GetExpenses(int year, int month)
            => _http.GetFromJsonAsync<List<ExpenseVm>>($"api/expenses/{year}/{month}");

        public Task CreateExpense(ExpenseCreateVm vm)
            => _http.PostAsJsonAsync("api/expenses", vm);

        public Task UpdateExpense(Guid id, ExpenseCreateVm vm)
            => _http.PutAsJsonAsync($"api/expenses/{id}", vm);

        public Task DeleteExpense(Guid id)
            => _http.DeleteAsync($"api/expenses/{id}");

        public Task<ReportSummaryVm?> GetSummary(int year, int month)
            => _http.GetFromJsonAsync<ReportSummaryVm>($"api/reports/{year}/{month}/summary");

        public async Task<ReceiptScanVm?> ScanReceiptAsync(IBrowserFile file)
        {
            using var content = new MultipartFormDataContent();
            var stream = file.OpenReadStream(maxAllowedSize: 20_000_000);
            content.Add(new StreamContent(stream), "File", file.Name);

            var resp = await _http.PostAsync("api/receipts/scan", content);
            resp.EnsureSuccessStatusCode();
            return await resp.Content.ReadFromJsonAsync<ReceiptScanVm>();
        }
    }

    public sealed record ExpenseVm(Guid id, DateOnly date, decimal amount, string merchant, string category, string notes);
    public sealed record ExpenseCreateVm(DateOnly date, decimal amount, string merchant, string category, string notes);

    public sealed record ReportSummaryVm(int year, int month, decimal total, List<CategoryTotalVm> byCategory);
    public sealed record CategoryTotalVm(string category, decimal total);

    public sealed record ReceiptScanVm(string rawText, string merchant, decimal? total, DateOnly? date, string? suggestedCategory);
}
