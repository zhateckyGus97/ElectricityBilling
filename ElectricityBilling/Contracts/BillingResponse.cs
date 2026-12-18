namespace ElectricityBilling.Contracts
{
    public sealed class BillingResponse
    {
        public required string AccountNumber { get; init; }

        public required string Address { get; init; }

        public decimal TotalAmount { get; init; }
    }
}
