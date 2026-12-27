using System;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using ShoppingTrackAPI.Models;

namespace ShoppingTrackAPI.Features.Items
{
    public sealed class AddItemHandler
    {
        private readonly ShoppingTrackContext _context;
        private readonly ILogger<AddItemHandler> _logger;

        public AddItemHandler(ShoppingTrackContext context, ILogger<AddItemHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<AddItemResult> HandleAsync(ItemRequest request, CancellationToken cancellationToken)
        {
            var requestedItem = request.ToEntity();
            var item = await _context.Items
                .FirstOrDefaultAsync(x =>
                    x.Name == requestedItem.Name
                    && x.UserId == requestedItem.UserId, cancellationToken);

            //item doesnt exist for user
            if (item == null)
            {
                if (requestedItem.Id == default) requestedItem.Id = Guid.NewGuid();
                await _context.Items.AddAsync(requestedItem, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
            }

            //item exist for user and is NOT deleted (bad request)
            if (item != null && !item.IsDeleted)
            {
                var error = "The item already exist for this user and cannot be added twice.";
                return new AddItemResult(false, error, null);
            }

            //item exist for user, but is deleted
            if (item != null && item.IsDeleted)
            {
                item.IsDeleted = false;
                item.ModifiedDate = DateTime.UtcNow;
                await _context.SaveChangesAsync(cancellationToken);
            }

            return new AddItemResult(true, string.Empty, (item ?? requestedItem).ToResponse());
        }
    }
}
