using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Threading;

using Xunit;

using ShoppingTrackAPI.Models;
using ShoppingTrackAPITest.Setup;
using ShoppingTrackAPI.Features.Items;

namespace ShoppingTrackAPITest.Features.Items
{
    [Collection("api")]
    public class GetItemsTest
    {
        private readonly TestContext _testContext;
        private readonly CancellationToken _cancellationToken = CancellationToken.None;

        public GetItemsTest(TestContext context)
        {
            _testContext = context;
        }

        [Fact]
        public async Task GetItems_ReturnsAllNotDeletedItems()
        {
            var item = GetDefaultItem("Apples");
            item.IsDeleted = false;
            var deletedItem = GetDefaultItem("Meatballs");
            deletedItem.IsDeleted = true;

            await _testContext.DbContext.Items.AddRangeAsync(new List<Item>() { item, deletedItem }, _cancellationToken);
            await _testContext.DbContext.SaveChangesAsync(_cancellationToken);

            var response = await _testContext.Client.GetAsync("api/Items", _cancellationToken);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var raw = await response.Content.ReadAsStringAsync(_cancellationToken);
            var items = await response.Content.ReadFromJsonAsync<List<ItemResponse>>();

            Assert.NotNull(items);
            Assert.InRange(items.Count, 1, int.MaxValue);
            Assert.DoesNotContain(items, x => x.Name == deletedItem.Name && x.IsDeleted);

            // Serialized contract check against docs/api-contract-baseline.md.
            ContractAssertions.AssertArrayElementPropertySet(raw,
                "id", "userId", "name", "previousPrice", "lastStoreId", "currentStoreId",
                "purchased", "createdDate", "modifiedDate", "isDeleted");
        }

        private Item GetDefaultItem(string name) =>
            new Item()
            {
                Name = name,
                UserId = Guid.NewGuid(),
                PreviousPrice = (decimal)1.98,
                LastStoreId = Guid.NewGuid(),
                CurrentStoreId = Guid.NewGuid()
            };
    }
}
