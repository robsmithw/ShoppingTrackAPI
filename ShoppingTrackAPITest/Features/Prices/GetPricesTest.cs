using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Threading;
using System.Globalization;

using Xunit;

using ShoppingTrackAPI.Models;
using ShoppingTrackAPITest.Setup;
using ShoppingTrackAPI.Features.Prices;

namespace ShoppingTrackAPITest.Features.Prices
{
    [Collection("api")]
    public class GetPricesTest
    {
        private readonly TestContext _testContext;
        private readonly CancellationToken _cancellationToken = CancellationToken.None;

        public GetPricesTest(TestContext context)
        {
            _testContext = context;
        }

        [Fact]
        public async Task GetPrices_ReturnsAllPrices()
        {
            // Act
            var response = await _testContext.Client.GetAsync("api/Prices", _cancellationToken);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var prices = await response.Content.ReadFromJsonAsync<List<PriceResponse>>();
            Assert.NotNull(prices);
        }

        [Fact]
        public async Task GetPrices_ByItemId_ReturnsPricesForItem()
        {
            // Arrange
            var item = GetDefaultItem("Apples");
            item.IsDeleted = false;
            var price = GetDefaultPrice(item.Id, item.UserId, item.CurrentStoreId);

            await _testContext.DbContext.Items.AddAsync(item, _cancellationToken);
            await _testContext.DbContext.Prices.AddAsync(price, _cancellationToken);
            await _testContext.DbContext.SaveChangesAsync(_cancellationToken);

            // Act
            var response = await _testContext.Client.GetAsync($"api/Prices/{item.Id}", _cancellationToken);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var raw = await response.Content.ReadAsStringAsync(_cancellationToken);
            var prices = await response.Content.ReadFromJsonAsync<List<PriceResponse>>();

            Assert.NotNull(prices);
            Assert.Single(prices);
            Assert.Equal(price.Id, prices[0].Id);
            Assert.Equal(item.Id, prices[0].ItemId);
            Assert.Equal(price.CurrentPrice, prices[0].CurrentPrice);

            // Serialized contract check against docs/api-contract-baseline.md.
            ContractAssertions.AssertArrayElementPropertySet(raw,
                "id", "itemId", "userId", "currentPrice", "storeId", "dateOfPrice",
                "createdDate", "modifiedDate", "isDeleted");
        }

        [Fact]
        public async Task GetEstimate_ForUserWithUnpurchasedItems_ReturnsPriceSum()
        {
            // Arrange
            var item = GetDefaultItem("EstimateItem");
            item.Purchased = false;
            var price = GetDefaultPrice(item.Id, item.UserId, item.CurrentStoreId);
            price.CurrentPrice = 2.5m;

            await _testContext.DbContext.Items.AddAsync(item, _cancellationToken);
            await _testContext.DbContext.Prices.AddAsync(price, _cancellationToken);
            await _testContext.DbContext.SaveChangesAsync(_cancellationToken);

            // Act
            var response = await _testContext.Client.GetAsync(
                $"api/Prices/Estimate?userId={item.UserId}", _cancellationToken);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var raw = await response.Content.ReadAsStringAsync(_cancellationToken);
            var estimate = decimal.Parse(raw.Trim('"'), CultureInfo.InvariantCulture);
            Assert.Equal(2.5m, estimate);
        }

        private Price GetDefaultPrice(Guid itemId, Guid userId, Guid storeId) =>
            new Price()
            {
                CurrentPrice = (decimal)2.18,
                ItemId = itemId,
                UserId = userId,
                StoreId = storeId,
                DateOfPrice = DateTime.UtcNow
            };

        private Item GetDefaultItem(string name) =>
            new Item()
            {
                Id = Guid.NewGuid(),
                Name = name,
                UserId = Guid.NewGuid(),
                PreviousPrice = (decimal)1.98,
                LastStoreId = Guid.NewGuid(),
                CurrentStoreId = Guid.NewGuid()
            };
    }
}
