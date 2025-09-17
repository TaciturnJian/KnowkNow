using KnowkNow.Models;
using KnowkNow.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Text;
using System.Security.Cryptography;

namespace KnowkNow.Services;

public static class PasswordHasher
{
    public static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();
    }

    public static bool VerifyPassword(string password, string hashedPassword)
    {
        return HashPassword(password) == hashedPassword;
    }
}

public class AuthService
{
    private readonly DatabaseService _dbService;

    public AuthService(DatabaseService dbService)
    {
        _dbService = dbService;
    }

    public bool IsAuthenticated { get; private set; }

    public UserBasicInfo? CurrentUser { get; private set; }

    public async Task<bool> LoginAsync(string email, string password)
    {
        await using var context = await _dbService.GetDbContextAsync();

        var basic = await context.FindUserBasicInfoByEmail(email);
        if (basic is null)
            return false;

        if (basic.Name.StartsWith("__DEL"))
            return false;

        var user_security_info = await context.FindUserBasicSecurityInfo(basic.UniqueID);

        if (user_security_info is null)
            return false;

        if (!PasswordHasher.VerifyPassword(password, user_security_info.Value))
            return false;

        IsAuthenticated = true;
        CurrentUser = basic;
        return true;
    }

    public void Logout()
    {
        IsAuthenticated = false;
        CurrentUser = null;
    }

    public async Task<bool> RegisterUserAsync(string email, string name, string password)
    {
        await using var context = await _dbService.GetDbContextAsync();

        return await context.RegisterNewUser(email, name, PasswordHasher.HashPassword(password)) is not null;
    }
}
