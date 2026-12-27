using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

using ShoppingTrackAPI.Models;

namespace ShoppingTrackAPI.Features.Users
{
    public sealed class LoginHandler
    {
        private readonly ShoppingTrackContext _context;
        private readonly ILogger<LoginHandler> _logger;
        private readonly IConfiguration _config;
        private readonly ICognitoUserManagement _cognitoUserManagement;
        private readonly string _appClientId;
        private readonly string _userPoolId;
        private readonly string _appClientIdKey = "AWS:AppClientId";
        private readonly string _userPoolIdKey = "AWS:UserPoolId";

        public LoginHandler(ShoppingTrackContext context, ILogger<LoginHandler> logger, IConfiguration config, ICognitoUserManagement cognitoUserManagement)
        {
            _context = context;
            _logger = logger;
            _config = config;
            _appClientId = _config.GetValue<string>(_appClientIdKey);
            _userPoolId = _config.GetValue<string>(_userPoolIdKey);
            _cognitoUserManagement = cognitoUserManagement;
        }

        public async Task<LoginResult> HandleAsync(UserRequest request, CancellationToken cancellationToken)
        {
            var user = request.ToEntity();

            var retrievedUser = await _context.User
                .FirstOrDefaultAsync(x => x.Username == user.Username, cancellationToken);
            if (retrievedUser is null)
            {
                var error = "User not found.";
                return new LoginResult(false, error, null);
            }

            var loginResponse = new LoginResponse()
            {
                UserId = retrievedUser.Id
            };

            var authResponse = await _cognitoUserManagement.AdminAuthenticateUserAsync(user.Username,
                user.Password,
                _userPoolId,
                _appClientId);
            if (authResponse?.AuthenticationResult == null)
            {
                var error = "No Authentication result.";
                return new LoginResult(false, error, null);
            }

            _logger.LogInformation("Authentication Result: {@result}", authResponse.AuthenticationResult);
            loginResponse.AccessToken = authResponse.AuthenticationResult.AccessToken;

            return new LoginResult(true, string.Empty, loginResponse);
        }
    }
}
