using System;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using ShoppingTrackAPI.Models;

namespace ShoppingTrackAPI.Features.Items
{
    public sealed class GetItemHandler
    {
        private readonly ShoppingTrackContext _context;
        private readonly ILogger<GetItemHandler> _logger;

        public GetItemHandler(ShoppingTrackContext context, ILogger<GetItemHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ItemResponse> HandleAsync(Guid itemId, CancellationToken cancellationToken)
        {
            var item = await _context.Items
                .FirstOrDefaultAsync(x => x.Id == itemId, cancellationToken);

            return item.ToResponse();
        }
    }
}
