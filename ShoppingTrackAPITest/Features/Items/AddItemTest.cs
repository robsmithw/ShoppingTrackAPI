using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Threading;

using Microsoft.EntityFrameworkCore;

using Xunit;

using ShoppingTrackAPI.Models;
using ShoppingTrackAPITest.Setup;
using ShoppingTrackAPI.Features.Items;

namespace ShoppingTrackAPITest.Features.Items
{
    [Collection("api")]
    public class AddItemTest
    {
        private readonly TestContext _testContext;
        private readonly CancellationToken _cancellationToken = CancellationToken.None;
        private readonly string _itemExistErrorMessage = "The item already exist for this user and cannot be added twice.";

        public AddItemTest(TestContext context)
        {
            _testContext = context;
        }

        [Fact]
        public async Task PostItems_WithoutItemId_ReturnsCreatedItem()
        {
            const string itemName = "testItem";
            var itemToAdd = GetDefaultItemRequest(itemName);

            var response = await _testContext.Client.PostAsJsonAsync(
                "api/Items", itemToAdd, _cancellationToken);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var itemCreated = await response.Content.ReadFromJsonAsync<ItemResponse>();
            Assert.NotNull(itemCreated);
            Assert.Equal(itemName, itemCreated.Name);
            // Ensure the itemId that is created
            Assert.True(itemCreated.Id != default);
            var itemFromDatabase = await _testContext.DbContext.Items.FirstOrDefaultAsync(i => i.Id == itemCreated.Id);
            Assert.NotNull(itemFromDatabase);
            Assert.Equal(itemCreated.Name, itemFromDatabase.Name);
        }

        [Fact]
        public async Task PostItems_WithItemId_ReturnsCreatedItem()
        {
            //arrange
            const string itemName = "secondTest";
            var itemToAdd = GetDefaultItemRequest(itemName) with { Id = Guid.NewGuid() };

            //act
            var response = await _testContext.Client.PostAsJsonAsync(
                "api/Items", itemToAdd, _cancellationToken);

            //assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var itemCreated = await response.Content.ReadFromJsonAsync<ItemResponse>();
            Assert.NotNull(itemCreated);
            Assert.Equal(itemName, itemCreated.Name);
            Assert.Equal(itemToAdd.Id, itemCreated.Id);
        }

        [Fact]
        public async Task PostItems_ThatExistAndNotDeleted_ReturnsBadRequest()
        {
            // Create Item
            //Arrange
            const string itemName = "BadRequestTest";
            var existingItem = GetDefaultItem(itemName);
            await _testContext.DbContext.Items.AddAsync(existingItem, _cancellationToken);
            await _testContext.DbContext.SaveChangesAsync(_cancellationToken);

            var itemToAdd = GetDefaultItemRequest(itemName) with
            {
                Id = existingItem.Id,
                UserId = existingItem.UserId
            };

            //Act
            var response = await _testContext.Client.PostAsJsonAsync(
                "api/Items", itemToAdd, _cancellationToken);

            //Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var body = await response.Content.ReadAsStringAsync(_cancellationToken);
            Assert.Contains(_itemExistErrorMessage, body);
        }

        //item exist for user, but is deleted
        [Fact]
        public async Task PostItems_ThatExistAndDeleted_ReturnsCreatedAndMarksAsActive()
        {
            // Create Item as deleted
            //Arrange
            const string itemName = "ExistingDeletedTest";
            var existingItem = GetDefaultItem(itemName);
            existingItem.IsDeleted = true;
            await _testContext.DbContext.Items.AddAsync(existingItem, _cancellationToken);
            await _testContext.DbContext.SaveChangesAsync(_cancellationToken);

            var itemToAdd = GetDefaultItemRequest(itemName) with
            {
                Id = existingItem.Id,
                UserId = existingItem.UserId
            };

            //Act
            var response = await _testContext.Client.PostAsJsonAsync(
                "api/Items", itemToAdd, _cancellationToken);

            //Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var itemAfterRequest = await response.Content.ReadFromJsonAsync<ItemResponse>();
            Assert.NotNull(itemAfterRequest);
            Assert.False(itemAfterRequest.IsDeleted);
        }

        private ItemRequest GetDefaultItemRequest(string name) =>
            new ItemRequest(
                Id: null,
                UserId: Guid.NewGuid(),
                Name: name,
                PreviousPrice: (decimal)1.98,
                LastStoreId: Guid.NewGuid(),
                CurrentStoreId: Guid.NewGuid(),
                Purchased: false,
                CreatedDate: default,
                ModifiedDate: null,
                IsDeleted: false);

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
