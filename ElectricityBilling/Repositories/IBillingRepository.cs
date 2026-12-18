using ElectricityBilling.Models;

namespace ElectricityBilling.Repositories
{
    public interface IBillingRepository
    {
        Task<BillingData?> GetBillingDataAsync(
            string accountNumber,
            DateOnly startPeriod,
            DateOnly endPeriod,
            CancellationToken cancellationToken = default);
    }
}
