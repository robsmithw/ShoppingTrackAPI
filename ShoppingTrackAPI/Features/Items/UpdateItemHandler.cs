using System;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using ShoppingTrackAPI.Models;

namespace ShoppingTrackAPI.Features.Items
{
    public sealed class UpdateItemHandler
    {
        private readonly ShoppingTrackContext _context;
        private readonly ILogger<UpdateItemHandler> _logger;

        public UpdateItemHandler(ShoppingTrackContext context, ILogger<UpdateItemHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ItemResponse> HandleAsync(Guid itemId, ItemRequest updatedItem, CancellationToken cancellationToken)
        {
            var item = await _context.Items
                .FirstOrDefaultAsync(x => x.Id == itemId, cancellationToken);

            if (item != null && IsItemModified(item, updatedItem))
            {
                item = UpdateItemProperties(item, updatedItem);
                await _context.SaveChangesAsync(cancellationToken);
            }

            return item.ToResponse();
        }

        private static Models.Item UpdateItemProperties(Models.Item originalItem, ItemRequest updatedItem)
        {
            originalItem.CurrentStoreId = updatedItem.CurrentStoreId;
            originalItem.Name = updatedItem.Name;
            originalItem.LastStoreId = updatedItem.LastStoreId;
            originalItem.Purchased = updatedItem.Purchased;
            originalItem.PreviousPrice = updatedItem.PreviousPrice;
            originalItem.ModifiedDate = DateTime.UtcNow;

            return originalItem;
        }

        private static bool IsItemModified(Models.Item originalItem, ItemRequest updatedItem)
        {
            return originalItem.CurrentStoreId != updatedItem.CurrentStoreId
                || originalItem.Name != updatedItem.Name
                || originalItem.LastStoreId != updatedItem.LastStoreId
                || originalItem.Purchased != updatedItem.Purchased
                || originalItem.PreviousPrice != updatedItem.PreviousPrice;
        }
    }
}
