using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using ShoppingTrackAPI.Models;

namespace ShoppingTrackAPI.Features.Prices
{
    public sealed class GetPricesHandler
    {
        private readonly ShoppingTrackContext _context;
        private readonly ILogger<GetPricesHandler> _logger;

        public GetPricesHandler(ShoppingTrackContext context, ILogger<GetPricesHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<PriceResponse>> HandleAsync(GetPricesRequest request, CancellationToken cancellationToken)
        {
            List<Price> prices;

            if (request.ItemId.HasValue)
            {
                prices = await _context.Prices
                    .Where(price => price.ItemId == request.ItemId)
                    .ToListAsync(cancellationToken);
            }
            else
            {
                prices = await _context.Prices.ToListAsync(cancellationToken);
            }

            return prices.Select(price => price.ToResponse()).ToList();
        }
    }
}
