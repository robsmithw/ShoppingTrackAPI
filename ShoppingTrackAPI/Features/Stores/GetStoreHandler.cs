using System;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using ShoppingTrackAPI.Models;

namespace ShoppingTrackAPI.Features.Stores
{
    public sealed class GetStoreHandler
    {
        private readonly ShoppingTrackContext _context;
        private readonly ILogger<GetStoreHandler> _logger;

        public GetStoreHandler(ShoppingTrackContext context, ILogger<GetStoreHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<StoreResponse> HandleAsync(Guid storeId, CancellationToken cancellationToken)
        {
            var store = await _context.Stores.FirstOrDefaultAsync(x => x.Id == storeId, cancellationToken);

            return store.ToResponse();
        }
    }
}
