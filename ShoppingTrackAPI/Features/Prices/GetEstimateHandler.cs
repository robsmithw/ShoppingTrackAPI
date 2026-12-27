using System;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using ShoppingTrackAPI.Models;

namespace ShoppingTrackAPI.Features.Prices
{
    public sealed class GetEstimateHandler
    {
        private readonly ShoppingTrackContext _context;
        private readonly ILogger<GetEstimateHandler> _logger;

        public GetEstimateHandler(ShoppingTrackContext context, ILogger<GetEstimateHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<string> HandleAsync(Guid userId, CancellationToken cancellationToken)
        {
            decimal estimate = 0;

            //get all items that for user that are not purchased or deleted.
            var purchasedItemIds = await _context.Items
                .Where(item => item.UserId == userId && !item.Purchased && !item.IsDeleted)
                .Select(item => item.Id)
                .ToListAsync(cancellationToken);
            var prices = await _context.Prices
                .Where(price => purchasedItemIds.Contains(price.ItemId))
                .ToListAsync(cancellationToken);
            foreach (var price in prices)
            {
                estimate += price.CurrentPrice;
            }

            var estimateJson = JsonSerializer.Serialize(estimate);

            return estimateJson;
        }
    }
}
