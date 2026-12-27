using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using ShoppingTrackAPIUnitTest.Setup;
using ShoppingTrackAPI.Features.Stores;
using ShoppingTrackAPI.Models;

using Xunit;

using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace ShoppingTrackAPIUnitTest.Features.Stores
{
    public class GetStoresTests : UnitTestBase<GetStoresHandler>
    {
        [Fact]
        public async Task OnGetStores_WithNoStores_ShouldReturnNoStores()
        {
            // Arrange
            var mocker = GetDefaultMocker();
            await using var context = GetDataContext();
            mocker.Use(typeof(ShoppingTrackContext), context);

            var handler = mocker.CreateInstance<GetStoresHandler>();

            // Act
            List<StoreResponse> result = await handler.HandleAsync(new GetStoresRequest(null), CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Count.Should().Be(0);
        }

        [Fact]
        public async Task OnGetStores_WithStoresPopulated_ShouldReturnAllStores()
        {
            // Arrange
            var mocker = GetDefaultMocker();
            await using var context = GetDataContext();
            mocker.Use(typeof(ShoppingTrackContext), context);

            var handler = mocker.CreateInstance<GetStoresHandler>();

            await context.Stores.AddAsync(new ShoppingTrackAPI.Models.Store
            {
                Id = Guid.NewGuid(),
                Name = "Kroger"
            }, CancellationToken.None);

            await context.SaveChangesAsync(CancellationToken.None);

            // Act
            List<StoreResponse> result = await handler.HandleAsync(new GetStoresRequest(null), CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Count.Should().Be(1);

            var store = result[0];
            store.Should().NotBeNull();
            store.Name.Should().Be("Kroger");
        }
    }
}
