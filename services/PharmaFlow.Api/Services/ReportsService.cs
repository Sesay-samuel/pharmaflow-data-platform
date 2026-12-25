using Npgsql;
using PharmaFlow.Api.Models;

namespace PharmaFlow.Api.Services;

public class ReportsService
{
    private readonly NpgsqlDataSource _dataSource;

    public ReportsService(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    // Branch revenue
    public async Task<List<BranchRevenue>> GetBranchRevenueAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                b.branch_id,
                b.branch_name,
                b.city,
                COUNT(r.sale_id) AS transactions,
                COALESCE(SUM(r.total_amount), 0) AS revenue
            FROM branches b
            LEFT JOIN retail_sales r
                ON b.branch_id = r.branch_id
            GROUP BY b.branch_id, b.branch_name, b.city
            ORDER BY revenue DESC;
            """;

        var results = new List<BranchRevenue>();

        await using var command =
            _dataSource.CreateCommand(sql);

        await using var reader =
            await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            results.Add(new BranchRevenue(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetInt64(3),
                reader.GetDecimal(4)
            ));
        }

        return results;
    }

    // Medicine revenue
    public async Task<List<MedicineRevenue>> GetMedicineRevenueAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                m.medicine_id,
                m.medicine_name,
                m.category,
                COALESCE(SUM(r.quantity), 0) AS units_sold,
                COALESCE(SUM(r.total_amount), 0) AS revenue
            FROM medicines m
            LEFT JOIN retail_sales r
                ON m.medicine_id = r.medicine_id
            GROUP BY m.medicine_id, m.medicine_name, m.category
            ORDER BY revenue DESC;
            """;

        var results = new List<MedicineRevenue>();

        await using var command =
            _dataSource.CreateCommand(sql);

        await using var reader =
            await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            results.Add(new MedicineRevenue(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetInt64(3),
                reader.GetDecimal(4)
            ));
        }

        return results;
    }

    // Supplier spending
    public async Task<List<SupplierSpending>> GetSupplierSpendingAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                s.supplier_id,
                s.supplier_name,
                s.city,
                COUNT(w.order_id) AS total_orders,
                COALESCE(SUM(w.total_cost), 0) AS total_spend
            FROM suppliers s
            LEFT JOIN wholesale_orders w
                ON s.supplier_id = w.supplier_id
            GROUP BY s.supplier_id, s.supplier_name, s.city
            ORDER BY total_spend DESC;
            """;

        var results = new List<SupplierSpending>();

        await using var command =
            _dataSource.CreateCommand(sql);

        await using var reader =
            await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            results.Add(new SupplierSpending(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetInt64(3),
                reader.GetDecimal(4)
            ));
        }

        return results;
    }
}