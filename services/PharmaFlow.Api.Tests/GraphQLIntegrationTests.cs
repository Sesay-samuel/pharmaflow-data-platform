using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace PharmaFlow.Api.Tests;

public class GraphQLIntegrationTests : IDisposable
{
    private readonly HttpClient _client = new()
    {
        BaseAddress = new Uri("http://127.0.0.1:5090")
    };

    private async Task<JsonElement> ExecuteQueryAsync(string query)
    {
        using var response = await _client.PostAsJsonAsync(
            "/graphql",
            new { query }
        );

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<JsonElement>();
    }

    // Tests 1-3: Verify GraphQL reporting datasets.
    [Theory]
    [InlineData("branchRevenue", "branchName", 8)]
    [InlineData("medicineRevenue", "medicineName", 30)]
    [InlineData("supplierSpending", "supplierName", 12)]
    public async Task GraphQL_ReturnsExpectedRecords(
        string field,
        string selectedField,
        int expectedCount)
    {
        var query = $"{{ {field} {{ {selectedField} }} }}";

        var result = await ExecuteQueryAsync(query);

        Assert.False(result.TryGetProperty("errors", out _));

        var records = result
            .GetProperty("data")
            .GetProperty(field);

        Assert.Equal(expectedCount, records.GetArrayLength());
    }

    // Test 4: Verify multiple datasets in one request.
    [Fact]
    public async Task GraphQL_CombinedQuery_ReturnsAllReports()
    {
        const string query = """
            query {
                branchRevenue {
                    branchName
                    revenue
                }
                medicineRevenue {
                    medicineName
                    revenue
                }
                supplierSpending {
                    supplierName
                    totalSpend
                }
            }
            """;

        var result = await ExecuteQueryAsync(query);

        Assert.False(result.TryGetProperty("errors", out _));

        var data = result.GetProperty("data");

        Assert.Equal(8,
            data.GetProperty("branchRevenue").GetArrayLength());

        Assert.Equal(30,
            data.GetProperty("medicineRevenue").GetArrayLength());

        Assert.Equal(12,
            data.GetProperty("supplierSpending").GetArrayLength());
    }

    // Test 5: Verify GraphQL field selection.
    [Fact]
    public async Task GraphQL_ReturnsOnlyRequestedFields()
    {
        const string query = """
            {
                branchRevenue {
                    branchName
                }
            }
            """;

        var result = await ExecuteQueryAsync(query);

        Assert.False(result.TryGetProperty("errors", out _));

        var branches = result
            .GetProperty("data")
            .GetProperty("branchRevenue");

        Assert.Equal(8, branches.GetArrayLength());

        foreach (var branch in branches.EnumerateArray())
        {
            Assert.True(
                branch.TryGetProperty("branchName", out _));

            Assert.False(
                branch.TryGetProperty("revenue", out _));
        }
    }

    // Test 6: Verify REST and GraphQL revenue consistency.
    [Fact]
    public async Task GraphQL_RevenueMatchesRestApi()
    {
        var restResult = await _client
            .GetFromJsonAsync<JsonElement>(
                "/api/reports/branches");

        var graphResult = await ExecuteQueryAsync("""
            {
                branchRevenue {
                    revenue
                }
            }
            """);

        Assert.False(
            graphResult.TryGetProperty("errors", out _));

        var graphBranches = graphResult
            .GetProperty("data")
            .GetProperty("branchRevenue");

        var restRevenue = restResult.EnumerateArray()
            .Sum(x => x.GetProperty("revenue").GetDecimal());

        var graphRevenue = graphBranches.EnumerateArray()
            .Sum(x => x.GetProperty("revenue").GetDecimal());

        Assert.True(graphRevenue > 0);
        Assert.Equal(restRevenue, graphRevenue);
    }

    // Test 7: Verify invalid GraphQL query handling.
    [Fact]
    public async Task GraphQL_InvalidField_ReturnsErrors()
    {
        using var response = await _client.PostAsJsonAsync(
            "/graphql",
            new
            {
                query = "{ invalidField }"
            }
        );

        var result = await response.Content
            .ReadFromJsonAsync<JsonElement>();

        Assert.True(result.TryGetProperty("errors", out var errors));
        Assert.True(errors.GetArrayLength() > 0);
    }

    public void Dispose()
    {
        _client.Dispose();
    }
}