using System;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using ShoppingTrackAPI.Models;

namespace ShoppingTrackAPI.Features.Prices
{
    public sealed class DeletePriceHandler
    {
        private readonly ShoppingTrackContext _context;
        private readonly ILogger<DeletePriceHandler> _logger;

        public DeletePriceHandler(ShoppingTrackContext context, ILogger<DeletePriceHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<PriceResponse> HandleAsync(Guid priceId, CancellationToken cancellationToken)
        {
            var price = await _context.Prices
                .FirstOrDefaultAsync(x => x.Id == priceId, cancellationToken);

            if (price is not null)
            {
                _context.Remove(price);
                await _context.SaveChangesAsync(cancellationToken);
            }

            return price.ToResponse();
        }
    }
}
