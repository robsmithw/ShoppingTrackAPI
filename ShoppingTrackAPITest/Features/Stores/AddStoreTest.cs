using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Threading;

using Xunit;

using Microsoft.EntityFrameworkCore;

using ShoppingTrackAPITest.Setup;
using ShoppingTrackAPI.Features.Stores;

namespace ShoppingTrackAPITest.Features.Stores
{
    [Collection("api")]
    public class AddStoreTest
    {
        private readonly TestContext _testContext;
        private readonly CancellationToken _cancellationToken = CancellationToken.None;

        public AddStoreTest(TestContext context)
        {
            _testContext = context;
        }

        [Fact]
        public async Task PostStores_WithoutId_ReturnsCreatedStore()
        {
            // Arrange
            const string storeName = "testStore";
            var storeToAdd = new StoreRequest(
                Id: null,
                Name: storeName,
                CreatedDate: default,
                ModifiedDate: null,
                IsDeleted: false);

            // Act
            var response = await _testContext.Client.PostAsJsonAsync(
                "api/Stores", storeToAdd, _cancellationToken);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var storeCreated = await response.Content.ReadFromJsonAsync<StoreResponse>();
            Assert.NotNull(storeCreated);
            Assert.Equal(storeName, storeCreated.Name);
            Assert.True(storeCreated.Id != default);
            var storedStore = await _testContext.DbContext.Stores
                .FirstOrDefaultAsync(x => x.Name == storeName, CancellationToken.None);
            Assert.NotNull(storedStore);
            Assert.Equal(storeName, storedStore.Name);
            Assert.True(storedStore.Id != default);
        }
    }
}
