using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopCompWeb.Data;
using ShopCompWeb.Data.Entities;

namespace ShopCompWeb.Services;

public sealed class AuthService
{
    private readonly ShopCompDbContext _db;
    private readonly IPasswordHasher<UserEntity> _passwordHasher;

    public AuthService(ShopCompDbContext db, IPasswordHasher<UserEntity> passwordHasher)
    {
        _db = db;
        _passwordHasher = passwordHasher;
    }

    public async Task<UserEntity?> ValidateCredentialsAsync(string login, string password, CancellationToken ct = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Login == login && u.IsActive, ct);
        if (user is null)
        {
            return null;
        }

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        if (result == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return user;
    }
}
