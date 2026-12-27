using System.Threading;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using ShoppingTrackAPI.Models;

namespace ShoppingTrackAPI.Features.Prices
{
    public sealed class AddPriceHandler
    {
        private readonly ShoppingTrackContext _context;
        private readonly ILogger<AddPriceHandler> _logger;

        public AddPriceHandler(ShoppingTrackContext context, ILogger<AddPriceHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<PriceResponse> HandleAsync(PriceRequest request, CancellationToken cancellationToken)
        {
            var price = request.ToEntity();

            await _context.Prices.AddAsync(price, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return price.ToResponse();
        }
    }
}
