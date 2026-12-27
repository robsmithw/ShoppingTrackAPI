using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoppingTrackAPI.HelperFunctions;

namespace ShoppingTrackAPI.Features.Prices
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PricesController : ControllerBase
    {
        private readonly GetPricesHandler _getPricesHandler;
        private readonly GetEstimateHandler _getEstimateHandler;
        private readonly AddPriceHandler _addPriceHandler;
        private readonly DeletePriceHandler _deletePriceHandler;
        private readonly IHelper _helper;

        public PricesController(
            GetPricesHandler getPricesHandler,
            GetEstimateHandler getEstimateHandler,
            AddPriceHandler addPriceHandler,
            DeletePriceHandler deletePriceHandler,
            IHelper helper)
        {
            _getPricesHandler = getPricesHandler;
            _getEstimateHandler = getEstimateHandler;
            _addPriceHandler = addPriceHandler;
            _deletePriceHandler = deletePriceHandler;
            _helper = helper;
        }

        // GET: api/Prices
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PriceResponse>>> GetPrices()
        {
            var cancellationToken = _helper.GetCancellationToken(3000);
            var prices = await _getPricesHandler.HandleAsync(new GetPricesRequest(null), cancellationToken);
            return Ok(prices);
        }

        [HttpGet]
        [Route("Estimate")]
        public async Task<ActionResult<string>> GetEstimate(Guid userId)
        {
            var cancellationToken = _helper.GetCancellationToken(3000);
            var estimate = await _getEstimateHandler.HandleAsync(userId, cancellationToken);
            return Ok(estimate);
        }

        // GET: api/Prices/5
        [HttpGet("{itemId}")]
        public async Task<ActionResult<IEnumerable<PriceResponse>>> GetPrices(Guid itemId)
        {
            var cancellationToken = _helper.GetCancellationToken(3000);
            var prices = await _getPricesHandler.HandleAsync(new GetPricesRequest(itemId), cancellationToken);

            if (prices == null)
            {
                return NotFound();
            }

            return Ok(prices);
        }

        // POST: api/Prices
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see https://aka.ms/RazorPagesCRUD.
        [HttpPost]
        public async Task<ActionResult<PriceResponse>> PostPrices([FromBody] PriceRequest price)
        {
            var cancellationToken = _helper.GetCancellationToken(3000);
            var response = await _addPriceHandler.HandleAsync(price, cancellationToken);

            return CreatedAtAction("GetPrices", new { itemId = response.ItemId }, response);
        }

        // DELETE: api/Prices/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePrices(Guid id)
        {
            var cancellationToken = _helper.GetCancellationToken(3000);
            var price = await _deletePriceHandler.HandleAsync(id, cancellationToken);

            if (price is null)
            {
                return NotFound();
            }

            return Ok();
        }
    }
}
