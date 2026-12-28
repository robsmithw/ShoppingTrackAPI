using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Amazon.CognitoIdentityProvider.Model;

using ShoppingTrackAPI.Configuration;
using ShoppingTrackAPI.LocalMode;

/// <summary>
/// In-memory stand-in for Cognito used in local mode. It keeps the same
/// <see cref="ICognitoUserManagement"/> contract so RegisterHandler and LoginHandler
/// are unchanged, and issues locally signed JWT access tokens accepted by the API.
/// State lives for the lifetime of the process and resets on restart.
/// </summary>
public sealed class LocalCognitoUserManagement : ICognitoUserManagement
{
    private readonly ILocalTokenService _tokenService;
    private readonly object _sync = new object();
    private readonly Dictionary<string, LocalUser> _users = new Dictionary<string, LocalUser>(StringComparer.Ordinal);

    public LocalCognitoUserManagement(ILocalTokenService tokenService)
    {
        _tokenService = tokenService;
    }

    public Task AdminCreateUserAsync(
        string username,
        string password,
        string userPoolId,
        string appClientId,
        List<AttributeType> attributeTypes)
    {
        if (string.IsNullOrEmpty(username))
        {
            throw new ArgumentException("Username is required.", nameof(username));
        }

        var email = attributeTypes?
            .FirstOrDefault(x => string.Equals(x.Name, "email", StringComparison.OrdinalIgnoreCase))?
            .Value;

        lock (_sync)
        {
            if (_users.ContainsKey(username))
            {
                throw new InvalidOperationException($"User '{username}' already exists.");
            }

            _users[username] = new LocalUser
            {
                Username = username,
                Password = password,
                Email = email,
                Enabled = true
            };
        }

        return Task.CompletedTask;
    }

    public Task<AdminInitiateAuthResponse> AdminAuthenticateUserAsync(
        string username,
        string password,
        string userPoolId,
        string appClientId)
    {
        LocalUser user;
        lock (_sync)
        {
            _users.TryGetValue(username ?? string.Empty, out user);
        }

        if (user is null || !user.Enabled || !string.Equals(user.Password, password, StringComparison.Ordinal))
        {
            return Task.FromResult(new AdminInitiateAuthResponse());
        }

        return Task.FromResult(new AdminInitiateAuthResponse
        {
            AuthenticationResult = new AuthenticationResultType
            {
                AccessToken = _tokenService.CreateAccessToken(user.Username),
                ExpiresIn = LocalModeSettings.AccessTokenExpiryMinutes * 60,
                TokenType = "Bearer"
            }
        });
    }

    public Task AdminAddUserToGroupAsync(string username, string userPoolId, string groupName)
    {
        lock (_sync)
        {
            if (_users.TryGetValue(username ?? string.Empty, out var user) && !string.IsNullOrEmpty(groupName))
            {
                user.Groups.Add(groupName);
            }
        }

        return Task.CompletedTask;
    }

    public Task AdminRemoveUserFromGroupAsync(string username, string userPoolId, string groupName)
    {
        lock (_sync)
        {
            if (_users.TryGetValue(username ?? string.Empty, out var user) && !string.IsNullOrEmpty(groupName))
            {
                user.Groups.Remove(groupName);
            }
        }

        return Task.CompletedTask;
    }

    public Task AdminDisableUserAsync(string username, string userPoolId)
    {
        lock (_sync)
        {
            if (_users.TryGetValue(username ?? string.Empty, out var user))
            {
                user.Enabled = false;
            }
        }

        return Task.CompletedTask;
    }

    public Task AdminDeleteUserAsync(string username, string userPoolId)
    {
        lock (_sync)
        {
            _users.Remove(username ?? string.Empty);
        }

        return Task.CompletedTask;
    }

    private sealed class LocalUser
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public bool Enabled { get; set; }
        public HashSet<string> Groups { get; } = new HashSet<string>(StringComparer.Ordinal);
    }
}
