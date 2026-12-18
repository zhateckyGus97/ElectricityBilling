namespace ElectricityBilling.Models
{
    public sealed class BillingData
    {
        public required string AccountNumber { get; init; }

        public required string Address { get; init; }

        public decimal ApartmentCost { get; init; }

        public decimal TotalApartmentsCost { get; init; }

        public long ApartmentCount { get; init; }

        public decimal HouseStartReading { get; init; }

        public decimal HouseEndReading { get; init; }

        public decimal TariffValue { get; init; }
    }
}
