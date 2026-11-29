using System.ComponentModel.DataAnnotations;
using System.Data.Common;
using System.Security.Cryptography;
using System.Text;
using Application.DTOs;
using Domain.Entities;
using Domain.Enum;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BarberSoft.Security;

internal static class SysAdminInitializer
{
    // Initializes the first SysAdmin after all database migrations have been applied.
    public static async Task<int> RunAsync(BarberSoftDbContext db, IPasswordHasher<User> passwordHasher)
    {
        try
        {
            if ((await db.Database.GetPendingMigrationsAsync()).Any())
                return Fail("Apply the database migrations before initializing a SysAdmin.");

            var snapshot = await db.Users.AsNoTracking().ToListAsync();
            var hasSysAdmin = snapshot.Any(IsExistingSysAdmin);
            if (hasSysAdmin && !snapshot.Any(IsInvalidLegacySeed))
            {
                Console.WriteLine("A SysAdmin already exists. No changes were made.");
                return 0;
            }

            var request = hasSysAdmin ? null : ReadRequest();
            if (!hasSysAdmin && request is null)
                return 1;

            // Recheck under a write transaction after prompting so concurrent runs cannot create two SysAdmins.
            await using var transaction = await db.Database.BeginTransactionAsync();
            var users = await db.Users.ToListAsync();
            var legacyUsers = users.Where(IsInvalidLegacySeed).ToList();
            var createSysAdmin = !users.Any(IsExistingSysAdmin);
            if (createSysAdmin)
            {
                if (request is null)
                    return Fail("The SysAdmin account changed during initialization. Run the command again.");

                var legacySysAdmin = legacyUsers.SingleOrDefault(user => user.Role == UserRole.SysAdmin);
                if (users.Any(user => user.Id != legacySysAdmin?.Id &&
                    string.Equals(user.Email, request.Email, StringComparison.OrdinalIgnoreCase)))
                {
                    return Fail("Email already exists.");
                }

                var sysAdmin = legacySysAdmin ?? new User { Role = UserRole.SysAdmin };
                sysAdmin.Name = request.Name;
                sysAdmin.Email = request.Email;
                sysAdmin.PasswordHash = passwordHasher.HashPassword(sysAdmin, request.Password);

                if (legacySysAdmin is null)
                    db.Users.Add(sysAdmin);
                else
                    legacyUsers.Remove(legacySysAdmin);
            }

            // Preserve existing relationships while replacing unusable seed credentials with unknown passwords.
            foreach (var user in legacyUsers)
            {
                var randomPassword = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
                user.PasswordHash = passwordHasher.HashPassword(user, randomPassword);
            }

            await db.SaveChangesAsync();
            await transaction.CommitAsync();

            Console.WriteLine(createSysAdmin ? "The first SysAdmin is ready." : "The existing SysAdmin was left unchanged.");
            if (legacyUsers.Count > 0)
                Console.WriteLine($"Replaced {legacyUsers.Count} invalid legacy credentials.");

            return 0;
        }
        catch (Exception exception) when (exception is DbException or DbUpdateException)
        {
            return Fail("Could not initialize the SysAdmin. Check the SQLite connection and try again.");
        }
    }

    // Treat any SysAdmin outside the known invalid seed as an existing account.
    private static bool IsExistingSysAdmin(User user) => user.Role == UserRole.SysAdmin && !IsInvalidLegacySeed(user);

    // Match only the rows from InitialCreate that still contain non-Base64 credentials.
    private static bool IsInvalidLegacySeed(User user)
    {
        var isLegacySeed = (user.Id, user.Role, user.Email) is
            (1, UserRole.SysAdmin, "sysadmin@example.com") or
            (2, UserRole.Barber, "barber@example.com") or
            (3, UserRole.Admin, "admin@example.com");

        return isLegacySeed && !Convert.TryFromBase64String(user.PasswordHash, new byte[user.PasswordHash.Length], out _);
    }

    // Collects the account details and applies the regular user validation rules.
    private static CreateUserRequest? ReadRequest()
    {
        Console.Write("Name: ");
        var name = Console.ReadLine()?.Trim() ?? string.Empty;
        Console.Write("Email: ");
        var email = Console.ReadLine()?.Trim() ?? string.Empty;
        var password = ReadPassword("Password: ");
        if (password != ReadPassword("Confirm password: "))
        {
            Fail("Passwords do not match.");
            return null;
        }

        var request = new CreateUserRequest { Name = name, Email = email, Password = password };
        var errors = new List<ValidationResult>();
        if (Validator.TryValidateObject(request, new ValidationContext(request), errors, validateAllProperties: true))
            return request;

        foreach (var error in errors)
            Console.Error.WriteLine(error.ErrorMessage);

        return null;
    }

    // Reads passwords without echoing the characters entered in the terminal.
    private static string ReadPassword(string prompt)
    {
        Console.Write(prompt);
        if (Console.IsInputRedirected)
        {
            var input = Console.ReadLine() ?? string.Empty;
            Console.WriteLine();
            return input;
        }

        var password = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
                break;

            if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                password.Length--;
            else if (!char.IsControl(key.KeyChar))
                password.Append(key.KeyChar);
        }

        Console.WriteLine();
        return password.ToString();
    }

    private static int Fail(string message)
    {
        Console.Error.WriteLine(message);
        return 1;
    }
}
