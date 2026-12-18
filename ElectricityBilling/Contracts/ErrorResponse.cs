namespace ElectricityBilling.Contracts
{
    public sealed class ErrorResponse
    {
        public required string ErrorCode { get; init; }

        public required string Message { get; init; }
    }
}
