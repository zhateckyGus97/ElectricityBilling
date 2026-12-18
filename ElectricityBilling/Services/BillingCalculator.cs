using ElectricityBilling.Models;

namespace ElectricityBilling.Services
{
    public sealed class BillingCalculator
    {
        public decimal Calculate(BillingData? billingData)
        {
            if (billingData == null)
            {
                throw new ArgumentNullException(nameof(billingData));
            }

            if(billingData.ApartmentCount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(billingData.ApartmentCount), billingData.ApartmentCount, "Количество квартир должно быть больше нуля.");
            }

            decimal houseValue = billingData.HouseEndReading - billingData.HouseStartReading;
            decimal houseCost = houseValue * billingData.TariffValue;
            decimal commonCostDifference = houseCost - billingData.TotalApartmentsCost;
            decimal apartmentCostAdjustment = commonCostDifference / billingData.ApartmentCount;
            decimal totalAmount = billingData.ApartmentCost + apartmentCostAdjustment;

            return Math.Round(totalAmount, 2, MidpointRounding.AwayFromZero);
        }
    }
}
