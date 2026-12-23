namespace PharmaFlow.Api.Models;

public record BranchRevenue(
    string BranchId,
    string BranchName,
    string City,
    long Transactions,
    decimal Revenue
);

public record MedicineRevenue(
    string MedicineId,
    string MedicineName,
    string Category,
    long UnitsSold,
    decimal Revenue
);

public record SupplierSpending(
    string SupplierId,
    string SupplierName,
    string City,
    long TotalOrders,
    decimal TotalSpend
);