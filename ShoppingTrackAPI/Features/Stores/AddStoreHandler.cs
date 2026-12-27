using System;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using ShoppingTrackAPI.Models;

namespace ShoppingTrackAPI.Features.Stores
{
    public sealed class AddStoreHandler
    {
        private readonly ShoppingTrackContext _context;
        private readonly ILogger<AddStoreHandler> _logger;

        public AddStoreHandler(ShoppingTrackContext context, ILogger<AddStoreHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<StoreResponse> HandleAsync(StoreRequest request, CancellationToken cancellationToken)
        {
            var store = request.ToEntity();

            if (store.Id == default) store.Id = Guid.NewGuid();
            await _context.Stores.AddAsync(store, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return store.ToResponse();
        }
    }
}
