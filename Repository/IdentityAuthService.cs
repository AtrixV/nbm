using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

public class IdentityAuthService
{
  private readonly IServiceScopeFactory _scopeFactory;

  public IdentityAuthService(IServiceScopeFactory scopeFactory)
  {
    _scopeFactory = scopeFactory;

  }

  public async Task<IdentityResult> RegisterAsync(string username, string password)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(username);
    ArgumentException.ThrowIfNullOrWhiteSpace(password);
    using var scope = _scopeFactory.CreateScope();
    var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var user = new ApplicationUser
    {
      UserName = username.Trim()
    };

    return await users.CreateAsync(user, password);
  }

  public async Task<LoginAttemptStatus> LoginAsync(string username, string password)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(username);
    ArgumentException.ThrowIfNullOrWhiteSpace(password);

    using var scope = _scopeFactory.CreateScope();
    var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    var user = await users.FindByNameAsync(username.Trim());
    if (user is null)
      return LoginAttemptStatus.InvalidCredentials;

    if (await users.IsLockedOutAsync(user))
      return LoginAttemptStatus.LockedOut;

    if (!await users.CheckPasswordAsync(user, password))
    {
      EnsureSucceeded(await users.AccessFailedAsync(user));

      return await users.IsLockedOutAsync(user)
        ? LoginAttemptStatus.LockedOut
        : LoginAttemptStatus.InvalidCredentials;
    }

    EnsureSucceeded(await users.ResetAccessFailedCountAsync(user));
    return LoginAttemptStatus.Success;
  }

  private static void EnsureSucceeded(IdentityResult result)
  {
    if (!result.Succeeded)
      throw new InvalidOperationException(
        string.Join(Environment.NewLine, result.Errors.Select(error => error.Description)));
  }
}