using System;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using ShoppingTrackAPI.Models;

namespace ShoppingTrackAPI.Features.Stores
{
    public sealed class DeleteStoreHandler
    {
        private readonly ShoppingTrackContext _context;
        private readonly ILogger<DeleteStoreHandler> _logger;

        public DeleteStoreHandler(ShoppingTrackContext context, ILogger<DeleteStoreHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<StoreResponse> HandleAsync(Guid storeId, CancellationToken cancellationToken)
        {
            var store = await _context.Stores.FirstOrDefaultAsync(x => x.Id == storeId, cancellationToken);

            if (store is not null)
            {
                _context.Stores.Remove(store);
                await _context.SaveChangesAsync(cancellationToken);
            }

            return store.ToResponse();
        }
    }
}
