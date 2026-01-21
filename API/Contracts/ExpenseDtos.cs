namespace API.Contracts
{
    public sealed record ExpenseCreateDto(
    DateOnly Date,
    decimal Amount,
    string Merchant,
    string Category,
    string Notes
);

    public sealed record ExpenseUpdateDto(
        DateOnly Date,
        decimal Amount,
        string Merchant,
        string Category,
        string Notes
    );

    public sealed record BudgetDto(int Year, int Month, decimal Limit);
}
