using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;

using Xunit;

using Microsoft.EntityFrameworkCore;

using ShoppingTrackAPI.Models;
using ShoppingTrackAPITest.Setup;
using ShoppingTrackAPI.Features.Items;

namespace ShoppingTrackAPITest.Features.Items
{
    /// <summary>
    /// HTTP coverage for the remaining Items routes: get by id, update, delete,
    /// and the by-store/user query.
    /// </summary>
    [Collection("api")]
    public class ItemRoutesTest
    {
        private readonly TestContext _testContext;
        private readonly CancellationToken _cancellationToken = CancellationToken.None;

        public ItemRoutesTest(TestContext context)
        {
            _testContext = context;
        }

        [Fact]
        public async Task GetItems_ById_ReturnsItemAndContractPayload()
        {
            var item = await AddItemToDatabaseAsync("RouteGetItem");

            var response = await _testContext.Client.GetAsync($"api/Items/{item.Id}", _cancellationToken);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var raw = await response.Content.ReadAsStringAsync(_cancellationToken);
            ContractAssertions.AssertObjectPropertySet(raw,
                "id", "userId", "name", "previousPrice", "lastStoreId", "currentStoreId",
                "purchased", "createdDate", "modifiedDate", "isDeleted");
            var payload = await response.Content.ReadFromJsonAsync<ItemResponse>();
            Assert.Equal(item.Id, payload.Id);
        }

        [Fact]
        public async Task GetItems_ById_WithUnknownId_ReturnsNotFound()
        {
            var response = await _testContext.Client.GetAsync($"api/Items/{Guid.NewGuid()}", _cancellationToken);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task PutItems_WithModifiedItem_ReturnsUpdatedItem()
        {
            var item = await AddItemToDatabaseAsync("RoutePutItem");

            var updatedItem = new ItemRequest(
                Id: item.Id,
                UserId: item.UserId,
                Name: "RoutePutItemRenamed",
                PreviousPrice: item.PreviousPrice,
                LastStoreId: item.LastStoreId,
                CurrentStoreId: item.CurrentStoreId,
                Purchased: true,
                CreatedDate: item.CreatedDate,
                ModifiedDate: null,
                IsDeleted: false);

            var response = await _testContext.Client.PutAsJsonAsync($"api/Items/{item.Id}", updatedItem, _cancellationToken);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var payload = await response.Content.ReadFromJsonAsync<ItemResponse>();
            Assert.Equal("RoutePutItemRenamed", payload.Name);
            Assert.True(payload.Purchased);
        }

        [Fact]
        public async Task PutItems_WithMismatchedId_ReturnsBadRequest()
        {
            var item = await AddItemToDatabaseAsync("RoutePutMismatchItem");

            var updatedItem = new ItemRequest(
                Id: null,
                UserId: item.UserId,
                Name: item.Name,
                PreviousPrice: item.PreviousPrice,
                LastStoreId: item.LastStoreId,
                CurrentStoreId: item.CurrentStoreId,
                Purchased: false,
                CreatedDate: item.CreatedDate,
                ModifiedDate: null,
                IsDeleted: false);

            var response = await _testContext.Client.PutAsJsonAsync($"api/Items/{Guid.NewGuid()}", updatedItem, _cancellationToken);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task DeleteItems_WithKnownId_ReturnsDeletedItem()
        {
            var item = await AddItemToDatabaseAsync("RouteDeleteItem");

            var response = await _testContext.Client.DeleteAsync($"api/Items/{item.Id}", _cancellationToken);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var payload = await response.Content.ReadFromJsonAsync<ItemResponse>();
            Assert.True(payload.IsDeleted);
            // Read back with AsNoTracking: the seeding added this entity to the
            // shared context's change tracker, and a tracking query would
            // surface the stale in-memory values instead of the row updated
            // by the API's own scoped context.
            var storedItem = await _testContext.DbContext.Items
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == item.Id, _cancellationToken);
            Assert.True(storedItem.IsDeleted);
        }

        [Fact]
        public async Task GetItemsByStoreId_ReturnsUserItemsForStore()
        {
            var userId = Guid.NewGuid();
            var matchingStoreId = Guid.NewGuid();
            var otherStoreId = Guid.NewGuid();

            var items = new List<Item>
            {
                GetItem("StoreRouteA", userId, matchingStoreId),
                GetItem("StoreRouteB", userId, otherStoreId),
                GetItem("StoreRouteC", Guid.NewGuid(), matchingStoreId)
            };
            await _testContext.DbContext.Items.AddRangeAsync(items, _cancellationToken);
            await _testContext.DbContext.SaveChangesAsync(_cancellationToken);

            var response = await _testContext.Client.GetAsync(
                $"api/Items/GetItemsByStoreId?storeId={matchingStoreId}&userId={userId}", _cancellationToken);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var payload = await response.Content.ReadFromJsonAsync<List<ItemResponse>>();
            Assert.NotNull(payload);
            var returnedNames = payload.Select(x => x.Name).ToList();
            Assert.Contains("StoreRouteA", returnedNames);
            Assert.DoesNotContain("StoreRouteB", returnedNames);
            Assert.DoesNotContain("StoreRouteC", returnedNames);
        }

        private async Task<Item> AddItemToDatabaseAsync(string name)
        {
            var item = GetItem(name, Guid.NewGuid(), Guid.NewGuid());
            await _testContext.DbContext.Items.AddAsync(item, _cancellationToken);
            await _testContext.DbContext.SaveChangesAsync(_cancellationToken);
            return item;
        }

        private static Item GetItem(string name, Guid userId, Guid storeId) =>
            new Item()
            {
                Name = name,
                UserId = userId,
                PreviousPrice = (decimal)1.98,
                LastStoreId = storeId,
                CurrentStoreId = storeId
            };
    }
}
