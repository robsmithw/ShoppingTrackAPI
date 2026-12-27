using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Amazon.CognitoIdentityProvider.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

using ShoppingTrackAPI.Models;

namespace ShoppingTrackAPI.Features.Users
{
    public sealed class RegisterHandler
    {
        private readonly ShoppingTrackContext _context;
        private readonly ILogger<RegisterHandler> _logger;
        private readonly IConfiguration _config;
        private readonly ICognitoUserManagement _cognitoUserManagement;
        private readonly string _appClientId;
        private readonly string _userPoolId;
        private readonly string _appClientIdKey = "AWS:AppClientId";
        private readonly string _userPoolIdKey = "AWS:UserPoolId";

        public RegisterHandler(ShoppingTrackContext context, ILogger<RegisterHandler> logger, IConfiguration config, ICognitoUserManagement cognitoUserManagement)
        {
            _context = context;
            _logger = logger;
            _config = config;
            _appClientId = _config.GetValue<string>(_appClientIdKey);
            _userPoolId = _config.GetValue<string>(_userPoolIdKey);
            _cognitoUserManagement = cognitoUserManagement;
        }

        public async Task<RegisterResult> HandleAsync(UserRequest request, CancellationToken cancellationToken)
        {
            var requestedUser = request.ToEntity();

            _logger.LogInformation("Starting Register function, request: {0}", requestedUser);

            if (string.IsNullOrEmpty(_appClientId) || string.IsNullOrEmpty(_userPoolId))
            {
                var error = "Configuration is missing, please report this issue as a bug.";
                return new RegisterResult(false, error, null);
            }

            if (requestedUser.Email is null)
            {
                var error = "Email is required.";
                return new RegisterResult(false, error, null);
            }

            var emailAttribute = new AttributeType()
            {
                Name = "email",
                Value = requestedUser.Email
            };

            if (await IsEmailInUse(requestedUser.Email, cancellationToken))
            {
                var error = "Email already in use.";
                return new RegisterResult(false, error, null);
            }

            //create user in cognito
            await _cognitoUserManagement.AdminCreateUserAsync(requestedUser.Username,
                requestedUser.Password,
                _userPoolId,
                _appClientId,
                new List<AttributeType>() { emailAttribute });

            //remove password, cognito will take care of that for us, so we don't store this
            requestedUser.Password = string.Empty;
            await _context.User.AddAsync(requestedUser, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return new RegisterResult(true, string.Empty, requestedUser.ToResponse());
        }

        private async Task<bool> IsEmailInUse(string email, CancellationToken cancellationToken)
        {
            return await _context.User.AnyAsync(x => x.Email == email, cancellationToken);
        }
    }
}
