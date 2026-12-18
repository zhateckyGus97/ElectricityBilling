using ElectricityBilling.Contracts;
using ElectricityBilling.Repositories;

namespace ElectricityBilling.Services
{
    public class BillingService
    {
        private readonly IBillingRepository _repository;
        private readonly BillingCalculator _calculator;

        public BillingService(IBillingRepository repository, BillingCalculator calculator)
        {
            _repository = repository;
            _calculator = calculator;
        }

        public async Task<BillingResponse?> CalculateAsync(
        string accountNumber,
        DateOnly startPeriod,
        DateOnly endPeriod,
        CancellationToken cancellationToken = default)
        {
            var billingData = await _repository.GetBillingDataAsync(
                accountNumber,
                startPeriod,
                endPeriod,
                cancellationToken
            );

            if (billingData is null)
            {
                return null;
            }

            decimal totalAmount = _calculator.Calculate(billingData);

            return new BillingResponse
            {
                AccountNumber = billingData.AccountNumber,
                Address = billingData.Address,
                TotalAmount = totalAmount
            };
        }
    }
}
