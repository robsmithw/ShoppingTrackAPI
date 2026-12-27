using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using ShoppingTrackAPI.Models;

namespace ShoppingTrackAPI.Features.Stores
{
    public sealed class GetStoresHandler
    {
        private readonly ShoppingTrackContext _context;
        private readonly ILogger<GetStoresHandler> _logger;

        public GetStoresHandler(ShoppingTrackContext context, ILogger<GetStoresHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<StoreResponse>> HandleAsync(GetStoresRequest request, CancellationToken cancellationToken)
        {
            List<Store> stores;

            if (request.UserId.HasValue)
            {
                var storesWithItemIds = await GetStoresWithItems(request.UserId.Value, cancellationToken);
                stores = await _context.Stores
                    .Where(x => storesWithItemIds.Contains(x.Id))
                    .ToListAsync(cancellationToken);
            }
            else
            {
                stores = await _context.Stores.ToListAsync(cancellationToken);
            }

            return stores.Select(store => store.ToResponse()).ToList();
        }

        private async Task<List<Guid>> GetStoresWithItems(Guid userId, CancellationToken cancellationToken)
        {
            return await _context.Items
                .Where(x => x.UserId == userId)
                .Select(x => x.CurrentStoreId)
                .Distinct()
                .ToListAsync(cancellationToken);
        }
    }
}
