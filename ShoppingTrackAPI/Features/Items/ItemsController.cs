using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ShoppingTrackAPI.HelperFunctions;

namespace ShoppingTrackAPI.Features.Items
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ItemsController : ControllerBase
    {
        private readonly GetItemsHandler _getItemsHandler;
        private readonly GetItemHandler _getItemHandler;
        private readonly AddItemHandler _addItemHandler;
        private readonly UpdateItemHandler _updateItemHandler;
        private readonly DeleteItemHandler _deleteItemHandler;
        private readonly IHelper _helper;

        public ItemsController(
            GetItemsHandler getItemsHandler,
            GetItemHandler getItemHandler,
            AddItemHandler addItemHandler,
            UpdateItemHandler updateItemHandler,
            DeleteItemHandler deleteItemHandler,
            IHelper helper)
        {
            _getItemsHandler = getItemsHandler;
            _getItemHandler = getItemHandler;
            _addItemHandler = addItemHandler;
            _updateItemHandler = updateItemHandler;
            _deleteItemHandler = deleteItemHandler;
            _helper = helper;
        }

        // GET: api/Items
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ItemResponse>>> GetItems(Guid? userId = null)
        {
            var cancellationToken = _helper.GetCancellationToken(3000);
            var response = await _getItemsHandler.HandleAsync(new GetItemsRequest(userId, null), cancellationToken);
            return Ok(response);
        }

        [HttpGet]
        [Route(nameof(GetItemsByStoreId))]
        public async Task<ActionResult<IEnumerable<ItemResponse>>> GetItemsByStoreId(Guid storeId, Guid userId)
        {
            var cancellationToken = _helper.GetCancellationToken(3000);
            var response = await _getItemsHandler.HandleAsync(new GetItemsRequest(userId, storeId), cancellationToken);
            return Ok(response);
        }

        // GET: api/Items/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ItemResponse>> GetItems(Guid id)
        {
            var cancellationToken = _helper.GetCancellationToken(3000);
            var response = await _getItemHandler.HandleAsync(id, cancellationToken);

            if (response is null) return NotFound();

            return Ok(response);
        }

        // PUT: api/Items/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see https://aka.ms/RazorPagesCRUD.
        [HttpPut("{id}")]
        public async Task<IActionResult> PutItems(Guid id, [FromBody] ItemRequest item)
        {
            if (id != item.Id) return BadRequest();

            var cancellationToken = _helper.GetCancellationToken(3000);
            var responseItem = await _updateItemHandler.HandleAsync(id, item, cancellationToken);

            return CreatedAtAction("GetItems", new { id = responseItem.Id }, responseItem);
        }

        // POST: api/Items
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see https://aka.ms/RazorPagesCRUD.
        [HttpPost]
        public async Task<ActionResult<ItemResponse>> PostItems([FromBody] ItemRequest requestedItem)
        {
            var cancellationToken = _helper.GetCancellationToken(3000);
            var result = await _addItemHandler.HandleAsync(requestedItem, cancellationToken);

            if (!result.Successful)
                return BadRequest(result.Error);

            var item = result.Item;
            return CreatedAtAction("GetItems", new { id = item.Id }, item);
        }

        // DELETE: api/Items/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ItemResponse>> DeleteItems(Guid id)
        {
            var cancellationToken = _helper.GetCancellationToken(3000);
            var item = await _deleteItemHandler.HandleAsync(id, cancellationToken);
            if (item is null)
            {
                return NotFound();
            }

            return Ok(item);
        }
    }
}
