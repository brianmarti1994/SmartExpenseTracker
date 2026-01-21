namespace API.Contracts
{

    public sealed class ReceiptScanRequest
    {
        public IFormFile File { get; set; } = default!;
    }
}
