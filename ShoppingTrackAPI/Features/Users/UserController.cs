using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ShoppingTrackAPI.HelperFunctions;

namespace ShoppingTrackAPI.Features.Users
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly RegisterHandler _registerHandler;
        private readonly LoginHandler _loginHandler;
        private readonly IHelper _helper;

        public UserController(RegisterHandler registerHandler, LoginHandler loginHandler, IHelper helper)
        {
            _registerHandler = registerHandler;
            _loginHandler = loginHandler;
            _helper = helper;
        }

        [Route("Register")]
        [HttpPost]
        public async Task<ActionResult<UserResponse>> Register([FromBody] UserRequest user)
        {
            try
            {
                var cancellationToken = _helper.GetCancellationToken(3000);
                var result = await _registerHandler.HandleAsync(user, cancellationToken);

                if (!result.Successful)
                    return BadRequest(result.Error);

                return Ok(result.User);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message.ToString());
            }
        }

        [Route("Login")]
        [HttpPost]
        public async Task<ActionResult<Models.LoginResponse>> Login([FromBody] UserRequest user)
        {
            try
            {
                var cancellationToken = _helper.GetCancellationToken(3000);
                var result = await _loginHandler.HandleAsync(user, cancellationToken);

                if (!result.Successful)
                    return BadRequest(result.Error);

                return Ok(result.LoginResponse);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message.ToString());
            }
        }
    }
}
