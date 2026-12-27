using System;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using ShoppingTrackAPI.Models;

namespace ShoppingTrackAPI.Features.Items
{
    public sealed class DeleteItemHandler
    {
        private readonly ShoppingTrackContext _context;
        private readonly ILogger<DeleteItemHandler> _logger;

        public DeleteItemHandler(ShoppingTrackContext context, ILogger<DeleteItemHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ItemResponse> HandleAsync(Guid itemId, CancellationToken cancellationToken)
        {
            var item = await _context.Items
                .FirstOrDefaultAsync(x => x.Id == itemId, cancellationToken);

            if (item is not null)
            {
                item.IsDeleted = true;
                item.ModifiedDate = DateTime.UtcNow;
                await _context.SaveChangesAsync(cancellationToken);
            }

            return item.ToResponse();
        }
    }
}
