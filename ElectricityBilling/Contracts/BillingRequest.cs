namespace ElectricityBilling.Contracts
{
    public sealed class BillingRequest
    {
        public string? AccountNumber { get; init; }

        public string? StartPeriod { get; init; }

        public string? EndPeriod { get; init; }
    }
}
