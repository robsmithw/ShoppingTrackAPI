using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;

using Xunit;

using ShoppingTrackAPITest.Setup;
using ShoppingTrackAPI.Features.Stores;

namespace ShoppingTrackAPITest.Features.Stores
{
    [Collection("api")]
    public class GetStoresTest
    {
        private readonly TestContext _testContext;
        private readonly CancellationToken _cancellationToken = CancellationToken.None;

        public GetStoresTest(TestContext context)
        {
            _testContext = context;
        }

        [Fact]
        public async Task GetStores_ReturnsAllStores()
        {
            // Act
            var response = await _testContext.Client.GetAsync("api/Stores", _cancellationToken);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var raw = await response.Content.ReadAsStringAsync(_cancellationToken);
            var stores = await response.Content.ReadFromJsonAsync<List<StoreResponse>>();

            Assert.NotNull(stores);
            Assert.InRange(stores.Count, 17, int.MaxValue);

            // Serialized contract check against docs/api-contract-baseline.md.
            ContractAssertions.AssertArrayElementPropertySet(raw,
                "id", "name", "createdDate", "modifiedDate", "isDeleted");
        }
    }
}
