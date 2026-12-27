using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using ShoppingTrackAPI.HelperFunctions;

namespace ShoppingTrackAPI.Features.Stores
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StoresController : ControllerBase
    {
        private readonly GetStoresHandler _getStoresHandler;
        private readonly GetStoreHandler _getStoreHandler;
        private readonly AddStoreHandler _addStoreHandler;
        private readonly DeleteStoreHandler _deleteStoreHandler;
        private readonly IHelper _helper;

        public StoresController(
            GetStoresHandler getStoresHandler,
            GetStoreHandler getStoreHandler,
            AddStoreHandler addStoreHandler,
            DeleteStoreHandler deleteStoreHandler,
            IHelper helper)
        {
            _getStoresHandler = getStoresHandler;
            _getStoreHandler = getStoreHandler;
            _addStoreHandler = addStoreHandler;
            _deleteStoreHandler = deleteStoreHandler;
            _helper = helper;
        }

        // GET: api/Stores
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StoreResponse>>> GetStores()
        {
            var cancellationToken = _helper.GetCancellationToken(3000);
            var stores = await _getStoresHandler.HandleAsync(new GetStoresRequest(null), cancellationToken);
            return Ok(stores);
        }

        [HttpGet]
        [Route(nameof(GetStoresWithItemsByUser))]
        public async Task<ActionResult<IEnumerable<StoreResponse>>> GetStoresWithItemsByUser(Guid userId)
        {
            var cancellationToken = _helper.GetCancellationToken(3000);
            var stores = await _getStoresHandler.HandleAsync(new GetStoresRequest(userId), cancellationToken);
            return Ok(stores);
        }

        // GET: api/Stores/5
        [HttpGet("{id}")]
        public async Task<ActionResult<StoreResponse>> GetStores(Guid id)
        {
            var cancellationToken = _helper.GetCancellationToken(3000);
            var store = await _getStoreHandler.HandleAsync(id, cancellationToken);

            if (store == null)
            {
                return NotFound();
            }

            return Ok(store);
        }

        // POST: api/Stores
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see https://aka.ms/RazorPagesCRUD.
        [HttpPost]
        public async Task<ActionResult<StoreResponse>> PostStores([FromBody] StoreRequest store)
        {
            var cancellationToken = _helper.GetCancellationToken(3000);
            var response = await _addStoreHandler.HandleAsync(store, cancellationToken);
            return Ok(response);
        }

        // DELETE: api/Stores/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteStores(Guid id)
        {
            var cancellationToken = _helper.GetCancellationToken(3000);
            await _deleteStoreHandler.HandleAsync(id, cancellationToken);

            return Ok();
        }
    }
}
