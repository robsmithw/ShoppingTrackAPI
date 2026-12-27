using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using ShoppingTrackAPI.Models;

namespace ShoppingTrackAPI.Features.Items
{
    public sealed class GetItemsHandler
    {
        private readonly ShoppingTrackContext _context;
        private readonly ILogger<GetItemsHandler> _logger;

        public GetItemsHandler(ShoppingTrackContext context, ILogger<GetItemsHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<ItemResponse>> HandleAsync(GetItemsRequest request, CancellationToken cancellationToken)
        {
            var userId = request.UserId;
            var storeId = request.StoreId;

            List<Models.Item> items;

            if (userId.HasValue && !storeId.HasValue)
            {
                items = await _context.Items
                    .Where(x => x.UserId == userId && !x.IsDeleted)
                    .ToListAsync(cancellationToken);
            }
            else if (storeId.HasValue && userId.HasValue)
            {
                items = await _context.Items
                    .Where(x => x.CurrentStoreId == storeId && x.UserId == userId && !x.IsDeleted)
                    .ToListAsync(cancellationToken);
            }
            else
            {
                items = await _context.Items
                    .Where(x => !x.IsDeleted)
                    .ToListAsync(cancellationToken);
            }

            return items.Select(item => item.ToResponse()).ToList();
        }
    }
}
