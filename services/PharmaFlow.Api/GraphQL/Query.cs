using HotChocolate;
using PharmaFlow.Api.Models;
using PharmaFlow.Api.Services;

namespace PharmaFlow.Api.GraphQL;

public class Query
{
    [GraphQLName("branchRevenue")]
    public Task<List<BranchRevenue>> GetBranchRevenueAsync(
        [Service] ReportsService reportsService,
        CancellationToken cancellationToken)
    {
        return reportsService
            .GetBranchRevenueAsync(cancellationToken);
    }

    [GraphQLName("medicineRevenue")]
    public Task<List<MedicineRevenue>> GetMedicineRevenueAsync(
        [Service] ReportsService reportsService,
        CancellationToken cancellationToken)
    {
        return reportsService
            .GetMedicineRevenueAsync(cancellationToken);
    }

    [GraphQLName("supplierSpending")]
    public Task<List<SupplierSpending>> GetSupplierSpendingAsync(
        [Service] ReportsService reportsService,
        CancellationToken cancellationToken)
    {
        return reportsService
            .GetSupplierSpendingAsync(cancellationToken);
    }
}