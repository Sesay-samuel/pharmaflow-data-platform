using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace PharmaFlow.Api.Tests;

public class ApiIntegrationTests : IDisposable
{
    private readonly HttpClient _client = new()
    {
        BaseAddress = new Uri("http://127.0.0.1:5090")
    };

    // Test 1: API health and database connectivity
    [Fact]
    public async Task HealthEndpoint_ReturnsHealthy()
    {
        var result = await _client
            .GetFromJsonAsync<JsonElement>("/api/health");

        Assert.Equal("Healthy",
            result.GetProperty("status").GetString());

        Assert.Equal("Connected",
            result.GetProperty("database").GetString());
    }

    // Tests 2-4: Expected reporting record counts
    [Theory]
    [InlineData("/api/reports/branches", 8)]
    [InlineData("/api/reports/medicines", 30)]
    [InlineData("/api/reports/suppliers", 12)]
    public async Task Reports_ReturnExpectedRecordCount(
        string endpoint,
        int expectedCount)
    {
        var result = await _client
            .GetFromJsonAsync<JsonElement>(endpoint);

        Assert.Equal(expectedCount, result.GetArrayLength());
    }

    // Test 5: Revenue reconciliation
    [Fact]
    public async Task BranchAndMedicineRevenue_ShouldMatch()
    {
        var branches = await _client
            .GetFromJsonAsync<JsonElement>("/api/reports/branches");

        var medicines = await _client
            .GetFromJsonAsync<JsonElement>("/api/reports/medicines");

        var branchRevenue = branches.EnumerateArray()
            .Sum(item => item.GetProperty("revenue").GetDecimal());

        var medicineRevenue = medicines.EnumerateArray()
            .Sum(item => item.GetProperty("revenue").GetDecimal());

        Assert.True(branchRevenue > 0);
        Assert.Equal(branchRevenue, medicineRevenue);
    }

    // Test 6: Retail transaction reconciliation
    [Fact]
    public async Task BranchReports_ReturnExpectedTransactions()
    {
        var branches = await _client
            .GetFromJsonAsync<JsonElement>("/api/reports/branches");

        var transactions = branches.EnumerateArray()
            .Sum(item => item.GetProperty("transactions").GetInt64());

        Assert.Equal(10000L, transactions);
    }

    // Test 7: Wholesale order reconciliation
    [Fact]
    public async Task SupplierReports_ReturnExpectedOrders()
    {
        var suppliers = await _client
            .GetFromJsonAsync<JsonElement>("/api/reports/suppliers");

        var orders = suppliers.EnumerateArray()
            .Sum(item => item.GetProperty("totalOrders").GetInt64());

        Assert.Equal(3000L, orders);
    }

    public void Dispose()
    {
        _client.Dispose();
    }
}