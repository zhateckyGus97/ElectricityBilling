using ElectricityBilling.Models;
using Npgsql;

namespace ElectricityBilling.Repositories
{
    public class BillingRepository : IBillingRepository
    {
        private readonly NpgsqlDataSource _dataSource;

        public BillingRepository(NpgsqlDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        public async Task<BillingData?> GetBillingDataAsync(string accountNumber, DateOnly startPeriod, DateOnly endPeriod, CancellationToken cancellationToken = default)
        {
            var command = _dataSource.CreateCommand("SELECT * FROM testrsch.get_billing_data($1, $2, $3)");

            command.Parameters.Add(new NpgsqlParameter {Value = accountNumber });
            command.Parameters.Add(new NpgsqlParameter { Value = startPeriod });
            command.Parameters.Add(new NpgsqlParameter { Value = endPeriod });

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            return new BillingData
            {
                AccountNumber = reader.GetString(reader.GetOrdinal("account_number")),
                Address = reader.GetString(reader.GetOrdinal("address")),
                ApartmentCost = reader.GetDecimal(reader.GetOrdinal("apartment_cost")),
                TotalApartmentsCost = reader.GetDecimal(reader.GetOrdinal("total_apartments_cost")),
                ApartmentCount = reader.GetInt64(reader.GetOrdinal("apartment_count")),
                HouseStartReading = reader.GetDecimal(reader.GetOrdinal("house_start_reading")),
                HouseEndReading = reader.GetDecimal(reader.GetOrdinal("house_end_reading")),
                TariffValue = reader.GetDecimal(reader.GetOrdinal("tariff_value"))
            };
        }
    }
}
