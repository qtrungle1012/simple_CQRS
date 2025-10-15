// using System.Net;
// using System.Net.Http.Json;
// using FluentAssertions;
// using StockApi.Application.Features.Stocks.DTOs;
// using StockApi.Domain.Entities;



// namespace StockApi.IntegrationTests.ControllerTest
// {
//    public class StockControllerTests : IClassFixture<CustomWebApplicationFactory<Program>>
//     {
//         private readonly HttpClient _client;

//         public StockControllerTests(CustomWebApplicationFactory<Program> factory)
//         {
//             _client = factory.CreateClient();
//         }
//         [Fact]
//         public async Task CreateStock_ShouldReturnSuccess()
//         {
//             // Arrange
//             var newStock = new
//             {
//                 Symbol = "AAPL",
//                 CompanyName = "Apple Inc.",
//                 Purchase = 150,
//                 LastDiv = 0.82m,
//                 Industry = "Technology",
//                 MarketCap = 10000000000000
//             };

//             var response = await _client.PostAsJsonAsync("/api/v1/stock", newStock);

//             response.StatusCode.Should().Be(HttpStatusCode.OK);

//             var content = await response.Content.ReadFromJsonAsync<ApiResponse<Stock>>();
//             content.Should().NotBeNull();
//             content!.Code.Should().Be(1000);
//             content.Result!.Symbol.Should().Be("AAPL");
//         }

//         [Fact]
//         public async Task GetAllStocks_ShouldReturnList()
//         {
//             var response = await _client.GetAsync("/api/v1/stock");
//             response.EnsureSuccessStatusCode();

           
//             var result = await response.Content.ReadFromJsonAsync<ApiResponse<List<StockDto>>>();

//             result.Should().NotBeNull();
//             result!.Code.Should().Be(1000); 
//             result.Result.Should().NotBeNull();
//             result.Result.Should().NotBeEmpty(); 
//         }

//         [Fact]
//         public async Task UpdateStock_ShouldModifyExistingData()
//         {
//             // Create stock trước
//             var newStock = new
//             {
//                 Symbol = "MSFT",
//                 CompanyName = "Microsoft",
//                 Purchase = 1000,
//                 LastDiv = 1.5m,
//                 Industry = "Technology",
//                 MarketCap = 1800000000000
//             };
//             var createResponse = await _client.PostAsJsonAsync("/api/v1/stock", newStock);
//             var created = await createResponse.Content.ReadFromJsonAsync<ApiResponse<Stock>>();

//             var updateStock = new
//             {
//                 Id = created!.Result!.Id,
//                 Symbol = "MSFT",
//                 CompanyName = "Microsoft Corp",
//                 Purchase = 220,
//                 LastDiv = 1.6m,
//                 Industry = "Tech",
//                 MarketCap = 1900000000000
//             };

//             var updateResponse = await _client.PutAsJsonAsync($"/api/v1/stock/{updateStock.Id}", updateStock);
//             updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

//             var updated = await updateResponse.Content.ReadFromJsonAsync<ApiResponse<Stock>>();
//             updated!.Result!.CompanyName.Should().Be("Microsoft Corp");
//         }

//         [Fact]
//         public async Task DeleteStock_ShouldRemoveFromDb()
//         {
    
//             var newStock = new
//             {
//                 Symbol = "TSLA",
//                 CompanyName = "Tesla Inc.",
//                 Purchase = 250,
//                 LastDiv = 0.0m,
//                 Industry = "Automotive",
//                 MarketCap = 1000000000000
//             };
//             var createResponse = await _client.PostAsJsonAsync("/api/v1/stock", newStock);
//             var created = await createResponse.Content.ReadFromJsonAsync<ApiResponse<Stock>>();

          
//             var deleteResponse = await _client.DeleteAsync($"/api/v1/stock/{created!.Result!.Id}");
//             deleteResponse.StatusCode.Should().Be(HttpStatusCode.OK);

//             var deleted = await deleteResponse.Content.ReadFromJsonAsync<ApiResponse<int>>();
//             deleted!.Result.Should().Be(1);
//         }

//         private class ApiResponse<T>
//         {
//             public int Code { get; set; }
//             public T ?Result { get; set; }
//         }
//     }
// }